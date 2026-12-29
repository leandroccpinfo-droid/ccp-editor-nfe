#requires -Version 7.3
# Prova dirigida da lacuna entre a última leitura e a troca. Sem caminho de entrada.
# Somente objetos novos em TEMP local. Não integrar TxF ao aplicativo.
$ErrorActionPreference='Stop'
if (!$IsWindows) { throw 'Requer Windows' }
Add-Type -TypeDefinition @'
using System;
using System.Linq;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

public static class ProvaConcorrencia01 {
    [DllImport("KtmW32.dll",SetLastError=true)]
    static extern SafeFileHandle CreateTransaction(IntPtr sa,IntPtr id,uint options,uint il,uint flags,uint timeout,IntPtr desc);
    [DllImport("KtmW32.dll",SetLastError=true)]
    static extern bool CommitTransaction(SafeFileHandle tx);
    [DllImport("KtmW32.dll",SetLastError=true)]
    static extern bool RollbackTransaction(SafeFileHandle tx);
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
    static extern SafeFileHandle CreateFileTransactedW(string path,uint access,uint share,IntPtr sec,uint disposition,uint flags,IntPtr template,SafeFileHandle tx,IntPtr mini,IntPtr extra);
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
    static extern bool MoveFileTransactedW(string source,string target,IntPtr cb,IntPtr data,uint flags,SafeFileHandle tx);
    [StructLayout(LayoutKind.Sequential)]
    struct Info {
        public uint attr,ct1,ct2,at1,at2,wt1,wt2,volume,high,low,links,idHigh,idLow;
    }
    [DllImport("kernel32.dll",SetLastError=true)]
    static extern bool GetFileInformationByHandle(SafeFileHandle h,out Info info);
    static void Verificar(bool ok,string etapa){
        if(!ok) throw new IOException(etapa);
    }
    static string Identidade(SafeFileHandle h){
        Verificar(GetFileInformationByHandle(h,out var i) && (i.attr & 0x410)==0 && i.links==1,"Arquivo");
        return $"{i.volume:X8}{i.idHigh:X8}{i.idLow:X8}";
    }
    static string Identidade(string path){
        using var f=File.OpenRead(path);
        return Identidade(f.SafeFileHandle);
    }
    static bool Conferir(string path,SafeFileHandle tx,string id,byte[] esperado){
        using var h=CreateFileTransactedW(path,0xC0010000,1,IntPtr.Zero,3,0x00200000,IntPtr.Zero,tx,IntPtr.Zero,IntPtr.Zero);
        Verificar(!h.IsInvalid,"Abertura transacional");
        if(Identidade(h)!=id) return false;
        using var f=new FileStream(h,FileAccess.Read);
        if(f.Length!=esperado.Length) return false;
        var bytes=new byte[esperado.Length];
        f.ReadExactly(bytes);
        return bytes.SequenceEqual(esperado);
    }
    static void Recusar(Action tentativa){
        try { tentativa(); }
        catch(IOException e) when((e.HResult & 65535)==6800 || (e.HResult & 65535)==32) {return;}
        throw new IOException("Concorrência não recusada");
    }
    static void Concorrer(string path){
        Recusar(()=>{using var f=File.Open(path,FileMode.Open,FileAccess.Write,FileShare.ReadWrite|FileShare.Delete);});
        Recusar(()=>File.Move(path,path+".outro"));
        Recusar(()=>File.Delete(path));
    }
    public static void Testar(int caso){
        var temp=Path.GetTempPath();
        var disco=new DriveInfo(Path.GetPathRoot(temp));
        Verificar(disco.DriveType==DriveType.Fixed && disco.Name==@"C:\" && disco.DriveFormat=="NTFS","Volume");
        for(var d=new DirectoryInfo(temp);d!=null;d=d.Parent)
            Verificar(d.Exists && !d.Attributes.HasFlag(FileAttributes.ReparsePoint),"Diretório");
        var pasta=Directory.CreateTempSubdirectory("ccp-prova-c06-").FullName;
        var sub=Directory.CreateDirectory(Path.Combine(pasta,"alvo")).FullName;
        string destino=Path.Combine(sub,"amostra.bin"), proposta=Path.Combine(pasta,"proposta.bin");
        string copia=Path.Combine(pasta,"copia.bak"), primeiro=Path.Combine(pasta,"anterior.bin");
        var antes=System.Text.Encoding.UTF8.GetBytes("Ação\r\n<xProd>PRODUTO 1</xProd>\r\n");
        var depois=System.Text.Encoding.UTF8.GetBytes("Ação\r\n<xProd>PRODUTO TESTE BETA</xProd>\r\n");
        try {
            File.WriteAllBytes(destino,antes);
            File.WriteAllBytes(proposta,depois);
            File.Copy(destino,copia,false);
            string original=Identidade(destino), novo=Identidade(proposta);
            Verificar(File.ReadAllBytes(copia).SequenceEqual(antes),"Cópia");
            if(caso==3){File.Move(destino,primeiro);File.WriteAllBytes(destino,antes);}
            if(caso==4){File.AppendAllText(destino," ");}
            if(caso==5){File.AppendAllText(proposta," ");}
            var salvo=File.ReadAllBytes(destino);
            var visto=Identidade(destino);
            using(var tx=CreateTransaction(IntPtr.Zero,IntPtr.Zero,0,0,0,5000,IntPtr.Zero)){
                Verificar(!tx.IsInvalid,"Início");
                bool entrada=Conferir(destino,tx,original,antes);
                bool saida=Conferir(proposta,tx,novo,depois);
                Verificar(entrada==(caso!=3 && caso!=4) && saida==(caso!=5),"Revalidação");
                if(entrada && saida){
                    Concorrer(destino);
                    Concorrer(proposta);
                    Verificar(MoveFileTransactedW(proposta,destino,IntPtr.Zero,IntPtr.Zero,1,tx),"Troca");
                    Concorrer(destino);
                    Verificar(Conferir(destino,tx,novo,depois),"Pós-troca");
                    using var observador=File.Open(destino,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);
                    var visivel=new byte[antes.Length];
                    observador.ReadExactly(visivel);
                    Verificar(observador.ReadByte()==-1 && visivel.SequenceEqual(antes),"Visibilidade externa");
                }
                if(caso==2) Verificar(CommitTransaction(tx),"Confirmação");
                else Verificar(RollbackTransaction(tx),"Descarte");
            }
            Verificar(Identidade(destino)==(caso==2?novo:visto) &&
                File.ReadAllBytes(destino).SequenceEqual(caso==2?depois:salvo) &&
                File.Exists(proposta)!=(caso==2) && File.ReadAllBytes(copia).SequenceEqual(antes),"Fim");
        } finally {
            foreach(var f in new[]{destino,proposta,copia,primeiro,destino+".outro",proposta+".outro"})
                File.Delete(f);
            Directory.Delete(sub,false);
            Directory.Delete(pasta,false);
        }
    }
}
'@
foreach ($caso in 1..5) {
    [ProvaConcorrencia01]::Testar($caso)
    "CC0$caso APROVADO"
}
