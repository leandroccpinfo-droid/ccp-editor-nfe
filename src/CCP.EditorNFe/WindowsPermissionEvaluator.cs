using Microsoft.Win32.SafeHandles;
using System.Runtime.InteropServices;
using System.Security.Principal;

namespace CCP.EditorNFe;

internal static class WindowsPermissionEvaluator
{
    private const uint ReadAttributes = 0x80, ListDirectory = 1, AddFile = 2;
    private const uint OwnerGroupDacl = 7;
    private const int FileObject = 1, SecurityImpersonation = 2, InsufficientBuffer = 122;
    internal const string Notice = "Permissões aparentemente suficientes. A validação é preliminar e não garante o sucesso de futuras operações de gravação.";

    public static Check Evaluate(SafeFileHandle directory, bool operational)
    {
        uint error = GetSecurityInfo(directory, FileObject, OwnerGroupDacl, out _, out _, out _, out _, out var descriptor);
        if (error != 0) return Check.Unknown($"Descritor de segurança indisponível (Win32 {error}).");
        try { return EvaluateDescriptor(descriptor, operational); }
        finally { LocalFree(descriptor); }
    }

    internal static Check EvaluateDescriptor(IntPtr descriptor, bool operational)
    {
        try
        {
            // GetCurrent() usa a identidade da thread em representação ou, na ausência, a do processo.
            using var user = WindowsIdentity.GetCurrent(TokenAccessLevels.Query | TokenAccessLevels.Duplicate);
            if (!DuplicateToken(user.AccessToken, SecurityImpersonation, out var token))
                return Check.Unknown($"Token de representação indisponível (Win32 {Marshal.GetLastWin32Error()}).");
            using (token)
            {
                // FILE_GENERIC_READ/WRITE/EXECUTE e FILE_ALL_ACCESS; a máscara pedida
                // já contém somente direitos específicos do diretório.
                var mapping = new GenericMapping(0x120089, 0x120116, 0x1200A0, 0x1F01FF);
                uint requested = ReadAttributes | (operational ? ListDirectory | AddFile : 0);
                uint size = 0;
                if (AccessCheck(descriptor, token, requested, ref mapping, IntPtr.Zero, ref size, out _, out _) ||
                    Marshal.GetLastWin32Error() != InsufficientBuffer || size is 0 or > 65536)
                    return Check.Unknown("Não foi possível dimensionar a consulta de permissões.");
                IntPtr privileges = Marshal.AllocHGlobal((int)size);
                try
                {
                    if (!AccessCheck(descriptor, token, requested, ref mapping, privileges, ref size,
                        out uint granted, out bool allowed))
                        return Check.Unknown($"AccessCheck indisponível (Win32 {Marshal.GetLastWin32Error()}).");
                    return allowed && (granted & requested) == requested ? Check.Ok(Notice) :
                        Check.Fail(operational ? "Permissões insuficientes para atributos, listagem ou adição de arquivos." :
                            "Permissão insuficiente para consultar atributos.");
                }
                finally { Marshal.FreeHGlobal(privileges); }
            }
        }
        catch (Exception ex) when (ex is System.Security.SecurityException or UnauthorizedAccessException)
        {
            return Check.Unknown("Não foi possível avaliar a identidade efetiva.");
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private readonly record struct GenericMapping(uint Read, uint Write, uint Execute, uint All);

    [DllImport("advapi32.dll")]
    private static extern uint GetSecurityInfo(SafeFileHandle handle, int type, uint information,
        out IntPtr owner, out IntPtr group, out IntPtr dacl, out IntPtr sacl, out IntPtr descriptor);
    [DllImport("kernel32.dll")]
    private static extern IntPtr LocalFree(IntPtr memory);
    [DllImport("advapi32.dll", SetLastError = true)]
    private static extern bool DuplicateToken(SafeAccessTokenHandle source, int level, out SafeAccessTokenHandle token);
    [DllImport("advapi32.dll", SetLastError = true)]
    private static extern bool AccessCheck(IntPtr descriptor, SafeAccessTokenHandle token, uint desired,
        ref GenericMapping mapping, IntPtr privileges, ref uint size, out uint granted, out bool allowed);
}
