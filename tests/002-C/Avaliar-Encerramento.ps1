#requires -Version 7.3
# Confirmações humanas e inspeção do trecho novo do log são entradas do condutor.
# Sem extração de valores ou decisão sobre validade fiscal. Não libera controle.
param([Parameter(Mandatory)][hashtable]$Estado)
$r=$Estado.Resumo
$t=$Estado.Termino
if(!$r -or $Estado.Parar -or $Estado.Encerrado -or $Estado.AteRespostaFinal -isnot [bool] -or
    !$Estado.AteRespostaFinal){return 'Inconclusivo'}
foreach($campo in 'Falha','RaizAusente','TcpObservado','UdpObservado'){
    if($r.$campo -isnot [bool] -or $r.$campo){return 'Inconclusivo'}
}
if(!$t){return 'Manter observação'}
foreach($campo in 'PreviaEncerrada','MesmaOperacao','RespostaFinalConferida','CanaisEmRepouso',
    'SemFila','FilhosConferidos','SemIndicioDeEnvio'){
    if($t.$campo -isnot [bool] -or !$t.$campo){return 'Manter observação'}
}
foreach($campo in 'EventosCanal','Entradas','Saidas','EventosLog','Filhos','CriacoesXml',
    'AlteracoesXml','RenomeacoesXml','ExclusoesXml'){
    if($r.$campo -isnot [int] -or $r.$campo -lt 0 -or $t.$campo -isnot [int] -or
        $r.$campo -ne $t.$campo){return 'Rever atividade'}
}
if(!$t.Entradas -or !$t.Saidas -or !$t.EventosLog -or !$t.CriacoesXml -or
    $t.Amostras -isnot [int] -or $t.Amostras -lt 3 -or $r.Amostras -isnot [int] -or
    $t.AmostraAntesDaPrevia -isnot [int] -or $t.AmostraAntesDaPrevia -lt 3 -or
    $t.Amostras -le $t.AmostraAntesDaPrevia){return 'Inconclusivo'}
foreach($campo in 'Entradas','Saidas','EventosLog'){
    $antes=$t["Antes$campo"]
    if($antes -isnot [int] -or $antes -lt 0 -or $t.$campo -le $antes){return 'Inconclusivo'}
}
if($r.Amostras -lt ($t.Amostras+3)){return 'Manter observação'}
'Fim acompanhado'
