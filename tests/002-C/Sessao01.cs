using System;
using System.IO;
using System.Linq;
using System.Threading;

namespace Ensaio002C;

// O condutor mantém o handle de criação e verifica a sonda e o operador.
// Não cria controle, não substitui destino e não confirma janelas.
public sealed class Sessao01 : IDisposable {
    readonly FileSystemWatcher vigia;
    readonly Func<bool> conferirPosse;
    readonly object trava=new();
    string criado;
    bool falha, encerrada, tentativa, troca;
    DateTime inicio;
    Leitura01 original, backup, preparada;
    byte[] proposta;
    string alvo;
    public string Pasta {get;}
    public string Reserva {get;private set;}
    public string Candidato {get;private set;}
    public string[] PendenciasXsd {get;private set;}
    public bool Simulacao {get;}

    static void Exigir(bool ok,[System.Runtime.CompilerServices.CallerLineNumber] int linha=0) {
        if(!ok) throw new InvalidOperationException($"Suspender e preservar a sessão (linha {linha})");
    }
    static string Temporaria() {
        string pasta=Path.GetFullPath(Path.GetTempPath());
        Exigir(pasta.StartsWith(@"C:\",StringComparison.OrdinalIgnoreCase) &&
            !pasta.StartsWith(@"C:\ACBrMonitorPLUS",StringComparison.OrdinalIgnoreCase) &&
            !pasta.StartsWith(@"C:\TEMPOR\",StringComparison.OrdinalIgnoreCase));
        ConferirPastas(pasta);
        return Directory.CreateTempSubdirectory("ccp-002c-").FullName;
    }
    static void ConferirPastas(string caminho) {
        for(var d=new DirectoryInfo(caminho); d!=null; d=d.Parent)
            Exigir(d.Exists && !d.Attributes.HasFlag(FileAttributes.ReparsePoint));
    }
    // Chamar com o controle próprio já verificado, imediatamente antes de Visualizar NF.
    public Sessao01(Func<bool> posse,bool simulacao) {
        Simulacao=simulacao;
        Pasta=simulacao ? Temporaria() : @"C:\ACBrMonitorPLUS01\XML";
        conferirPosse=posse;
        ConferirPastas(Pasta);
        Exigir(posse() && !Directory.EnumerateFileSystemEntries(Pasta).Any());
        vigia=new FileSystemWatcher(Pasta);
        vigia.Created+=(_,e)=>{lock(trava){if(criado!=null || inicio==default) falha=true; criado=e.FullPath;}};
        vigia.Error+=(_,_)=>Falhar();
        vigia.Deleted+=(_,_)=>Falhar();
        vigia.Renamed+=(_,_)=>Falhar();
        try {
            vigia.EnableRaisingEvents=true;
            Exigir(!Directory.EnumerateFileSystemEntries(Pasta).Any());
            lock(trava) inicio=DateTime.UtcNow;
        } catch {vigia.Dispose();throw;}
    }
    void Falhar(){ lock(trava) falha=true; }
    public bool CriacaoObservada {get{lock(trava) return criado!=null;}}
    void Vigente() {
        Exigir(!encerrada && !troca && conferirPosse());
        lock(trava) Exigir(!falha && criado!=null && criado==alvo);
        Exigir(Directory.EnumerateFileSystemEntries(Pasta).Single()==alvo);
    }
    Leitura01 Estavel() {
        Vigente();
        var a=new Leitura01(alvo);
        Exigir(a.Criado>=inicio && a.Gravado>=a.Criado && a.Gravado<=DateTime.UtcNow);
        Thread.Sleep(350);
        Exigir(a.Mesma(new Leitura01(alvo)));
        Vigente();
        return a;
    }
    public void Revisar(string titulo,string mensagem,bool visualizacaoExclusivaHml,
        bool massaEGradeConferidas,bool sondaConferida) {
        Exigir(!tentativa);
        tentativa=true;
        Exigir(titulo=="ATIVO" && mensagem=="RENOMEANDO ARQUIVO" &&
            visualizacaoExclusivaHml && massaEGradeConferidas && sondaConferida);
        lock(trava) alvo=criado;
        Exigir(alvo!=null && System.Text.RegularExpressions.Regex.IsMatch(
            Path.GetFileName(alvo),@"\A[0-9]{44}-nfe\.xml\z"));
        original=Estavel();
        PendenciasXsd=Perfil01.Examinar(original.Bytes,Path.GetFileName(alvo));
        proposta=Perfil01.Preparar(original.Bytes,Path.GetFileName(alvo));
    }
    static Leitura01 SalvarNovo(string caminho,byte[] bytes) {
        using(var f=new FileStream(caminho,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
            f.Write(bytes);
            f.Flush(true);
        }
        var leitura=new Leitura01(caminho);
        Exigir(bytes.SequenceEqual(leitura.Bytes));
        return leitura;
    }
    public void Separar(bool revisaoConfirmada,bool divergenciasXsdConferidas) {
        Exigir(revisaoConfirmada && divergenciasXsdConferidas && proposta!=null && Reserva==null);
        Exigir(original.Mesma(Estavel()));
        var pasta=Temporaria();
        Reserva=Path.Combine(pasta,"original.bak");
        Candidato=Path.Combine(pasta,"proposta.bin");
        backup=SalvarNovo(Reserva,original.Bytes);
        preparada=SalvarNovo(Candidato,proposta);
        Revalidar();
    }
    public void Revalidar() {
        Exigir(preparada!=null && original.Mesma(Estavel()) &&
            backup.Mesma(new Leitura01(Reserva)) && preparada.Mesma(new Leitura01(Candidato)));
        Vigente();
    }
    // Só o vigia local de entrada termina aqui. A sonda independente continua até C08.
    public void AntesDaSubstituicao() {
        Revalidar();
        vigia.EnableRaisingEvents=false;
        lock(trava) Exigir(!falha && criado==alvo);
        Exigir(original.Mesma(new Leitura01(alvo)) && conferirPosse());
        troca=true;
    }
    // Após substituição externa por identidade, verificar o mesmo arquivo preparado.
    // File.Replace pode conservar a data de criação do destino.
    public void ConferirPersistencia() {
        Exigir(!encerrada && troca && preparada!=null && conferirPosse());
        lock(trava) Exigir(!falha && criado==alvo);
        ConferirResultado();
    }
    void ConferirResultado() {
        Exigir(Directory.EnumerateFileSystemEntries(Pasta).Single()==alvo &&
            backup.Mesma(new Leitura01(Reserva)));
        var a=new Leitura01(alvo);
        Exigir(a.Id==preparada.Id && a.Bytes.SequenceEqual(proposta));
        Thread.Sleep(350);
        Exigir(a.Mesma(new Leitura01(alvo)) && conferirPosse());
    }
    public void Dispose(){ encerrada=true;vigia.Dispose(); }
}
