using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Ensaio002C;

// Perfil experimental MAS-01. Nenhuma escrita, chamada fiscal ou decisão de liberação.
public static class Perfil01 {
    static readonly XNamespace N="http://www.portalfiscal.inf.br/nfe";
    static readonly UTF8Encoding Utf8=new(false,true);
    const string Alfa="PRODUTO 1", Beta="PRODUTO TESTE BETA";
    static void Exigir(bool ok) { if(!ok) throw new InvalidDataException("Perfil recusado"); }
    static XElement Um(XElement pai,string nome) => pai.Elements(N+nome).Single();
    static string Texto(XElement pai,string nome) {
        var e=Um(pai,nome);
        Exigir(e.Nodes().Single().NodeType==XmlNodeType.Text && e.Value.Trim().Length>0);
        return e.Value;
    }
    static decimal Numero(XElement pai,string nome) {
        var s=Texto(pai,nome);
        Exigir(Regex.IsMatch(s,@"\A[0-9]{1,13}(\.[0-9]{1,10})?\z"));
        return XmlConvert.ToDecimal(s);
    }
    static bool Sequencia(XElement pai,params string[] nomes) =>
        pai.Elements().Select(e=>e.Name).SequenceEqual(nomes.Select(nome=>N+nome));

    // Descrever somente as ocorrências localizadas. Não alterar nem recompilar um XSD permissivo.
    static string[] Lacunas(XElement inf) {
        var erros=new List<string>();
        foreach(var e in inf.Descendants()) {
            bool vazio=!e.Nodes().Any() && !e.HasAttributes;
            var pai=e.Parent;
            switch(e.Name.LocalName) {
                case "xFant" when vazio && pai==inf.Element(N+"emit"):
                    erros.Add("emit/xFant"); break;
                case "esp" when vazio && pai.Name==N+"vol" && pai.Parent==inf.Element(N+"transp"):
                    erros.Add("vol/esp"); break;
                case "PISOutr": case "COFINSOutr":
                    if(Sequencia(e,"CST") && pai.Parent.Name==N+"imposto" &&
                        pai.Parent.Parent.Name==N+"det" && pai.Parent.Parent.Parent==inf &&
                        pai.Name.LocalName+"Outr"==e.Name.LocalName)
                        erros.Add(pai.Name.LocalName+"/"+e.Name.LocalName);
                    break;
                case "vICMSSTRet" when pai.Name==N+"ICMS60" && pai.Element(N+"pST")==null:
                    // Após erro de sequência o validador pode deixar de examinar o restante do grupo.
                    Exigir(pai.Parent.Name==N+"ICMS" && pai.Parent.Parent.Name==N+"imposto" &&
                        pai.Parent.Parent.Parent.Name==N+"det" && pai.Parent.Parent.Parent.Parent==inf &&
                        Sequencia(pai,"orig","CST","vBCSTRet","vICMSSTRet") && !e.HasAttributes &&
                        Regex.IsMatch(Texto(pai,"vICMSSTRet"),@"\A(0|[1-9][0-9]{0,12})\.[0-9]{2}\z"));
                    erros.Add("ICMS60/vICMSSTRet"); break;
                case "detPag" when pai==inf.Element(N+"pag") && Sequencia(e,"tPag"):
                    Exigir(pai.Elements(N+"detPag").Count()==1);
                    erros.Add("pag/detPag"); break;
            }
        }
        erros.Add("-/NFe");
        return erros.ToArray();
    }

