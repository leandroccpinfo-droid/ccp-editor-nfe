using Microsoft.Win32.SafeHandles;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace CCP.EditorNFe;

// A consulta da letra é local (namespace DOS). Só o nome NT de um volume
// de disco é aceito; nunca se abre o caminho pela letra depois da classificação.
internal sealed partial class WindowsOperationalEnvironment : IOperationalEnvironment
{
    private const uint ReadAttributes = 0x80, ReadData = 1, ReadControl = 0x20000;
    private const uint Synchronize = 0x100000, SynchronousNonAlert = 0x20;
    private const uint CaseInsensitive = 0x40, DontReparse = 0x1000;
    private const uint NameNotFound = 0xC0000034, PathNotFound = 0xC000003A;
    private const uint AccessDenied = 0xC0000022, ReparseEncountered = 0xC000050B;

    [GeneratedRegex(@"^\\Device\\HarddiskVolume[0-9]+\z", RegexOptions.CultureInvariant)]
    private static partial Regex LocalDisk();

    internal static string? Resolve(string path, Func<string, string?> query)
    {
        if (!OperationalPaths.ValidSyntax(path)) return null;
        string? device = query(path[..2].ToUpperInvariant());
        return device != null && LocalDisk().IsMatch(device)
            ? device + Path.TrimEndingDirectorySeparator(path)[2..] : null;
    }

    internal static string? Device(string drive)
    {
        var buffer = new char[512];
        // Mapeamentos extensos ou múltiplos exigem o limite completo da API.
        if (QueryDosDeviceW(drive, buffer, buffer.Length) == 0)
            buffer = new char[32768];
        else return FirstMapping(buffer);
        if (QueryDosDeviceW(drive, buffer, buffer.Length) == 0) return null;
        return FirstMapping(buffer);
    }

    private static string? FirstMapping(char[] buffer)
    {
        int end = Array.IndexOf(buffer, '\0');
        return end > 0 ? new string(buffer, 0, end) : null;
    }

    public Identification Identify() => InitialIni.Read();

    internal static Identification ReadIni(string path)
    {
        Identification? result = null;
        var status = Inspect(path, ReadData, (handle, directory) =>
        {
            if (directory) return Check.Fail("O caminho do INI é um diretório.");
            using var stream = new FileStream(handle, FileAccess.Read);
            result = StoreIdentifier.Read(stream);
            return result.Result;
        });
        return result ?? new(null, status);
    }

    public Check DirectoryAt(string path) => Inspect(path, 0, (_, directory) =>
        directory ? Check.Ok("Diretório encontrado.") : Check.Fail("Há um arquivo no lugar do diretório."));

    public Check Permissions(string path, bool operational) => Inspect(path, ReadControl, (handle, directory) =>
        directory ? WindowsPermissionEvaluator.Evaluate(handle, operational) :
            Check.Unknown("O caminho deixou de ser um diretório."));

    public Check ControlAbsent() => ProbeControl(OperationalPaths.Control);

    internal static Check ProbeControl(string path) => Inspect(path, 0, (_, directory) =>
        Check.Fail(directory ? "Existe um diretório denominado DEBUG.txt." :
            "DEBUG.txt preexistente. Não foi alterado nem assumido."), control: true);

    private static Check Inspect(string path, uint extraAccess, Func<SafeFileHandle, bool, Check> inspect,
        bool control = false)
    {
        string? name = Resolve(path, Device);
        if (name == null) return Check.Unknown("Caminho inválido ou volume local seguro não confirmado.");
        // NtOpenFile só abre objetos existentes. OBJ_DONT_REPARSE impede que o
        // kernel siga redirecionamentos mesmo nos componentes intermediários.
        try
        {
            uint status = OpenExisting(name, null, extraAccess, FileShare.ReadWrite | FileShare.Delete, 0, out var handle);
            using (handle)
            {
                if (status != 0) return Interpret(status, control);
                if (!GetFileInformationByHandleEx(handle, 9, out var info, Marshal.SizeOf<TagInfo>()))
                    return Check.Unknown($"Atributos indisponíveis (Win32 {Marshal.GetLastWin32Error()}).");
                if ((info.Attributes & FileAttributes.ReparsePoint) != 0)
                    return Check.Fail("Ponto de nova análise bloqueado.");
                return inspect(handle, (info.Attributes & FileAttributes.Directory) != 0);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException)
        {
            return Check.Unknown($"Consulta interrompida (código {ex.HResult:X8}).");
        }
    }

    // A raiz permanece viva na chamada nativa. Nenhuma opção desliga OBJ_DONT_REPARSE.
    internal static uint OpenExisting(string name, SafeFileHandle? parent, uint extraAccess,
        FileShare share, uint options, out SafeFileHandle handle)
    {
        bool held = false;
        IntPtr buffer = Marshal.StringToHGlobalUni(name);
        IntPtr unicode = IntPtr.Zero;
        try
        {
            parent?.DangerousAddRef(ref held);
            unicode = Marshal.AllocHGlobal(Marshal.SizeOf<UnicodeString>());
            ushort length = checked((ushort)(name.Length * 2));
            Marshal.StructureToPtr(new UnicodeString(length, (ushort)(length + 2), buffer), unicode, false);
            var attributes = new ObjectAttributes
            {
                Root = parent?.DangerousGetHandle() ?? IntPtr.Zero,
                Length = Marshal.SizeOf<ObjectAttributes>(), Name = unicode, Flags = CaseInsensitive | DontReparse
            };
            return NtOpenFile(out handle, ReadAttributes | Synchronize | extraAccess,
                ref attributes, out _, share, SynchronousNonAlert | options);
        }
        finally
        {
            if (held) parent!.DangerousRelease();
            Marshal.FreeHGlobal(unicode);
            Marshal.FreeHGlobal(buffer);
        }
    }

    internal static Check Interpret(uint status, bool control) => status switch
    {
        NameNotFound when control => Check.Ok("DEBUG.txt ausente nesta consulta; sem reserva de sessão."),
        NameNotFound or PathNotFound when !control => Check.Missing,
        AccessDenied => Check.Unknown("Acesso negado à consulta; não foi possível confirmar."),
        ReparseEncountered => Check.Fail("Redirecionamento bloqueado no caminho."),
        _ => Check.Unknown($"Consulta inconclusiva (NTSTATUS {status:X8}).")
    };

    [StructLayout(LayoutKind.Sequential)]
    private readonly record struct UnicodeString(ushort Length, ushort Capacity, IntPtr Buffer);
    [StructLayout(LayoutKind.Sequential)]
    private struct ObjectAttributes
    {
        public int Length;
        public IntPtr Root, Name;
        public uint Flags;
        public IntPtr Security, Quality;
    }
    [StructLayout(LayoutKind.Sequential)]
    private struct IoStatus { public IntPtr Status, Information; }
    [StructLayout(LayoutKind.Sequential)]
    internal struct TagInfo { public FileAttributes Attributes; public uint Tag; }

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern uint QueryDosDeviceW(string drive, [Out] char[] buffer, int count);
    [DllImport("ntdll.dll")]
    private static extern uint NtOpenFile(out SafeFileHandle handle, uint access, ref ObjectAttributes attributes,
        out IoStatus result, FileShare share, uint options);
    [DllImport("kernel32.dll", SetLastError = true)]
    internal static extern bool GetFileInformationByHandleEx(SafeFileHandle handle, int type, out TagInfo info, int size);
}

internal static partial class InitialIni
{
    // Não há argumento ou configuração para substituir a origem no aplicativo.
    private const string Origin = OperationalPaths.Ini;
}
