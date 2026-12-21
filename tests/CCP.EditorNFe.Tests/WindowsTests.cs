using System.IO;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using static CCP.EditorNFe.Tests.Program;

namespace CCP.EditorNFe.Tests;

internal static class WindowsTests
{
    public static void Run()
    {
        var windows = new WindowsOperationalEnvironment();
        var root = Directory.CreateTempSubdirectory("CCP-002B-");
        var ini = Path.Combine(root.FullName, "CCPinfo.ini");
        var xml = Path.Combine(root.FullName, "synthetic.xml");
        var control = Path.Combine(root.FullName, "DEBUG.txt");
        try
        {
            File.WriteAllText(ini, "[Empresa]\nLoja=04");
            File.WriteAllText(xml, "<synthetic/>");
            var integrity = Snapshot(root);
            var acl = root.GetAccessControl().GetSecurityDescriptorBinaryForm();
            var attributes = windows.Permissions(root.FullName, false);
            var operational = windows.Permissions(root.FullName, true);
            Console.WriteLine($"AccessCheck 0x80: {attributes}; 0x83: {operational}");
            Test("N01", windows.DirectoryAt(root.FullName).Passed && attributes.Passed && operational.Passed);
            Test("N02", DenyByDescriptor().Status == Outcome.Failed);
            Test("TE-01", WindowsOperationalEnvironment.ReadIni(ini).Store == "04" && Snapshot(root) == integrity);
            Test("TE-02", WindowsOperationalEnvironment.ProbeControl(control).Passed && !File.Exists(control));
            Test("TE-06", windows.DirectoryAt(Path.Combine(root.FullName, "missing")).Status == Outcome.Failed &&
                root.GetDirectories().Length == 0);
            Test("TE-07", integrity == Snapshot(root));
            Test("TE-08", acl.SequenceEqual(root.GetAccessControl().GetSecurityDescriptorBinaryForm()));

            var xmlProbe = windows.DirectoryAt(xml);
            var afterXmlProbe = Snapshot(root);
            Test("TE-12", afterXmlProbe == integrity && xmlProbe.Status == Outcome.Failed);

            File.WriteAllText(control, "controle sintetico");
            var file = new FileInfo(control);
            var owner = file.GetAccessControl().GetOwner(typeof(SecurityIdentifier));
            string before = Snapshot(root);
            var result = WindowsOperationalEnvironment.ProbeControl(control);
            Test("TE-03", result.Status == Outcome.Failed && File.Exists(control));
            Test("TE-04", before == Snapshot(root));
            Test("TE-05", owner != null && owner.Equals(file.GetAccessControl().GetOwner(typeof(SecurityIdentifier))));
            File.Delete(control);
            Directory.CreateDirectory(control);
            Test("S06", WindowsOperationalEnvironment.ProbeControl(control).Status == Outcome.Failed);
            Test("N03", WindowsOperationalEnvironment.ProbeControl(Path.Combine(root.FullName, "missing", "DEBUG.txt")).Status == Outcome.Unknown);
            // Junção inteiramente local, criada só pelo executor de testes.
            var start = new System.Diagnostics.ProcessStartInfo("powershell.exe")
            {
                WorkingDirectory = root.FullName, UseShellExecute = false, CreateNoWindow = true,
                Arguments = "-NoProfile -NonInteractive -Command \"New-Item -ItemType Junction -Path link -Target (Resolve-Path DEBUG.txt).Path -ErrorAction Stop | Out-Null\""
            };
            using var process = System.Diagnostics.Process.Start(start)!;
            process.WaitForExit();
            var link = Path.Combine(root.FullName, "link");
            var final = windows.DirectoryAt(link);
            var middle = WindowsOperationalEnvironment.ProbeControl(Path.Combine(link, "DEBUG.txt"));
            Console.WriteLine($"Junção: {final.Reason}; intermediária: {middle.Reason}");
            Test("N04", process.ExitCode == 0 && !final.Passed && !middle.Passed);
            using var user = WindowsIdentity.GetCurrent();
            Test("TE-09", !new WindowsPrincipal(user).IsInRole(WindowsBuiltInRole.Administrator));
        }
        finally
        {
            // Remover a junção antes de remover seu destino local.
            var junction = new DirectoryInfo(Path.Combine(root.FullName, "link"));
            if (junction.LinkTarget != null) junction.Delete();
            root.Delete(true);
        }
    }

    private static string Snapshot(DirectoryInfo root) =>
        string.Join('|', root.GetFiles().OrderBy(f => f.Name).Select(f =>
            f.Name + Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(f.FullName)))));

    private static Check DenyByDescriptor()
    {
        // DACL vazia só na memória; nenhuma ACL é aplicada na máquina.
        var deny = new RawSecurityDescriptor("O:SYG:SYD:");
        var bytes = new byte[deny.BinaryLength];
        deny.GetBinaryForm(bytes, 0);
        var pinned = GCHandle.Alloc(bytes, GCHandleType.Pinned);
        try { return WindowsPermissionEvaluator.EvaluateDescriptor(pinned.AddrOfPinnedObject(), true); }
        finally { pinned.Free(); }
    }
}
