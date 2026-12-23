using System.IO;
using System.Security.Cryptography;
using static CCP.EditorNFe.Tests.Program;
using FixtureIni = CCP.EditorNFe.Tests.Fixtures.InitialIni;

namespace CCP.EditorNFe.Tests;

internal static partial class WindowTests
{
    // A interface recebe os caminhos lógicos. As consultas nativas ficam restritas à massa local.
    private sealed class Scenario(string root) : IOperationalEnvironment
    {
        private readonly WindowsOperationalEnvironment windows = new();
        internal int Identifications { get; private set; }

        public Identification Identify()
        {
            Identifications++;
            return FixtureIni.Read();
        }

        private string Map(string path) => path switch
        {
            OperationalPaths.ControlDirectory => Path.Combine(root, "TEMPOR"),
            SyntheticEnvironment.Custom => Path.Combine(root, "Personalizada"),
            var p when p == OperationalPaths.Xml("04") => Path.Combine(root, "ACBrMonitorPLUS04", "XML"),
            var p when p == OperationalPaths.Monitor("04") => Path.Combine(root, "ACBrMonitorPLUS04"),
            _ => throw new InvalidOperationException("Consulta fora da massa local.")
        };

        public Check DirectoryAt(string path) =>
            path.StartsWith(@"C:\ACBrMonitorPLUS", StringComparison.Ordinal) &&
            path != OperationalPaths.Monitor("04") && path != OperationalPaths.Xml("04")
                ? Check.Missing : windows.DirectoryAt(Map(path));
        public Check Permissions(string path, bool operational) => windows.Permissions(Map(path), operational);
        public Check ControlAbsent() =>
            WindowsOperationalEnvironment.ProbeControl(Path.Combine(root, "TEMPOR", "DEBUG.txt"));
    }

    private static void VerifyLocalScenario()
    {
        using var fixture = new LocalFixture();
        string root = fixture.Root;
        string origin = Directory.CreateDirectory(Path.Combine(root, "AFM-3000")).FullName;
        string data = Directory.CreateDirectory(Path.Combine(root, "Dados")).FullName;
        string ini = Path.Combine(data, "CCPinfo.ini");
        string xml = Directory.CreateDirectory(Path.Combine(root, "ACBrMonitorPLUS04", "XML")).FullName;
        string custom = Directory.CreateDirectory(Path.Combine(root, "Personalizada")).FullName;
        string temp = Directory.CreateDirectory(Path.Combine(root, "TEMPOR")).FullName;
        string debug = Path.Combine(temp, "DEBUG.txt");
        string arq = Path.Combine(origin, "ARQ");
        JunctionTests.Link(arq, data);
        FixtureIni.Origin = Path.Combine(arq, "CCPinfo.ini");
        File.WriteAllText(ini, "[Empresa]\nLoja=4");
        var before = SHA256.HashData(File.ReadAllBytes(ini));
        var env = new Scenario(root);
        Show(env);
        bool SelectionKept() => window.StorePreview.Text == "04" &&
            window.FolderPreview.Text == SyntheticEnvironment.Custom && env.Identifications == 1;
        Test("A03", window.StartButton.IsEnabled && window.StorePreview.Text == "04" &&
            window.FolderPreview.Text == OperationalPaths.Xml("04") && window.DiagnosticText.Text.Contains("Loja 04 identificada") &&
            before.SequenceEqual(SHA256.HashData(File.ReadAllBytes(ini))));
        Edit(dialog => { dialog.FolderInput.Text = SyntheticEnvironment.Custom; Click(dialog.Apply); });
        File.WriteAllText(ini, "[Empresa]\nLoja=01");
        Directory.Delete(custom);
        Refresh();
        bool missing = SelectionKept() && !window.StartButton.IsEnabled && !Directory.Exists(custom);
        Directory.CreateDirectory(custom);
        Refresh();
        Test("A04", missing && SelectionKept() && window.StartButton.IsEnabled);

        File.WriteAllText(debug, "controle sintético");
        var control = new FileInfo(debug);
        byte[] descriptor = control.GetAccessControl().GetSecurityDescriptorBinaryForm();
        var content = SHA256.HashData(File.ReadAllBytes(debug));
        Click(window.StartButton);
        Wait(() => window.RefreshButton.IsEnabled);
        Test("A05", window.Start.IsVisible && !window.StartButton.IsEnabled && SelectionKept() &&
            window.Warning.Text.Contains("DEBUG.txt preexistente") &&
            content.SequenceEqual(SHA256.HashData(File.ReadAllBytes(debug))) &&
            descriptor.SequenceEqual(control.GetAccessControl().GetSecurityDescriptorBinaryForm()));
        File.Delete(debug);
        Directory.Delete(custom);
        JunctionTests.Link(custom, xml);
        Refresh();
        Test("A06", SelectionKept() && !window.StartButton.IsEnabled &&
            window.DiagnosticText.Text.Contains("Pasta XML — Falha") && Directory.Exists(xml));
        Directory.Delete(custom);
        Directory.CreateDirectory(custom);
        Refresh();
        Test("A07", SelectionKept() && window.StartButton.IsEnabled && !File.Exists(debug));
        Test("A11", ObserveChanges([data, temp, xml, custom], () =>
        {
            Refresh();
            Click(window.StartButton);
            Wait(() => window.Waiting.IsVisible);
            Click(window, "Cancelar");
            window.Close();
        }));

        Show(env);
        Test("A08", env.Identifications == 2 && !window.StartButton.IsEnabled &&
            window.StorePreview.Text == "Não selecionada" && window.FolderPreview.Text == "" &&
            window.Warning.Text.Contains("Loja 01 do INI"));
        Edit(dialog => { dialog.Store.SelectedItem = "04"; Click(dialog.Apply); });
        Test("A09", window.StartButton.IsEnabled && window.StorePreview.Text == "04" &&
            window.FolderPreview.Text == OperationalPaths.Xml("04") && env.Identifications == 2);
        window.Close();
        Test("A10", File.ReadAllText(ini) == "[Empresa]\nLoja=01" &&
            Directory.GetFileSystemEntries(data).SequenceEqual([ini]) &&
            new[] { temp, xml, custom }.All(p => !Directory.EnumerateFileSystemEntries(p).Any()));
    }

