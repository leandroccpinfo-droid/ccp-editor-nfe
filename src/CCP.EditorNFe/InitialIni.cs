using Microsoft.Win32.SafeHandles;
using System.Buffers.Binary;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using static CCP.EditorNFe.WindowsOperationalEnvironment;

#if INI_FIXTURES
namespace CCP.EditorNFe.Tests.Fixtures;
#else
namespace CCP.EditorNFe;
#endif

// A mesma fonte é compilada pelo executor em outro namespace. Na aplicação a origem é
// constante e as chamadas parciais sem implementação são eliminadas pelo compilador.
internal static partial class InitialIni
{
    private const uint MountPoint = 0xA0000003, GetReparsePoint = 0x900A8;
    private const uint OpenReparsePoint = 0x00200000, DirectoryFile = 1, NonDirectoryFile = 0x40;
    private const int FileAttributeTagInfo = 9, FileIdInfo = 18;
    private static readonly UnicodeEncoding StrictUtf16 = new(false, false, true);

    static partial void BeforeConfirmation();
    static partial void BeforeReading();

    internal static Identification Read()
    {
        try
        {
            // Manter os objetos da primeira passagem vivos inclusive durante a releitura dos metadados.
            using var anchor = new Chain();
            anchor.Open();
            BeforeConfirmation();
            using var actual = new Chain();
            var file = actual.Open();
            if (!anchor.Matches(actual)) return Changed();
            BeforeReading();
            using var stream = new FileStream(file, FileAccess.Read);
            var result = StoreIdentifier.Read(stream);
            using var after = new Chain();
            after.Open();
            return anchor.Matches(after) ? result : Changed();
        }
        catch (Refused ex) { return new(null, ex.Reason); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or
            System.Security.SecurityException or DecoderFallbackException)
        {
            return new(null, Check.Unknown($"Consulta do INI interrompida (código {ex.HResult:X8})."));
        }
    }

    private static Identification Changed() =>
        new(null, Check.Unknown("A origem do INI mudou durante a consulta. Selecione a loja manualmente."));

    private sealed class Refused(Check reason) : Exception
    {
        internal Check Reason { get; } = reason;
    }

    private static Refused UnsafePath() => new(Check.Fail("Redirecionamento ou objeto não permitido no caminho do INI."));
    private static Refused Unconfirmed() => new(Check.Unknown("Não foi possível confirmar a origem local do INI."));

    private sealed class Chain : IDisposable
    {
        private readonly List<SafeFileHandle> handles = [];
        private readonly List<FileIdentity> ids = [];
        private byte[] junction = [];
        private string? destination;
        private ulong volume;

        internal bool Matches(Chain other) => destination == other.destination &&
            ids.SequenceEqual(other.ids) && junction.AsSpan().SequenceEqual(other.junction);

        internal SafeFileHandle Open()
        {
            string origin = Resolve(Origin, Device) ?? throw Unconfirmed();
            const string suffix = @"\ARQ\CCPinfo.ini";
            if (!origin.EndsWith(suffix, StringComparison.Ordinal)) throw UnsafePath();
            var parent = Walk(origin[..^suffix.Length]);
            var arq = Child(parent, "ARQ", directory: true, allowMount: true);
            if (junction.Length != 0)
            {
                // Usar apenas o nome substituto validado. Nunca atravessar ARQ pelo nome DOS.
                arq = WithTarget(junction, Device, nt =>
                {
                    destination = nt;
                    return Walk(nt);
                }) ?? throw UnsafePath();
            }
            return Child(arq, "CCPinfo.ini", directory: false);
        }

