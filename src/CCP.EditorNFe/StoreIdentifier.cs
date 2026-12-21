using System.IO;
using System.Text;

namespace CCP.EditorNFe;

internal static class StoreIdentifier
{
    public static Identification Failure(string message) => new(null, Check.Fail(message));

    public static Identification Read(Stream input)
    {
        // Sem BOM, Latin1 conserva os bytes ASCII necessários, inclusive em INIs ANSI.
        using var reader = new StreamReader(input, Encoding.Latin1, detectEncodingFromByteOrderMarks: true);
        string? store = null;
        bool company = false, found = false;
        while (reader.ReadLine() is { } line)
        {
            var text = line.AsSpan().Trim();
            if (text.IsEmpty || text[0] is ';' or '#') continue;
            if (text[0] == '[')
            {
                int end = text.IndexOf(']');
                if (end < 0) return Failure("Seção inválida no INI.");
                var tail = text[(end + 1)..].Trim();
                if (!tail.IsEmpty && tail[0] is not (';' or '#')) return Failure("Seção ambígua no INI.");
                company = text[1..end].Trim().Equals("Empresa", StringComparison.OrdinalIgnoreCase);
                found |= company;
                continue;
            }
            if (!company) continue;
            int equals = text.IndexOf('=');
            if (equals < 0 || !text[..equals].Trim().Equals("Loja", StringComparison.OrdinalIgnoreCase)) continue;
            var value = text[(equals + 1)..].Trim();
            if (value.Length is not (1 or 2) || !char.IsAsciiDigit(value[0]) ||
                !char.IsAsciiDigit(value[^1]) || value is "0" or "00")
                return Failure("Valor de Loja inválido no INI.");
            var normalized = value.ToString().PadLeft(2, '0');
            if (store != null && store != normalized) return Failure("Identificação ambígua: lojas divergentes no INI.");
            store = normalized;
        }
        return store == null ? Failure(found ? "Chave Loja ausente." : "Seção Empresa ausente.") :
            new(store, Check.Ok($"Loja {store} identificada no INI."));
    }
}
