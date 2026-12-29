using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace Ensaio002C;

// Somente leitura. Nenhuma operação sobre o emissor ou o controle.
public sealed class Leitura01 {
    [StructLayout(LayoutKind.Sequential)]
    struct Info {
        public uint attr,ct1,ct2,at1,at2,wt1,wt2,volume,high,low,links,idHigh,idLow;
    }
    [DllImport("kernel32.dll", CharSet=CharSet.Unicode, SetLastError=true)]
    static extern SafeFileHandle CreateFileW(string p,uint access,uint share,IntPtr attr,uint mode,uint flags,IntPtr template);
    [DllImport("kernel32.dll", SetLastError=true)]
    static extern bool GetFileInformationByHandle(SafeFileHandle h, out Info i);

    public readonly byte[] Bytes;
    public readonly string Id;
    public readonly DateTime Criado, Gravado;

    public Leitura01(string caminho) {
        if(!Path.IsPathFullyQualified(caminho) || !caminho.StartsWith(@"C:\",StringComparison.Ordinal)
           || caminho.Substring(3).Contains(':') || caminho!=Path.GetFullPath(caminho)
           || new DriveInfo(@"C:\").DriveType!=DriveType.Fixed) throw new IOException("Caminho");
        var pastas = new Stack<SafeFileHandle>();
        try {
            string atual=@"C:\";
            foreach(var parte in Path.GetDirectoryName(caminho).Substring(3).Split('\\')) {
                atual=Path.Combine(atual,parte);
                var dir=CreateFileW(atual,0x80,3,IntPtr.Zero,3,0x02200000,IntPtr.Zero);
                pastas.Push(dir);
                if(dir.IsInvalid || !GetFileInformationByHandle(dir,out var d) || (d.attr & 0x410)!=0x10)
                    throw new IOException("Pasta");
            }
            using var h=CreateFileW(caminho,0x80000000,1,IntPtr.Zero,3,0x00200000,IntPtr.Zero);
            if(h.IsInvalid || !GetFileInformationByHandle(h,out var i) || (i.attr & 0x410)!=0 ||
               i.links!=1 || i.high!=0 || i.low==0 || i.low>16*1024*1024) throw new IOException("Arquivo");
            Id=$"{i.volume:X8}{i.idHigh:X8}{i.idLow:X8}";
            Criado=DateTime.FromFileTimeUtc(((long)i.ct2<<32)|i.ct1);
            Gravado=DateTime.FromFileTimeUtc(((long)i.wt2<<32)|i.wt1);
            using var f=new FileStream(h,FileAccess.Read);
            Bytes=new byte[i.low];
            f.ReadExactly(Bytes);
            if(f.ReadByte()!=-1) throw new IOException("Limite");
        } finally { foreach(var d in pastas) d.Dispose(); }
    }

    public bool Mesma(Leitura01 outra) => Id==outra.Id && Criado==outra.Criado &&
        Gravado==outra.Gravado && Bytes.SequenceEqual(outra.Bytes);
}

public static class Esquema01 {
    static XmlReader Leitor(byte[] bytes) {
        if(bytes.Length==0 || bytes.Length>16*1024*1024) throw new InvalidDataException();
        return XmlReader.Create(new MemoryStream(bytes,false),new XmlReaderSettings {
            DtdProcessing=DtdProcessing.Prohibit, XmlResolver=null, MaxCharactersInDocument=16*1024*1024,
            CloseInput=true
        });
    }
    static XmlSchemaSet Carregar() {
        var mapas=new Dictionary<string,XmlSchema>();
        foreach(var par in new Dictionary<string,string> {
            ["DFeTiposBasicos_v1.00.xsd"]="AB07372346A4485FB433DB07EBAACDFC59AE48A0D03A78387B014355372F9F79",
            ["leiauteNFe_v4.00.xsd"]="40263179F83FCBDCBFE03A15E5D4567865268C795809A2C896274D07D0588DCD",
            ["nfe_v4.00.xsd"]="ADCE3646C13CEB54922EC3142FC1DC45BD4FB839AC35AD583E86C733C07D27DF",
            ["procNFe_v4.00.xsd"]="B7AF3072FF7398AA557C42BC6D8198DD3C006B1A6ECAAD66BC839A5C34CBCB84",
            ["tiposBasico_v4.00.xsd"]="62AB340C27C2EDFC2A90B32333A1EE1470BF7E44E88C1E16C64F1679C1F6B00A",
            ["xmldsig-core-schema_v1.01.xsd"]="F56744A5F51C03F027DE13F39F869307091781A9EF1D91B1EBE14719CE28E1AC"
        }) {
            var bytes=new Leitura01(Path.Combine(@"C:\ACBrMonitorPLUS01\Schemas\NFe",par.Key)).Bytes;
            if(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes))!=par.Value)
                throw new InvalidDataException("Rever a versão dos XSD");
            using var r=Leitor(bytes);
            mapas.Add(par.Key,XmlSchema.Read(r,null));
        }
        foreach(var x in mapas.Values)
            foreach(XmlSchemaExternal e in x.Includes) e.Schema=mapas[e.SchemaLocation];
        var set=new XmlSchemaSet{XmlResolver=null};
        set.Add(mapas["nfe_v4.00.xsd"]);
        set.Add(mapas["procNFe_v4.00.xsd"]);
        set.Compile();
        return set;
    }
    static readonly Lazy<XmlSchemaSet> Esquemas=new(Carregar);
    public static XDocument Abrir(byte[] bytes) {
        using var r=Leitor(bytes);
        return XDocument.Load(r,LoadOptions.PreserveWhitespace);
    }
    public static string[] Diagnostico(byte[] bytes) {
        var n= XNamespace.Get("http://www.portalfiscal.inf.br/nfe");
        var nota=Abrir(bytes).Root.Elements(n+"NFe").Single();
        var erros=new List<string>();
        new XDocument(new XElement(nota)).Validate(Esquemas.Value,(obj,e)=>{
            var campo=obj as XElement;
            erros.Add((campo?.Parent?.Name.LocalName??"-")+"/"+(campo?.Name.LocalName??"?"));
        });
        return erros.ToArray();
    }
}