        // O prefixo NT vem exclusivamente de Resolve. A raiz é a única abertura absoluta.
        private SafeFileHandle Walk(string nt)
        {
            int end = nt.IndexOf('\\', @"\Device\".Length);
            if (end < 0 || end == nt.Length - 1) throw UnsafePath();
            var current = Child(null, nt[..(end + 1)], directory: true);
            foreach (var component in nt[(end + 1)..].Split('\\'))
                current = Child(current, component, directory: true);
            return current;
        }

        private SafeFileHandle Child(SafeFileHandle? parent, string name, bool directory, bool allowMount = false)
        {
            // Nunca delegar ao driver a resolução do ponto final, nem passar vários nomes relativos.
            if (parent != null && (name.Length == 0 || name.Contains('\\') || name is "." or "..")) throw UnsafePath();
            uint status = OpenExisting(name, parent, directory ? 0u : 1u, FileShare.Read,
                OpenReparsePoint | (directory ? DirectoryFile : NonDirectoryFile), out var handle);
            if (status != 0)
            {
                handle?.Dispose();
                throw new Refused(Interpret(status, false));
            }
            handles.Add(handle);
            if (!GetFileInformationByHandleEx(handle, FileAttributeTagInfo, out var tag, Marshal.SizeOf<TagInfo>()) ||
                !GetIdentity(handle, FileIdInfo, out var id, Marshal.SizeOf<FileIdentity>()))
                throw Unconfirmed();
            if (parent == null) volume = id.Volume;
            if (id.Volume != volume || (id.Low == 0 && id.High == 0)) throw Unconfirmed();
            ids.Add(id);
            if (tag.Attributes.HasFlag(FileAttributes.Directory) != directory ||
                (tag.Attributes & (FileAttributes.Device | FileAttributes.Offline)) != 0) throw UnsafePath();
            if (tag.Attributes.HasFlag(FileAttributes.ReparsePoint))
            {
                if (!allowMount || tag.Tag != MountPoint) throw UnsafePath();
                var data = new byte[16 * 1024];
                if (!DeviceIoControl(handle, GetReparsePoint, IntPtr.Zero, 0, data, data.Length,
                    out int count, IntPtr.Zero) || count < 16 || count > data.Length) throw Unconfirmed();
                junction = data[..count];
            }
            return handle;
        }

        public void Dispose()
        {
            for (int i = handles.Count - 1; i >= 0; i--) handles[i].Dispose();
        }
    }

    // Leitura estrita de REPARSE_DATA_BUFFER (MountPointReparseBuffer).
    // O nome de apresentação não participa da abertura; conferir também os seus limites.
    internal static T? WithTarget<T>(ReadOnlySpan<byte> data, Func<string, string?> query,
        Func<string, T> open) where T : class
    {
        if (data.Length is < 16 or > 16384 || BinaryPrimitives.ReadUInt32LittleEndian(data) != MountPoint ||
            Word(data, 4) != data.Length - 8) return null;
        int offset = Word(data, 8), length = Word(data, 10);
        int print = Word(data, 12), printLength = Word(data, 14);
        var names = data[16..];
        if (length == 0 || !Bounded(names, offset, length) || !Bounded(names, print, printLength) ||
            (offset < print + printLength + 2 && print < offset + length + 2)) return null;
        string substitute;
        try
        {
            substitute = StrictUtf16.GetString(names.Slice(offset, length));
            if (StrictUtf16.GetString(names.Slice(print, printLength)).Contains('\0')) return null;
        }
        catch (DecoderFallbackException) { return null; }
        if (!substitute.StartsWith(@"\??\", StringComparison.Ordinal)) return null;
        string path = substitute[4..];
        if (path.Length <= 3 || path.Contains('\0')) return null;
        string? nt = Resolve(path, query);
        return nt == null ? null : open(nt);

        static int Word(ReadOnlySpan<byte> bytes, int index) => BinaryPrimitives.ReadUInt16LittleEndian(bytes[index..]);
        static bool Bounded(ReadOnlySpan<byte> bytes, int start, int size) =>
            ((start | size) & 1) == 0 && start + size + 2 <= bytes.Length && Word(bytes, start + size) == 0;
    }

    [StructLayout(LayoutKind.Sequential)]
    private readonly record struct FileIdentity(ulong Volume, ulong Low, ulong High);

    [DllImport("kernel32.dll", EntryPoint = "GetFileInformationByHandleEx", ExactSpelling = true)]
    private static extern bool GetIdentity(SafeFileHandle handle, int type, out FileIdentity info, int size);

    [DllImport("kernel32.dll", ExactSpelling = true)]
    private static extern bool DeviceIoControl(SafeFileHandle handle, uint code, IntPtr input, int inputSize,
        [Out] byte[] output, int size, out int count, IntPtr overlapped);
}
