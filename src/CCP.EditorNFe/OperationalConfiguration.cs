using System.IO;
using System.Text.RegularExpressions;

namespace CCP.EditorNFe;

internal static partial class OperationalPaths
{
    public const string Ini = @"C:\AFM-3000\ARQ\CCPinfo.ini";
    public const string ControlDirectory = @"C:\TEMPOR";
    public const string Control = ControlDirectory + @"\DEBUG.txt";
    public static string Monitor(string store) => $@"C:\ACBrMonitorPLUS{store}";
    public static string Xml(string store) => Monitor(store) + @"\XML\";

    // Nenhuma consulta ao sistema de arquivos durante a análise léxica.
    public static bool ValidSyntax(string path)
    {
        if (path.Length is < 3 or > 32000 || !char.IsAsciiLetter(path[0]) ||
            path[1] != ':' || path[2] != '\\' || path.Contains('/')) return false;
        if (path.Length == 3) return true;
        foreach (string part in Path.TrimEndingDirectorySeparator(path)[3..].Split('\\'))
        {
            if (part.Length is 0 or > 255 || part.EndsWith('.') || part.EndsWith(' ') ||
                part.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || Device().IsMatch(part))
                return false;
        }
        return true;
    }

    [GeneratedRegex(@"^(CON|AUX|PRN|NUL|CONIN\$|CONOUT\$|(?:COM|LPT)[0-9¹²³]) *(?:\.|$)",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Device();
}

internal sealed record OperationalConfiguration(string? Store, string Xml)
{
    public static OperationalConfiguration Default(string? store) =>
        new(store, store is null ? "" : OperationalPaths.Xml(store));
}

internal enum Outcome { Passed, Failed, Unknown }
internal sealed record Check(Outcome Status, string Reason)
{
    public static readonly Check Missing = Fail("Caminho inexistente.");
    public bool Passed => Status == Outcome.Passed;
    public static Check Ok(string text) => new(Outcome.Passed, text);
    public static Check Fail(string text) => new(Outcome.Failed, text);
    public static Check Unknown(string text) => new(Outcome.Unknown, text);
}

internal sealed record Identification(string? Store, Check Result);
internal sealed record Diagnostic(string Resource, Check Result, bool Required = true)
{
    public bool Blocks => Required && !Result.Passed;
    public string Display => $"{Resource} — {Result.Status switch
    {
        Outcome.Passed => "Aprovado",
        Outcome.Failed => "Falha",
        _ => "Não verificado"
    }}: {Result.Reason}{(Required ? "" : " (informativo)")}";
}

internal sealed record Validation(OperationalConfiguration Configuration,
    IReadOnlyList<string> Stores, IReadOnlyList<Diagnostic> Details)
{
    public bool Ready => !Details.Any(item => item.Blocks);
    public string Summary => Ready ? "Ambiente aprovado preliminarmente." :
        $"Ambiente bloqueado · {Details.Count(d => d.Blocks)} impedimento(s).";
}

internal interface IOperationalEnvironment
{
    Identification Identify();
    Check DirectoryAt(string path);
    Check Permissions(string path, bool operational);
    Check ControlAbsent();
}
