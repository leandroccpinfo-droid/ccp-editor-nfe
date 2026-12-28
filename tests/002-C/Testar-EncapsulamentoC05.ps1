#requires -Version 7.3
# DT-C05-01 em análise. Somente fragmentos artificiais em memória.
# Nenhum arquivo da estação, esquema, processo ou canal operacional é consultado.
$ErrorActionPreference = 'Stop'
$medir = Join-Path $PSScriptRoot 'Medir-AmostraVisualizacao.ps1'
$comparar = Join-Path $PSScriptRoot 'Comparar-Mas01.ps1'
$ns = 'http://www.portalfiscal.inf.br/nfe'
$ds = 'http://www.w3.org/2000/09/xmldsig#'
$item = '<det nItem="1"><prod><xProd>PRODUTO 1</xProd><qCom>1</qCom></prod></det>'
$nota = "<NFe xmlns='$ns'><infNFe><ide><mod>55</mod><tpAmb>2</tpAmb></ide>$item<total/></infNFe></NFe>"
$local = "<nfeProc versao='4.00'>$nota</nfeProc>"
$fiscal = "<nfeProc xmlns='$ns' versao='4.00'>$nota</nfeProc>"

function Medir-Fragmento([string]$Texto) {
    & $medir -Nome 'exemplo.xml' -Amostra ([Text.Encoding]::UTF8.GetBytes($Texto)) -Mas01 -Loja 01
}
function Comparar-Fragmento([string]$Texto) {
    $proposta = $Texto.Replace('PRODUTO 1', 'PRODUTO TESTE BETA')
    & $comparar -Loja 01 -Original ([Text.Encoding]::UTF8.GetBytes($Texto)) -Proposta ([Text.Encoding]::UTF8.GetBytes($proposta))
}
function Verificar-Caso([string]$Id, [bool]$Ok) {
    if (!$Ok) { throw "$Id REPROVADO" }
    "$Id APROVADO"
}

# Controle positivo do comparador de bytes. O fragmento não é uma NF-e válida.
$a = Medir-Fragmento $nota
Verificar-Caso E01 ($a.EstruturaMinima -and !$a.SinalDeProtecao -and (Comparar-Fragmento $nota))
$b = Medir-Fragmento $local
Verificar-Caso E02 ($b.Leitura -eq 'Fim do XML' -and $b.ItensDet -eq 1 -and $b.AmbienteHmlObservado -and
    $b.EnvoltorioNfeProc -and !$b.SinalDeProtocolo -and !$b.SinalDeAssinatura -and
    $b.SinalDeProtecao -and !$b.EstruturaMinima -and !(Comparar-Fragmento $local))

# A existência de campos internos não libera o envoltório, seja qual for o namespace.
$casos = [ordered]@{
    E03 = $fiscal
    E04 = "<f:nfeProc xmlns:f='$ns'>$nota</f:nfeProc>"
    E05 = "<nfeProc xmlns='urn:exemplo'>$nota</nfeProc>"
    E06 = $local.Replace($nota, $nota + $nota)
    E07 = "<nfeProc>$local</nfeProc>"
    E08 = $local.Replace($nota, $nota.Replace($ns, 'urn:exemplo'))
    E09 = $local.Replace($item, '<pag><detPag/></pag>')
    E10 = $local.Replace('</NFe>', "<ds:Signature xmlns:ds='$ds'/></NFe>")
    E11 = $local.Replace('</nfeProc>', '<protNFe><infProt><nProt/></infProt></protNFe></nfeProc>')
    E12 = $fiscal.Replace('</nfeProc>', '<protNFe/></nfeProc>')
    E13 = $local.Replace('<tpAmb>2', '<tpAmb>1')
    E14 = $local.Replace('</nfeProc>', '<anexo/></nfeProc>')
    E15 = $nota.Replace('<total/>', '<total/><nfeProc/>')
    E16 = $local.Replace('</nfeProc>', "<outro:SignatureValue xmlns:outro='urn:exemplo'/></nfeProc>")
}
foreach ($caso in $casos.GetEnumerator()) {
    $r = Medir-Fragmento $caso.Value
    $ok = $r.Leitura -eq 'Fim do XML' -and $r.EnvoltorioNfeProc -and $r.SinalDeProtecao -and
        $r.Marcador -eq 'Inconclusivo' -and !(Comparar-Fragmento $caso.Value)
    if ($caso.Key -in 'E10','E16') { $ok = $ok -and $r.SinalDeAssinatura }
    if ($caso.Key -in 'E11','E12') { $ok = $ok -and $r.SinalDeProtocolo }
    Verificar-Caso $caso.Key $ok
}
foreach ($caso in @(
    @('E17', ('<!DOCTYPE nfeProc>' + $local)),
    @('E18', $local.Substring(0, $local.Length - 1)),
    @('E19', ($local + $nota))
)) {
    if ($caso.Count -ne 2) { throw 'Par de teste inválido' }
    $r = Medir-Fragmento $caso[1]
    Verificar-Caso $caso[0] ($r.Leitura -eq 'XML recusado' -and $null -eq $r.SinalDeProtecao -and !(Comparar-Fragmento $caso[1]))
}
# Nome alternativo aceito pelo leitor de referência. Uma raiz diferente de NFe
# permanece fora da estrutura mínima mesmo sem disparar o alerta de nome nfeProc.
$alternativo = "<procNFe>$nota</procNFe>"
$r = Medir-Fragmento $alternativo
Verificar-Caso E20 (!$r.EstruturaMinima -and !(Comparar-Fragmento $alternativo))