    static string[] Conferir(byte[] bytes,string nome,string alvo,string ausente) {
        Exigir(Regex.IsMatch(nome,@"\A[0-9]{44}-nfe\.xml\z"));
        var d=Esquema01.Abrir(bytes);
        var raiz=d.Root;
        Exigir(raiz.Name=="nfeProc" && raiz.Attributes().Single().Name=="versao" &&
            raiz.Attribute("versao").Value=="4.00" && Sequencia(raiz,"NFe"));
        var nf=Um(raiz,"NFe");
        Exigir(nf.Attributes().Single().Name=="xmlns" && Sequencia(nf,"infNFe"));
        var inf=Um(nf,"infNFe");
        Exigir(inf.Attributes().Count()==2 && (string)inf.Attribute("versao")=="4.00" &&
            (string)inf.Attribute("Id")=="NFe"+nome.Substring(0,44));
        Exigir(d.Declaration?.Encoding==null || d.Declaration.Encoding.Equals("utf-8",StringComparison.OrdinalIgnoreCase));
        Exigir(d.DescendantNodes().All(o=>o.NodeType==XmlNodeType.Element ||
            (o.NodeType==XmlNodeType.Text && (o.Parent?.HasElements==false || string.IsNullOrWhiteSpace(((XText)o).Value)))));
        foreach(var e in inf.DescendantsAndSelf()) {
            Exigir(e.Name.Namespace==N && !Regex.IsMatch(e.Name.LocalName,
                @"\A(NFe|nfeProc|procNFe|Signature.*|Signed.*|Digest.*|KeyInfo|Reference|protNFe|infProt|nProt|cStat|ret.*NFe|enviNFe|evento|infEvento|infNFeSupl|autXML)\z",
                RegexOptions.IgnoreCase|RegexOptions.CultureInvariant));
            Exigir(e==inf || e.Name!=N+"infNFe");
            foreach(var a in e.Attributes())
                Exigir(a.Name.Namespace==XNamespace.None && !a.IsNamespaceDeclaration &&
                    (e==inf || (e.Name==N+"det" && a.Name=="nItem")));
        }
        var ide=Um(inf,"ide");
        Exigir(Texto(ide,"mod")=="55" && Texto(ide,"tpAmb")=="2");
        Um(inf,"emit");
        Um(inf,"dest");
        Um(inf,"pag");
        var itens=inf.Elements(N+"det").ToArray();
        Exigir(itens.Length==2);
        int pos=0, achados=0;
        decimal soma=0;
        foreach(var det in itens) {
            Exigir((string)det.Attribute("nItem")==(++pos).ToString());
            var prod=Um(det,"prod");
            var imposto=Um(det,"imposto");
            Um(imposto,"ICMS");
            Um(imposto,"PIS");
            Um(imposto,"COFINS");
            Texto(prod,"cProd");
            if(Texto(prod,"xProd")==alvo) achados++;
            Exigir(Texto(prod,"indTot")=="1");
            var valor=Numero(prod,"vProd");
            Exigir(valor>0 && Numero(prod,"qCom")>0 && Numero(prod,"qTrib")>0 &&
                Numero(prod,"qCom")*Numero(prod,"vUnCom")==valor &&
                Numero(prod,"qTrib")*Numero(prod,"vUnTrib")==valor);
            soma+=valor;
        }
        var total=Um(Um(inf,"total"),"ICMSTot");
        Exigir(Numero(total,"vProd")==soma && Numero(total,"vNF")==soma);
        foreach(string campo in new[]{"vFrete","vSeg","vDesc","vOutro","vIPI","vII","vST","vFCPST","vIPIDevol","vICMSDeson"})
            Exigir(Numero(total,campo)==0);
        Exigir(achados==1 && !raiz.Value.Contains(ausente) &&
            raiz.Value.Split(alvo,StringSplitOptions.None).Length==2);
        var bruto=Utf8.GetString(bytes);
        Exigir(!bruto.Contains(ausente) && bruto.Split(alvo,StringSplitOptions.None).Length==2 &&
            bruto.Contains("<xProd>"+alvo+"</xProd>"));
        var diagnostico=Esquema01.Diagnostico(bytes);
        Exigir(diagnostico.SequenceEqual(Lacunas(inf)));
        return diagnostico;
    }

    public static string[] Examinar(byte[] original,string nome) => Conferir(original,nome,Alfa,Beta);
    internal static byte[] Preparar(byte[] original,string nome) {
        var antes=Examinar(original,nome);
        var proposta=Utf8.GetBytes(Utf8.GetString(original).Replace(Alfa,Beta));
        Exigir(antes.SequenceEqual(Conferir(proposta,nome,Beta,Alfa)));
        return proposta;
    }
}
