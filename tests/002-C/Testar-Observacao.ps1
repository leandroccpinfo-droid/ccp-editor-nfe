#requires -Version 7.3
# Exercita o observador com arquivos artificiais em pasta exclusiva.
$ErrorActionPreference = 'Stop'
$scriptSonda = Join-Path $PSScriptRoot 'Observar-Visualizacao.ps1'
function Verificar-Resultado([string]$Id, [bool]$Ok) {
    if (!$Ok) { throw "$Id REPROVADO" }
    "$Id APROVADO"
}
function Aguardar-Amostra([int]$Numero) {
    $limite = [Diagnostics.Stopwatch]::StartNew()
    while ($estado.Resumo.Amostras -lt $Numero) {
        if ($estado.Encerrado -or $tarefa.State -in 'Failed','Stopped','Completed' -or
            $limite.Elapsed.TotalSeconds -gt 20) { throw 'Coleta indisponível' }
        Start-Sleep -Milliseconds 50
    }
}
$pasta = [IO.Directory]::CreateTempSubdirectory('ccp-c08-').FullName
$primeiro = Join-Path $pasta 'ficticio.xml'
$segundo = Join-Path $pasta 'renomeado.xml'
$canal = Join-Path $pasta 'ENT.TXT'
$retorno = Join-Path $pasta 'SAI.TXT'
$estado = [hashtable]::Synchronized(@{})
$tarefa = $null
try {
    $tarefa = Start-ThreadJob -FilePath $scriptSonda -ArgumentList $pasta,$pasta,$PID,$estado
    Aguardar-Amostra 1
    $r = $estado.Resumo
    Verificar-Resultado O01 (!$r.Falha -and !$r.RaizAusente -and !$r.CriacoesXml -and !$r.EventosCanal)
    [IO.File]::WriteAllText($primeiro, '<teste/>')
    [IO.File]::AppendAllText($primeiro, ' ')
    [IO.File]::WriteAllText($canal, 'SIMULACAO')
    Aguardar-Amostra ($estado.Resumo.Amostras + 2)
    $r = $estado.Resumo
    Verificar-Resultado O02 ($r.CriacoesXml -eq 1 -and $r.PrimeiraCriacao -and $r.AlteracoesXml -gt 0)
    Verificar-Resultado O03 ($r.EventosCanal -gt 0)
    $avaliar = Join-Path $PSScriptRoot 'Avaliar-Sonda.ps1'
    Verificar-Resultado O12 ((& $avaliar Inicio $estado) -eq 'Suspender')
    [IO.File]::Move($primeiro,$segundo)
    [IO.File]::Delete($segundo)
    [IO.File]::WriteAllText($retorno, 'TESTE')
    Aguardar-Amostra ($r.Amostras + 2)
    $estado.Parar = $true
    $null = Wait-Job -Job $tarefa -Timeout 15
    $fim = $estado.Resumo
    Verificar-Resultado O04 ($estado.Encerrado -and !$fim.Falha -and $fim.RenomeacoesXml -gt 0 -and $fim.ExclusoesXml -gt 0)
    Verificar-Resultado O05 ($fim.EventosCanal -gt $r.EventosCanal)
    Verificar-Resultado O13 ((& $avaliar Revisao $estado -PausaConfirmada) -eq 'Suspender')
    $saida = @(Receive-Job -Job $tarefa)
    Verificar-Resultado O06 (!$saida.Count -and ($fim | ConvertTo-Json) -notmatch 'ficticio|renomeado|SIMULACAO|TESTE|\.txt|\.xml')
    $falha = [hashtable]::Synchronized(@{Parar=$true})
    & $scriptSonda -PastaXml (Join-Path $pasta 'inexistente') -Bases $pasta -Raizes $PID -Estado $falha
    Verificar-Resultado O07 ($falha.Encerrado -and $falha.Resumo.Falha -and !$falha.Resumo.Amostras)

    # Substitutos locais só neste escopo. Nenhum socket criado ou pacote enviado.
    & {
        function Get-CimInstance {
            [pscustomobject]@{ProcessId=700002; ParentProcessId=700001}
            [pscustomobject]@{ProcessId=700001; ParentProcessId=$PID}
            [pscustomobject]@{ProcessId=$PID; ParentProcessId=0}
        }
        function Get-NetTCPConnection { [pscustomobject]@{OwningProcess=700002} }
        function Get-NetUDPEndpoint { [pscustomobject]@{OwningProcess=$PID} }
        function Medir-Exemplo {
            $amostra = [hashtable]::Synchronized(@{Parar=$true})
            & $scriptSonda -PastaXml $pasta -Bases $pasta -Raizes $PID -Estado $amostra
            $amostra.Resumo
        }
        $m = Medir-Exemplo
        Verificar-Resultado O08 (!$m.Falha -and $m.Filhos -eq 2 -and $m.TcpObservado -and $m.UdpObservado)
        function Get-NetTCPConnection { [pscustomobject]@{OwningProcess=700003} }
        function Get-NetUDPEndpoint { [pscustomobject]@{OwningProcess=700003} }
        $m = Medir-Exemplo
        Verificar-Resultado O09 (!$m.Falha -and !$m.TcpObservado -and !$m.UdpObservado)
        function Get-CimInstance { [pscustomobject]@{ProcessId=700003; ParentProcessId=0} }
        $m = Medir-Exemplo
        Verificar-Resultado O10 ($m.RaizAusente)
        function Get-NetTCPConnection { throw 'FALHA ARTIFICIAL' }
        $m = Medir-Exemplo
        Verificar-Resultado O11 ($m.Falha -and !$m.Amostras)
    }
}
finally {
    $estado.Parar = $true
    if ($tarefa) { Remove-Job -Job $tarefa -Force }
    foreach ($arquivo in $primeiro,$segundo,$canal,$retorno) { [IO.File]::Delete($arquivo) }
    [IO.Directory]::Delete($pasta, $false)
}
