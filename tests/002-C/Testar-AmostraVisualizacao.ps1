#requires -Version 7.0
# Somente fragmentos artificiais em memória. Não são documentos fiscais válidos.
$ErrorActionPreference = 'Stop'
$ferramenta = Join-Path $PSScriptRoot 'Medir-AmostraVisualizacao.ps1'
function Testar-Condicao([string]$Id, [bool]$Atendida) {
    if (!$Atendida) { throw "$Id REPROVADO" }
    "$Id APROVADO"
}
function Medir-Exemplo([string]$Nome, [string]$Texto) {
    & $ferramenta -Nome $Nome -Amostra ([Text.Encoding]::UTF8.GetBytes($Texto))
}

$xml = '<NFe xmlns="http://www.portalfiscal.inf.br/nfe"><infNFe><ide><mod>55</mod></ide><det><prod><xProd>TESTE LOCAL</xProd></prod></det><total/></infNFe></NFe>'
$n35 = '7' * 35
$n44 = '8' * 44
$a = Medir-Exemplo "$n35.xml" $xml
Testar-Condicao 'V01' ($a.Apenas35 -and $a.ContemGrupo35 -and $a.ExtensaoXml -and $a.EstruturaMinima -and $a.SinalDeProtecao -eq $false)
$b = Medir-Exemplo "prefixo-$n35-teste.XML" $xml
Testar-Condicao 'V02' ($b.ContemGrupo35 -and !$b.Apenas35 -and $b.ExtensaoXml)
$c = Medir-Exemplo "$n44.xml" $xml
Testar-Condicao 'V03' ($c.ContemGrupo44 -and !$c.ContemGrupo35)
$d = Medir-Exemplo "$n35-$n44.xml" $xml
Testar-Condicao 'V04' ($d.ContemGrupo44 -and $d.ContemGrupo35 -and !$d.Apenas35 -and ($d.Comprimentos -join ',') -eq '35,44')
$e = Medir-Exemplo "$n35.xml.tmp" $xml
Testar-Condicao 'V05' (!$e.ExtensaoXml)
$f = Medir-Exemplo "$n35.xml" ($xml.Substring(0, $xml.Length - 1))
Testar-Condicao 'V06' ($f.Leitura -eq 'XML recusado' -and $null -eq $f.SinalDeProtecao)
$g = Medir-Exemplo "$n35.xml" ('<!DOCTYPE NFe [<!ENTITY a "teste">]>' + $xml)
Testar-Condicao 'V07' ($g.Leitura -eq 'XML recusado')
$h = Medir-Exemplo "$n35.xml" ($xml.Replace('</NFe>', '<ds:Signature xmlns:ds="http://www.w3.org/2000/09/xmldsig#"/></NFe>'))
Testar-Condicao 'V08' ($h.SinalDeProtecao -and $h.EstruturaMinima)
$i = Medir-Exemplo "$n35.xml" ("<nfeProc>$xml<protNFe/></nfeProc>")
Testar-Condicao 'V09' ($i.SinalDeProtecao -and !$i.EstruturaMinima)
$j = Medir-Exemplo "$n35.xml" ($xml.Replace('<total/>',''))
Testar-Condicao 'V10' ($j.Leitura -eq 'Fim do XML' -and !$j.EstruturaMinima)
$k = Medir-Exemplo "$n35.xml" ($xml.Replace('55','65'))
Testar-Condicao 'V11' (!$k.EstruturaMinima)
$l = Medir-Exemplo "$n35.xml" ''
Testar-Condicao 'V12' ($l.Leitura -eq 'Inconclusiva' -and $null -eq $l.SinalDeProtecao)
Testar-Condicao 'V13' (($a | ConvertTo-Json -Compress) -notmatch "$n35|TESTE LOCAL|<NFe")
$m = Medir-Exemplo "9$n35.xml" $xml
Testar-Condicao 'V14' (!$m.ContemGrupo35 -and !$m.Apenas35)
$n = Medir-Exemplo "$n35.xml" ($xml + '<extra/>')
Testar-Condicao 'V15' ($n.Leitura -eq 'XML recusado')
$nome = & $ferramenta -Nome "$n44-nfe.xml" -SomenteNome
Testar-Condicao 'V16' ($nome.Formato44NFe -and $nome.ContemGrupo44 -and !$nome.ContemGrupo35 -and ($nome.Comprimentos -join ',') -eq '44')
Testar-Condicao 'V17' ($nome.Leitura -eq 'Não solicitada' -and $null -eq $nome.Bytes -and $null -eq $nome.EstruturaMinima -and $null -eq $nome.SinalDeProtecao)
Testar-Condicao 'V18' (!(($nome | ConvertTo-Json -Compress).Contains($n44)) -and !$c.Formato44NFe)
$outros = @("$n35-nfe.xml", "9$n44-nfe.xml", "x$n44-nfe.xml", "$n44-nfe.xml.tmp", "$n44-nfexxml")
foreach ($outro in $outros) {
    if ((& $ferramenta -Nome $outro -SomenteNome).Formato44NFe) { throw 'V19 REPROVADO' }
}
Testar-Condicao 'V19' ((& $ferramenta -Nome "$n44-NFe.XML" -SomenteNome).Formato44NFe)

# Estrutura artificial de pagamento sem itens. Não copiar conteúdo da estação.
$pagamento = '<nfeProc><NFe><infNFe><ide><mod>55</mod><tpAmb>2</tpAmb></ide><total/><pag><detPag/></pag></infNFe></NFe></nfeProc>'
$p = Medir-Exemplo 'exemplo.xml' $pagamento
Testar-Condicao V20 ($p.EnvoltorioNfeProc -and $p.SinalDeProtecao -and !$p.SinalDeAssinatura -and !$p.SinalDeProtocolo)
Testar-Condicao V21 ($p.AmbienteHmlObservado -and $p.ItensDet -eq 0 -and $p.DescricoesXProd -eq 0 -and !$p.EstruturaMinima)
Testar-Condicao V22 ($h.SinalDeAssinatura -and !$h.SinalDeProtocolo -and $i.SinalDeProtocolo -and !$i.SinalDeAssinatura)
Testar-Condicao V23 ($a.ItensDet -eq 1 -and $a.DescricoesXProd -eq 1 -and $null -eq $a.AmbienteHmlObservado)
Testar-Condicao V24 ($null -eq $nome.ItensDet -and $null -eq $f.DescricoesXProd -and $null -eq $g.SinalDeAssinatura)
$duplicado = Medir-Exemplo 'exemplo.xml' ($pagamento.Replace('</ide>','<tpAmb>2</tpAmb></ide>'))
Testar-Condicao V25 ($null -eq $duplicado.AmbienteHmlObservado)
