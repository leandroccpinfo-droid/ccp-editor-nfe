namespace CCP.EditorNFe.Tests;

internal static class Program
{
    private static readonly HashSet<string> cases = [];
    private static int failures;

    [STAThread]
    public static int Main(string[] args)
    {
        if (args is ["--nova-janela"]) return WindowTests.FreshProcess();
        using var network = new OperationalTests.NetworkObserver();
        JunctionTests.Run();
        if (args is not ["--junction"])
        {
            WindowsTests.Run();
            OperationalTests.Run();
            WindowTests.Run();
        }
        Console.WriteLine($"Eventos gerenciados de rede no processo principal do executor: {network.Events}");
        int expected = args is ["--junction"] ? 20 : 103;
        if (cases.Count != expected) throw new InvalidOperationException($"Esperadas {expected} verificações.");
        Console.WriteLine($"{cases.Count} verificações; {failures} falhas.");
        return failures == 0 ? 0 : 1;
    }

    internal static void Test(string id, bool success)
    {
        if (!cases.Add(id)) throw new InvalidOperationException($"Caso duplicado: {id}");
        if (!success) failures++;
        Console.WriteLine($"{id} {(success ? "APROVADO" : "REPROVADO")}");
    }
}
