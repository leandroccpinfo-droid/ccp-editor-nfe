using System.Text;
using System.IO;

namespace CCP.EditorNFe.Tests;

internal sealed class SyntheticEnvironment : IOperationalEnvironment
{
    public string? Ini = "[Empresa]\nLoja=1";
    public bool Denied;
    public Func<Identification>? IdentifyFromFixture;
    public int Reads, Searches;
    public Dictionary<string, Check> Folders { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, Check> Rights { get; } = new(StringComparer.OrdinalIgnoreCase);
    public Check Control = Check.Ok("Ausente.");
    public const string Custom = @"D:\Exemplo\XML\";

    public SyntheticEnvironment()
    {
        Add("01");
        Add("04");
        Folders[OperationalPaths.ControlDirectory] = Check.Ok("TEMPOR disponível.");
        Folders[Custom] = Check.Ok("Pasta personalizada.");
    }

    public void Add(string store)
    {
        Folders[OperationalPaths.Monitor(store)] = Check.Ok("Diretório disponível.");
        Folders[OperationalPaths.Xml(store)] = Check.Ok("XML disponível.");
    }

    public Identification Identify()
    {
        Reads++;
        if (IdentifyFromFixture != null) return IdentifyFromFixture();
        if (Denied) return new(null, Check.Unknown("Acesso negado."));
        if (Ini == null) return StoreIdentifier.Failure("INI ausente.");
        return StoreIdentifier.Read(new MemoryStream(Encoding.UTF8.GetBytes(Ini)));
    }

    public Check DirectoryAt(string path)
    {
        if (path == OperationalPaths.Monitor("01")) Searches++;
        return Folders.GetValueOrDefault(path, Check.Missing);
    }

    public Check Permissions(string path, bool operational) =>
        Rights.GetValueOrDefault(path, Check.Ok(WindowsPermissionEvaluator.Notice));

    public Check ControlAbsent() => Control;
}
