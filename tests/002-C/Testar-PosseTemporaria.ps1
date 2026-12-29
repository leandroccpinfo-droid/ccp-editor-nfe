#requires -Version 7.3
# Prova nativa descartável. Não recebe destino, não acessa pastas do emissor.
param([switch]$NomeFicticio)
$ErrorActionPreference = 'Stop'
if (!$IsWindows) { throw 'Requer Windows' }
Add-Type -TypeDefinition @'
using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
public sealed class ControleEnsaio : IDisposable
{
    [StructLayout(LayoutKind.Sequential)]
    struct Info {
        public uint attr, ct1,ct2, at1,at2, wt1,wt2, volume, high,low, links, idHigh,idLow;
    }
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
    static extern SafeFileHandle CreateFileW(string p,uint access,uint share,IntPtr attr,uint mode,uint flags,IntPtr template);
    [DllImport("kernel32.dll", SetLastError=true)]
    static extern bool GetFileInformationByHandle(SafeFileHandle h, out Info i);
    [DllImport("kernel32.dll", SetLastError=true)]
    static extern bool SetFileInformationByHandle(SafeFileHandle h, int klass, ref byte data, uint len);
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
    static extern uint GetFileAttributesW(string p);
    // OPEN_REPARSE_POINT e BACKUP_SEMANTICS para o diretório.
    const uint NoFollow=0x00200000, BackupSemantics=0x02000000;
    readonly string path;
    SafeFileHandle dir,own;
    static Info Check(SafeFileHandle h,bool folder) {
        if(h==null||h.IsInvalid||h.IsClosed||!GetFileInformationByHandle(h,out Info i)||
           (i.attr & 0x410)!=(folder ? 0x10 : 0)||
           (!folder && (i.links!=1||i.high!=0||i.low!=0))) throw new IOException("Objeto não confirmado");
        return i;
    }
    public static readonly string Pasta=Directory.CreateTempSubdirectory("ccp-sessao-").FullName;
    public static string Nome {get; private set;}="DEBUG.txt";
    public static void UsarNomeFicticio(){Nome="posse-sintetica.tmp";}
    public ControleEnsaio() {
        string parent=Pasta;
        path=Path.Combine(parent,Nome);
        try {
            dir=CreateFileW(parent,0x80,3,IntPtr.Zero,3,BackupSemantics|NoFollow,IntPtr.Zero);
            Check(dir,true);
            // DELETE | FILE_READ_ATTRIBUTES, compartilhamento de leitura e CREATE_NEW.
            own=CreateFileW(path,0x10080,1,IntPtr.Zero,1,NoFollow,IntPtr.Zero);
            if(own.IsInvalid)throw new IOException("Criação exclusiva recusada");
        } catch {Dispose();throw;}
    }
    public bool Conferir() {
        Info d=Check(dir,true), i=Check(own,false);
        using var peer=CreateFileW(path,0,7,IntPtr.Zero,3,NoFollow,IntPtr.Zero);
        Info n=Check(peer,false);
        return d.volume==i.volume && i.volume==n.volume && i.idLow==n.idLow && i.idHigh==n.idHigh;
    }
    public bool Retirar() {
        // FileDispositionInfo exige a posse do handle de criação.
        byte retirar=1;
        if(!Conferir()||!SetFileInformationByHandle(own,4,ref retirar,1)) throw new IOException("Retirada não confirmada");
        own.Dispose();
        return GetFileAttributesW(path)==uint.MaxValue && Marshal.GetLastWin32Error()==2;
    }
    public void Dispose(){own?.Dispose();dir?.Dispose();}
}
'@
$t=[ControleEnsaio]::Pasta
if ($NomeFicticio) { [ControleEnsaio]::UsarNomeFicticio() }
$localControle=Join-Path $t ([ControleEnsaio]::Nome)
function Verificar-Resultado([string]$Id, [bool]$Ok) {
    if (!$Ok) { throw "$Id REPROVADO" }
    "$Id APROVADO"
}
$c=$null
$criado=$false
try {
    $c=[ControleEnsaio]::new()
    $criado=$true
    Verificar-Resultado F01 ($c.Conferir())
    $rejeitado=$false
    try {$outro=[ControleEnsaio]::new(); $outro.Dispose()}catch [IO.IOException] { $rejeitado=$true }
    Verificar-Resultado F02 ($rejeitado -and $c.Conferir())
    $rejeitado=$false
    try {$e=[IO.File]::Open($localControle,'Open','Write','ReadWrite,Delete');$e.Dispose()}catch [IO.IOException] { $rejeitado=$true }
    Verificar-Resultado F03 ($rejeitado -and $c.Conferir())
    $rejeitado=$false
    try {[IO.File]::Delete($localControle)}catch [IO.IOException] { $rejeitado=$true }
    Verificar-Resultado F04 ($rejeitado -and $c.Conferir())
    Verificar-Resultado F05 ($c.Retirar())
    $criado=$false
    $c.Dispose()
    $c=[ControleEnsaio]::new()
    $criado=$true
    $c.Dispose()
    Verificar-Resultado F06 ([IO.File]::Exists($localControle))
    $rejeitado=$false
    try {$null=$c.Retirar()}catch [IO.IOException] { $rejeitado=$true }
    Verificar-Resultado F07 ($rejeitado -and [IO.File]::Exists($localControle))

    # Exercitar a separação das fases em TEMP. As confirmações são simuladas.
    [IO.File]::Delete($localControle)
    $criado=$false
    $avaliar=Join-Path $PSScriptRoot 'Avaliar-Sonda.ps1'
    $r=[pscustomobject]@{
        Amostras=3; Filhos=0; EventosCanal=0; Falha=$false; RaizAusente=$false
        TcpObservado=$false; UdpObservado=$false; CriacoesXml=0; AlteracoesXml=0
        ExclusoesXml=0; RenomeacoesXml=0; PrimeiraCriacao=$null
    }
    $estado=@{Resumo=$r}
    Verificar-Resultado F08 ((& $avaliar Inicio $estado) -eq 'Repouso observado')
    $c=[ControleEnsaio]::new()
    $criado=$true
    $r.Filhos=1
    $r.EventosCanal=2
    Verificar-Resultado F09 ((& $avaliar Inicio $estado) -eq 'Suspender')
    $r.CriacoesXml=1
    $r.PrimeiraCriacao=Get-Date
    $r.AlteracoesXml=1
    Verificar-Resultado F10 ((& $avaliar Revisao $estado -PausaConfirmada) -eq 'Conferir canais e processos')
    $argsRec=@{Fase='REC-01'; Estado=$estado; PausaConfirmada=$true; AtividadeConferida=$true}
    Verificar-Resultado F11 ((& $avaliar @argsRec) -eq 'Suspender' -and $c.Conferir())
    $argsRec.OriginalConferido=$true
    Verificar-Resultado F12 ((& $avaliar @argsRec) -eq 'Suspender' -and $c.Conferir())
    $argsRec.RecuperacaoConfirmada=$true
    $r.TcpObservado=$true
    Verificar-Resultado F13 ((& $avaliar @argsRec) -eq 'Suspender' -and $c.Conferir())
    $r.TcpObservado=$false
    $r.CriacoesXml=2
    Verificar-Resultado F14 ((& $avaliar @argsRec) -eq 'Suspender' -and $c.Conferir())
    $r.CriacoesXml=1
    Verificar-Resultado F15 ((& $avaliar @argsRec) -eq 'Conferir posse para REC-01' -and $c.Conferir())
    Verificar-Resultado F16 ($c.Retirar())
    $criado=$false
} finally {
    # Somente a massa criada neste diretório temporário exclusivo.
    if($c){$c.Dispose()}
    if ($criado) { [IO.File]::Delete($localControle) }
    [IO.Directory]::Delete($t,$false)
}
