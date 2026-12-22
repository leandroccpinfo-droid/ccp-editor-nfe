using static CCP.EditorNFe.Tests.Program;
using static CCP.EditorNFe.OperationalPaths;
using static CCP.EditorNFe.Tests.SyntheticEnvironment;

namespace CCP.EditorNFe.Tests;

internal static class OperationalTests
{
    public static void Run()
    {
        static Validation StartWith(string? ini, bool denied = false) =>
            new EnvironmentValidator(new SyntheticEnvironment { Ini = ini, Denied = denied }).Start();
        static bool Manual(Validation report) => report.Configuration.Store == null && !report.Ready &&
            !report.Details[0].Result.Passed && report.Details.Any(d => d.Result.Reason.Contains("Selecione"));

        var env = new SyntheticEnvironment();
        var validator = new EnvironmentValidator(env);
        var initial = validator.Start();
        Test("TA-01", initial.Configuration.Store == "01");
        Test("TA-02", StartWith("[Empresa]\nLoja=04").Configuration.Store == "04");
        env.Add("99");
        env.Ini = "[Empresa]\nLoja=99";
        Test("TA-03", validator.Start().Configuration.Store == "99");
        Test("TA-04", Manual(StartWith(null)));
        Test("TA-05", Manual(StartWith(null, true)));
        Test("TA-06", Manual(StartWith("[Outra]\nLoja=1")));
        Test("TA-07", Manual(StartWith("[Empresa]\nOutra=1")));
        Test("TA-08", new[] { "", "texto", "00", "0", "100", "-1", "+2", "001", "１" }
            .All(v => Manual(StartWith("[Empresa]\nLoja=" + v))));
        Test("TA-09", validator.Start().Stores.SequenceEqual(["01", "04", "99"]));
        foreach (string other in new[] { "00", "1", "100", "A1", "04extra" }) env.Add(other);
        Test("TA-10", validator.Start().Stores.SequenceEqual(["01", "04", "99"]));
        var mismatch = StartWith("[Empresa]\nLoja=32");
        Test("TA-11", !mismatch.Ready && mismatch.Configuration.Store == null &&
            mismatch.Details.Any(d => d.Resource.Contains("32") && !d.Result.Passed) && mismatch.Stores.Count == 2);
        Test("S01", Manual(StartWith("[Empresa]\nLoja=1\nLoja=4")) &&
            StartWith("[empresa]\n loja = 1\nLoja=01").Configuration.Store == "01");
        Test("TB-01", initial.Configuration.Xml == @"C:\ACBrMonitorPLUS01\XML\");
        Test("TB-02", OperationalConfiguration.Default("32").Xml == @"C:\ACBrMonitorPLUS32\XML\");

        env = new SyntheticEnvironment();
        validator = new(env);
        var config = validator.Start().Configuration;
        Test("TC-01", validator.Revalidate(config).Ready);
        var custom = config with { Xml = Custom };
        Test("TB-03", validator.Revalidate(custom).Ready && validator.Revalidate(custom).Configuration == custom);
        Test("TB-04", !validator.Revalidate(config with { Xml = @"D:\Ausente" }).Ready);
        var monitor = OperationalPaths.Monitor("01");
        env.Folders.Remove(monitor);
        var removed = validator.Revalidate(custom);
        Test("TC-02", !removed.Ready && removed.Configuration == custom && !removed.Stores.Contains("01"));
        env.Add("01");
        env.Folders.Remove(Xml("01"));
        Test("TC-03", !validator.Revalidate(config).Ready);
        env.Folders.Remove(ControlDirectory);
        var multiple = validator.Revalidate(config);
        Test("TC-04", multiple.Details.Any(d => d.Resource == "Diretório TEMPOR" && d.Blocks));
        Test("TC-09", multiple.Details.Count(d => d.Result.Status == Outcome.Failed) == 2 &&
            multiple.Details.Count(d => d.Result.Status == Outcome.Unknown) == 3);
        Test("TC-10", multiple.Details.Any(d => d.Resource == "Permissões XML" && d.Result.Status == Outcome.Unknown));
        env.Add("01");
        env.Folders[ControlDirectory] = Check.Ok("Disponível.");
        env.Rights[Xml("01")] = Check.Fail("Negado.");
        Test("TC-05", !validator.Revalidate(config).Ready);
        env.Rights.Clear();
        env.Rights[ControlDirectory] = Check.Fail("Negado.");
        Test("TC-06", !validator.Revalidate(config).Ready);
        env.Rights.Clear();
        env.Rights[Xml("01")] = Check.Unknown("Direitos inconclusivos.");
        bool xmlUnknown = !validator.Revalidate(config).Ready;
        env.Rights.Clear();
        env.Rights[monitor] = Check.Fail("Negado.");
        bool monitorDenied = !validator.Revalidate(config).Ready;
        env.Rights.Clear();
        env.Rights[ControlDirectory] = Check.Unknown("Direitos inconclusivos.");
        var tempUnknown = validator.Revalidate(config);
        env.Rights.Clear();
        Test("S05", xmlUnknown && monitorDenied && !tempUnknown.Ready &&
            tempUnknown.Details.Any(d => d.Resource == "DEBUG.txt" && d.Result.Status == Outcome.Unknown) &&
            validator.Revalidate(config).Ready);
        env.Control = Check.Fail("DEBUG.txt preexistente.");
        Test("TC-07", !validator.Revalidate(config).Ready);
        env.Control = Check.Unknown("Acesso negado.");
        Test("TC-08", !validator.Revalidate(config).Ready &&
            WindowsOperationalEnvironment.Interpret(0xC0000022, true).Status == Outcome.Unknown);
        env.Control = Check.Ok("Ausente.");
        Test("TC-11", validator.Revalidate(config).Ready);
        env.Add("32");
        Test("TC-12", validator.Revalidate(config).Stores.Contains("32"));
        Test("TC-13", validator.Revalidate(custom).Configuration == custom);
        env.Ini = "[Empresa]\nLoja=04";
        Test("TC-14", validator.Revalidate(custom).Configuration == custom && env.Reads == 1);
        var noSelection = OperationalConfiguration.Default(null);
        Test("S04", validator.Revalidate(noSelection).Configuration == noSelection);
        env.Ini = null;
        Test("S13", Manual(validator.Start()) && validator.Revalidate(config).Ready);
        PathPolicy();
    }

    private static void PathPolicy()
    {
        string[] invalid = ["", "relativo", @"C:relativo", @"\\host.invalid\pasta", @"\\?\C:\pasta",
            @"\\.\NUL", @"C:\pasta\..\outra", "C:/local", @"C:\NUL.txt", @"C:\a:b", @"C:\arquivo "];
        int queries = 0;
        Test("S07", invalid.All(p => WindowsOperationalEnvironment.Resolve(p, _ =>
            { queries++; return null; }) == null) && queries == 0);
        string[] unsafeDrives = [@"\Device\Mup\host.invalid\pasta", @"\Device\LanmanRedirector\host.invalid",
            @"\??\UNC\host.invalid", @"\Device\HarddiskVolume1\invalid"];
        Test("S08", unsafeDrives.All(d => WindowsOperationalEnvironment.Resolve(@"Z:\folder", _ => d) == null) &&
            WindowsOperationalEnvironment.Resolve(Custom, _ => @"\Device\HarddiskVolume5") ==
                @"\Device\HarddiskVolume5\Exemplo\XML");
        using var network = new NetworkObserver();
        Test("S14", invalid.All(p => new WindowsOperationalEnvironment().DirectoryAt(p) ==
                Check.Unknown("Caminho inválido ou volume local seguro não confirmado.")) &&
            WindowsOperationalEnvironment.Interpret(0xC000050B, false).Status == Outcome.Failed &&
            network.Events == 0);
        Console.WriteLine($"Eventos gerenciados de rede nas rejeições: {network.Events}");
    }

    internal sealed class NetworkObserver : System.Diagnostics.Tracing.EventListener
    {
        private int events;
        public int Events => Volatile.Read(ref events);
        protected override void OnEventSourceCreated(System.Diagnostics.Tracing.EventSource source)
        {
            if (source.Name is "System.Net.Sockets" or "System.Net.NameResolution" or "System.Net.Http")
                EnableEvents(source, System.Diagnostics.Tracing.EventLevel.Verbose);
        }
        protected override void OnEventWritten(System.Diagnostics.Tracing.EventWrittenEventArgs e) =>
            Interlocked.Increment(ref events);
    }
}
