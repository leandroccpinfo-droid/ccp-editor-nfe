using System.Xml.Linq;

namespace CCP.EditorNFe;

// Fragmento sintético: não é um documento fiscal válido para emissão.
internal sealed class DemoSession
{
    private readonly XElement original = XElement.Parse("""
        <infNFe xmlns="http://www.portalfiscal.inf.br/nfe">
          <ide><mod>55</mod><natOp>Operação demonstrativa</natOp></ide>
          <det nItem="1"><prod><cProd>DEMO-01</cProd><xProd>Caderno de exemplo</xProd></prod></det>
          <det nItem="2"><prod><cProd>DEMO-02</cProd><xProd>Pasta de exemplo</xProd></prod></det>
          <infAdic><infCpl>Dados sintéticos para demonstração.</infCpl></infAdic>
        </infNFe>
        """);

    private static readonly XNamespace Nfe = "http://www.portalfiscal.inf.br/nfe";
    private readonly XElement working;

    public DemoSession() => working = new XElement(original);

    public string OriginalXml => original.ToString();
    public string WorkingXml => working.ToString();
    public string Model => working.Element(Nfe + "ide")!.Element(Nfe + "mod")!.Value;
    public string Operation => working.Element(Nfe + "ide")!.Element(Nfe + "natOp")!.Value;
    public string Notes => working.Element(Nfe + "infAdic")!.Element(Nfe + "infCpl")!.Value;

    public IEnumerable<Product> Products => working.Elements(Nfe + "det").Select(item => new Product(item));
    public sealed class Product(XElement item)
    {
        private XElement Field(string name) => item.Element(Nfe + "prod")!.Element(Nfe + name)!;
        public string Number => item.Attribute("nItem")!.Value;
        public string Code => Field("cProd").Value;
        public string Description { get => Field("xProd").Value; set => Field("xProd").Value = value; }
        public string Label => $"{Number} · {Code}";
    }

    public sealed record Change(string Item, string Field, string Before, string After);

    public IEnumerable<Change> Changes()
    {
        foreach (var (before, after) in original.Elements(Nfe + "det").Select(x => new Product(x)).Zip(Products))
        {
            if (before.Description != after.Description)
                yield return new(after.Number, "xProd", before.Description, after.Description);
        }
    }
}
