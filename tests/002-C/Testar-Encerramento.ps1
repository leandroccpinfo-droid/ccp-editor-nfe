#requires -Version 7.3
$ErrorActionPreference='Stop'
$avaliar=Join-Path $PSScriptRoot 'Avaliar-Encerramento.ps1'
function Verificar-Caso([int]$Numero,[bool]$Passou) {
    $id='T{0:D2}' -f $Numero
    if(!$Passou){throw "$id REPROVADO"}
    "$id APROVADO"
}
function Confirmar-Termino($r) {
    $t=@{PreviaEncerrada=$true;MesmaOperacao=$true;RespostaFinalConferida=$true
        CanaisEmRepouso=$true;SemFila=$true;FilhosConferidos=$true;SemIndicioDeEnvio=$true
        AmostraAntesDaPrevia=3;AntesEntradas=0;AntesSaidas=0;AntesEventosLog=0}
    foreach($campo in 'Amostras','EventosCanal','Entradas','Saidas','EventosLog','Filhos',
        'CriacoesXml','AlteracoesXml','RenomeacoesXml','ExclusoesXml'){$t[$campo]=$r.$campo}
    return $t
}
$r=@{Falha=$false;RaizAusente=$false;TcpObservado=$false;UdpObservado=$false;Amostras=8
    EventosCanal=3;Entradas=1;Saidas=1;EventosLog=1;Filhos=1;CriacoesXml=1
    AlteracoesXml=2;RenomeacoesXml=0;ExclusoesXml=0}
$e=@{Resumo=$r;AteRespostaFinal=$true}
Verificar-Caso 1 ((& $avaliar $e) -eq 'Manter observação')
$e.Termino=Confirmar-Termino $r
$r.Amostras=10
Verificar-Caso 2 ((& $avaliar $e) -eq 'Manter observação')
$r.Amostras++
Verificar-Caso 3 ((& $avaliar $e) -eq 'Fim acompanhado')
$n=3
foreach($k in 'PreviaEncerrada','MesmaOperacao','RespostaFinalConferida','CanaisEmRepouso',
    'SemFila','FilhosConferidos','SemIndicioDeEnvio'){
    $e.Termino[$k]=$false
    Verificar-Caso (++$n) ((& $avaliar $e) -ne 'Fim acompanhado')
    $e.Termino[$k]=$true
}
foreach($k in 'TcpObservado','UdpObservado','Falha','RaizAusente'){
    $r[$k]=$true
    Verificar-Caso (++$n) ((& $avaliar $e) -eq 'Inconclusivo')
    $r[$k]=$false
}
$r.EventosCanal++
Verificar-Caso 15 ((& $avaliar $e) -eq 'Rever atividade')
$e.Parar=$true
Verificar-Caso 16 ((& $avaliar $e) -eq 'Inconclusivo')
$e.Parar=$false
$r.EventosCanal--
foreach($campo in 'Entradas','Saidas','EventosLog'){
    $e.Termino["Antes$campo"]=$r.$campo
    Verificar-Caso (20+@('Entradas','Saidas','EventosLog').IndexOf($campo)) ((& $avaliar $e) -eq 'Inconclusivo')
    $e.Termino["Antes$campo"]=0
}

# Retorno tardio em canal fictício, sem abrir socket ou executar o emissor.
function Aguardar-Coletas([int]$minimo) {
    $tempo=[Diagnostics.Stopwatch]::StartNew()
    while($estado.Resumo.Amostras -lt $minimo) {
        if($tempo.Elapsed.TotalSeconds -gt 30 -or $estado.Encerrado -or $job.State -eq 'Failed'){
            $estado.Resumo | Format-List
            $job.State
            throw 'Sonda indisponível'
        }
        Start-Sleep -Milliseconds 80
    }
}
$pasta=[IO.Directory]::CreateTempSubdirectory('ccp-c08-').FullName
$estado=[hashtable]::Synchronized(@{AteRespostaFinal=$true;Parar=$false})
$job=$null
$arquivos='simulado.xml','ENT.TMP','LOG.TXT','SAI.TXT'|ForEach-Object {Join-Path $pasta $_}
try {
    $job=Start-ThreadJob -FilePath (Join-Path $PSScriptRoot 'Observar-Visualizacao.ps1') -ArgumentList $pasta,$pasta,$PID,$estado,$PSScriptRoot
    Aguardar-Coletas 3
    foreach($f in $arquivos[0..2]){[IO.File]::WriteAllText($f,'SIMULACAO')}
    Aguardar-Coletas ($estado.Resumo.Amostras+4)
    Verificar-Caso 17 (!$estado.Encerrado -and $estado.Resumo.Entradas -gt 0 -and $estado.Resumo.EventosLog -gt 0)
    [IO.File]::WriteAllText($arquivos[3],'SIMULACAO')
    Aguardar-Coletas ($estado.Resumo.Amostras+3)
    Verificar-Caso 18 (!$estado.Encerrado -and $estado.Resumo.Saidas -gt 0)
    $estado.Termino=Confirmar-Termino $estado.Resumo
    $null=Wait-Job $job -Timeout 15
    if(!$estado.Resumo.FimCoberto) {
        $estado.Resumo | Format-List
        & $avaliar $estado
        $job.State
    }
    Verificar-Caso 19 ($estado.Encerrado -and $estado.Resumo.FimCoberto -and $job.State -eq 'Completed')
}finally{
    $estado.Parar=$true
    if($job){Remove-Job -Job $job -Force}
    foreach($f in $arquivos){[IO.File]::Delete($f)}
    [IO.Directory]::Delete($pasta,$false)
}
