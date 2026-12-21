namespace CCP.EditorNFe.Tests;

internal static class Program
{
    private static readonly HashSet<string> cases = [];
    private static int failures;

    [STAThread]
    public static int Main(string[] args)
    {
        if (args is ["--nova-janela"]) return WindowTests.FreshProcess();
        WindowsTests.Run();
        OperationalTests.Run();
        WindowTests.Run();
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
