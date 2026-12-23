namespace CCP.EditorNFe;

internal sealed class EnvironmentValidator(IOperationalEnvironment environment)
{
    private Identification? initial;

    public Validation Start()
    {
        initial = environment.Identify();
        return Validate(null);
    }

    public Validation Revalidate(OperationalConfiguration current) => Validate(current);

    private Validation Validate(OperationalConfiguration? current)
    {
        var identification = initial ?? throw new InvalidOperationException("Identificação inicial pendente.");
        var details = new List<Diagnostic> { new("Identificação inicial (INI)", identification.Result, false) };
        var stores = new List<string>();
        var candidates = new Dictionary<string, Check>();
        bool incomplete = false;
        for (int i = 1; i <= 99; i++)
        {
            string number = i.ToString("00", System.Globalization.CultureInfo.InvariantCulture);
            var probe = environment.DirectoryAt(OperationalPaths.Monitor(number));
            candidates.Add(number, probe);
            if (probe.Passed) stores.Add(number);
            else if (probe != Check.Missing)
            {
                incomplete = true;
                details.Add(new($"Candidato {number}", probe, false));
            }
        }

        details.Add(new("Lojas", stores.Count > 0 ? Check.Ok($"{stores.Count} diretório(s) disponível(is).") :
            incomplete ? Check.Unknown("Nenhum diretório de loja confirmado; pesquisa incompleta.") :
            Check.Fail("Nenhum diretório de loja encontrado de 01 a 99.")));

        if (current == null)
        {
            string? detected = identification.Store;
            if (detected != null && !stores.Contains(detected))
            {
                details.Add(new($"Loja {detected} do INI", candidates[detected], false));
                detected = null;
            }
            current = OperationalConfiguration.Default(detected);
        }

        var monitor = current.Store is string store && candidates.TryGetValue(store, out var candidate)
            ? candidate : Check.Unknown("Selecione uma loja disponível em Configurações.");
        details.Add(new("Loja e diretório ACBr", monitor));
        AddPermissions("ACBr", monitor, current.Store == null ? "" : OperationalPaths.Monitor(current.Store), false);

        // Mesmo com a loja removida, verificar a pasta personalizada e o controle.
        var xml = current.Store == null ? Check.Unknown("Seleção de loja pendente.") :
            !OperationalPaths.ValidSyntax(current.Xml) ? Check.Fail("Informe um caminho XML absoluto local válido.") :
                environment.DirectoryAt(current.Xml);
        details.Add(new("Pasta XML", xml));
        AddPermissions("XML", xml, current.Xml, true);

        var temp = environment.DirectoryAt(OperationalPaths.ControlDirectory);
        details.Add(new("Diretório TEMPOR", temp));
        var permissions = AddPermissions("TEMPOR", temp, OperationalPaths.ControlDirectory, true);
        var control = temp.Passed ? environment.ControlAbsent() :
            Check.Unknown("Não foi possível verificar o diretório TEMPOR.");
        if (control.Passed && !permissions.Passed)
            control = Check.Unknown("Ausência não confirmada: permissões de TEMPOR não validadas.");
        details.Add(new("DEBUG.txt", control));
        return new(current, stores, details);

        Check AddPermissions(string label, Check parent, string path, bool operational)
        {
            var check = parent.Passed ? environment.Permissions(path, operational) :
                Check.Unknown($"Diretório {label} não confirmado.");
            details.Add(new($"Permissões {label}", check));
            return check;
        }
    }
}