    // Escopo local e não recursivo. O marcador do executor confirma a entrega das notificações
    // em cada diretório após a operação. Erro de observação ou espera esgotada reprova o caso.
    private static bool ObserveChanges(string[] paths, Action exercise)
    {
        var watchers = new List<FileSystemWatcher>();
        var delivered = new System.Collections.Concurrent.ConcurrentDictionary<string, bool>();
        int unexpected = 0;
        string marker = Guid.NewGuid().ToString("N") + ".probe";
        void Observe(object sender, FileSystemEventArgs e)
        {
            if (e.Name != marker) Interlocked.Increment(ref unexpected);
            else if (e.ChangeType == WatcherChangeTypes.Deleted) delivered.TryAdd(e.FullPath, true);
        }
        try
        {
            foreach (string path in paths)
            {
                var watcher = new FileSystemWatcher(path)
                {
                    NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName |
                        NotifyFilters.LastWrite | NotifyFilters.Size | NotifyFilters.Security
                };
                watchers.Add(watcher);
                watcher.Created += Observe;
                watcher.Changed += Observe;
                watcher.Deleted += Observe;
                watcher.Renamed += Observe;
                watcher.Error += (_, _) => Interlocked.Increment(ref unexpected);
                watcher.EnableRaisingEvents = true;
            }
            exercise();
            foreach (string path in paths)
            {
                string file = Path.Combine(path, marker);
                File.Open(file, FileMode.CreateNew, FileAccess.Write).Dispose();
                File.Delete(file);
            }
            bool received = SpinWait.SpinUntil(() => delivered.Count == paths.Length, 5000);
            Console.WriteLine($"A11: {delivered.Count} marcadores removidos, {unexpected} notificações inesperadas.");
            return received && Volatile.Read(ref unexpected) == 0;
        }
        finally
        {
            foreach (var watcher in watchers) watcher.Dispose();
        }
    }
}
