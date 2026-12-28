#requires -Version 7.3
# Parecer para o condutor do ensaio. Não cria, remove nem libera controles.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidateSet('Inicio','Revisao','REC-01')][string]$Fase,
    [Parameter(Mandatory)][hashtable]$Estado,
    [switch]$PausaConfirmada,
    [switch]$OriginalConferido,
    [switch]$RecuperacaoConfirmada,
    [switch]$AtividadeConferida
)
$r = $Estado.Resumo
if (!$r -or $Estado.Encerrado -or $Estado.Parar) { return 'Suspender' }
foreach ($campo in 'Falha','RaizAusente','TcpObservado','UdpObservado') {
    if ($r.$campo -isnot [bool] -or $r.$campo) { return 'Suspender' }
}
foreach ($campo in 'Amostras','Filhos','EventosCanal','CriacoesXml','AlteracoesXml','ExclusoesXml','RenomeacoesXml') {
    if ($r.$campo -isnot [int] -or $r.$campo -lt 0) { return 'Suspender' }
}
if ($r.Amostras -lt 3 -or $r.ExclusoesXml -or $r.RenomeacoesXml) { return 'Suspender' }
$atividade = $r.Filhos -or $r.EventosCanal
if ($Fase -eq 'Inicio') {
    if ($atividade -or $r.CriacoesXml -or $r.AlteracoesXml) { return 'Suspender' }
    return 'Repouso observado'
}
if (!$PausaConfirmada -or $r.CriacoesXml -ne 1 -or !$r.PrimeiraCriacao) { return 'Suspender' }
if ($atividade -and !$AtividadeConferida) { return 'Conferir canais e processos' }
if ($Fase -eq 'Revisao') { return 'Conferir XML e posse' }
if (!$OriginalConferido -or !$RecuperacaoConfirmada) { return 'Suspender' }
return 'Conferir posse para REC-01'
