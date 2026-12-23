using System.Diagnostics;
using System.Net.Http;

namespace CCP.EditorNFe.Tests;

internal static class Program
{
    private static readonly HashSet<string> cases = [];
    private static int failures;
    private const int NetworkFailure = 20;

    [STAThread]
    public static int Main(string[] args)
    {
        using var network = new NetworkObserver();
        Console.OutputEncoding = new System.Text.UTF8Encoding(false);
        bool fresh = args is ["--nova-janela", ..];
        bool control = args is ["--controle-http"] or ["--nova-janela", "--controle-http"];
        if (!control && args is not ([] or ["--junction"] or ["--nova-janela"])) return 2;

        int result = fresh ? WindowTests.FreshProcess() :
            control ? 0 : RunTests(args is ["--junction"]);
        if (control)
        {
            // Falha de reabertura ou evento prévio não comprova o funcionamento do detector.
            if (result != 0 || network.Events != 0) return 3;
            using var client = new HttpClient(new MemoryHandler());
            using var response = client.GetAsync("https://synthetic.invalid/").GetAwaiter().GetResult();
            if (!response.IsSuccessStatusCode || network.HttpStarts != 1) return 4;
        }

        string role = fresh ? "reabertura" : "principal";
        Console.WriteLine($"Rede gerenciada ({role}, controle={control}): {network.Events} evento(s), " +
            $"{network.HttpStarts} início(s) HTTP.");
        return network.Events == 0 ? result : NetworkFailure;
    }

    private static int RunTests(bool junctionOnly)
    {
        JunctionTests.Run();
        if (!junctionOnly)
        {
            WindowsTests.Run();
            OperationalTests.Run();
            WindowTests.Run();
            // A atividade deliberada ocorre somente nos processos de controle.
            Test("A01", RunChild("--controle-http") == NetworkFailure);
            Test("A02", RunChild("--nova-janela", "--controle-http") == NetworkFailure);
        }
        int expected = junctionOnly ? 20 : 114;
        if (cases.Count != expected) throw new InvalidOperationException($"Esperadas {expected} verificações.");
        Console.WriteLine($"{cases.Count} verificações; {failures} falhas.");
        return failures == 0 ? 0 : 1;
    }

    internal static int RunChild(params string[] args)
    {
        var info = new ProcessStartInfo(Environment.ProcessPath!)
        {
            UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true,
            StandardOutputEncoding = System.Text.Encoding.UTF8
        };
        foreach (string arg in args) info.ArgumentList.Add(arg);
        using var child = Process.Start(info)!;
        var output = child.StandardOutput.ReadToEndAsync();
        if (!child.WaitForExit(20000)) throw new TimeoutException("Processo de teste não encerrou.");
        Console.Write(output.GetAwaiter().GetResult());
        Console.WriteLine($"Saída do processo de teste: {child.ExitCode}");
        return child.ExitCode;
    }

    private sealed class MemoryHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken) => Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK));
    }

    internal static void Test(string id, bool success)
    {
        if (!cases.Add(id)) throw new InvalidOperationException($"Caso duplicado: {id}");
        if (!success) failures++;
        Console.WriteLine($"{id} {(success ? "APROVADO" : "REPROVADO")}");
    }
}
