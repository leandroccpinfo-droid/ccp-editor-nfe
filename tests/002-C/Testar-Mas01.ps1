#requires -Version 7.3
# Apenas massa artificial e um diretório temporário exclusivo. Sem controle ou emissor.
param([ValidateSet('01','04')][string]$Loja = '01')
$ErrorActionPreference = 'Stop'
$comparar = Join-Path $PSScriptRoot 'Comparar-Mas01.ps1'
function Verificar-Resultado([string]$Id, [bool]$Ok) {
    if (!$Ok) { throw "$Id REPROVADO" }
    "$Id APROVADO"
}
function Comparar-Exemplo([string]$A, [string]$B) {
    & $comparar -Loja $Loja -Original ([Text.Encoding]::UTF8.GetBytes($A)) -Proposta ([Text.Encoding]::UTF8.GetBytes($B))
}
$alfa = if ($Loja -eq '01') { 'PRODUTO 1' } else { 'PRODUTO TESTE ALFA' }
$beta = 'PRODUTO TESTE BETA'
$item = "<det nItem='1'><prod><xProd>$alfa</xProd></prod></det>"
$exemplo = "<NFe xmlns='http://www.portalfiscal.inf.br/nfe'><infNFe><ide><mod>55</mod></ide>$item<total/></infNFe></NFe>"
if ($Loja -eq '01') { $exemplo = $exemplo.Replace('</ide>', '<tpAmb>2</tpAmb></ide>') }
$a = [char]0xfeff + "<!-- Ação -->`r`n" + $exemplo
$b = $a.Replace($alfa, $beta)
Verificar-Resultado M01 (Comparar-Exemplo $a $b)
Verificar-Resultado M02 (!(Comparar-Exemplo $a $a))
Verificar-Resultado M03 (!(Comparar-Exemplo $a $b.Replace("nItem='1'", "nItem='2'")))
Verificar-Resultado M04 (!(Comparar-Exemplo $a $b.Replace('Ação','AÇÃO')))
foreach ($caso in @(
    @('M05', $a.Replace($item, $item + $item)),
    @('M06', $a.Replace('<total/>', "<total>$beta</total>")),
    @('M07', $a.Replace('xProd', 'outro')),
    @('M08', $a.Replace('<total/>', '<total/><Signature/>')),
    @('M09', $a.Replace('<total/>', '<total/><protNFe/>')),
    @('M10', $a.Replace('</NFe>', '')),
    @('M11', ('<!DOCTYPE NFe>' + $exemplo)),
    @('M12', $a.Replace($alfa, " $alfa")),
    @('M13', $a.Replace('Ação', $alfa)),
    @('M14', $a.Replace('<total/>', '<total>PRODUTO TESTE BET&#65;</total>')),
    @('M18', $a.Replace('</prod>', '<xProd>OUTRO</xProd></prod>'))
)) {
    if ($caso.Count -ne 2) { throw 'Par de teste inválido' }
    $id, $entrada = $caso
    Verificar-Resultado $id (!(Comparar-Exemplo $entrada $entrada.Replace($alfa, $beta)))
}

$varios = $a.Replace($item, $item + $item.Replace("'1'", "'2'").Replace($alfa, 'OUTRO'))
Verificar-Resultado M19 (Comparar-Exemplo $varios $varios.Replace($alfa, $beta))
Verificar-Resultado M20 (!(Comparar-Exemplo $varios $varios.Replace($alfa, $beta).Replace('OUTRO', 'OUTRA')))

if ($Loja -eq '01') {
    $hml = '<tpAmb>2</tpAmb>'
    Verificar-Resultado M21 ($b.Length -eq $a.Length + 9 -and (Comparar-Exemplo $a $b))
    Verificar-Resultado M22 (!(Comparar-Exemplo $a.Replace($hml,'') $b.Replace($hml,'')))
    Verificar-Resultado M23 (!(Comparar-Exemplo $a.Replace($hml,'<tpAmb>1</tpAmb>') $b.Replace($hml,'<tpAmb>1</tpAmb>')))
    Verificar-Resultado M24 (!(Comparar-Exemplo $a.Replace($hml,$hml+$hml) $b.Replace($hml,$hml+$hml)))
    Verificar-Resultado M25 (!(Comparar-Exemplo $a.Replace($alfa,'PRODUTO 10') $b.Replace($beta,$beta+'0')))
    Verificar-Resultado M26 (!(Comparar-Exemplo $a.Replace($alfa,'PRODUTO TESTE ALFA') $b))
    Verificar-Resultado M27 (!(Comparar-Exemplo $a ($b + ' ')))
    Verificar-Resultado M28 (!(Comparar-Exemplo "<nfeProc>$exemplo</nfeProc>" "<nfeProc>$($exemplo.Replace($alfa,$beta))</nfeProc>"))
    Verificar-Resultado M29 (!(Comparar-Exemplo $a.Replace('<total/>','<total/><SignedInfo/>') $b.Replace('<total/>','<total/><SignedInfo/>')))
    $conflito = '<tpAmb>2</tpAmb><tpAmb xmlns="">1</tpAmb>'
    Verificar-Resultado M30 (!(Comparar-Exemplo $a.Replace($hml,$conflito) $b.Replace($hml,$conflito)))

    function Medir-Quantidade([string]$Texto) {
        & (Join-Path $PSScriptRoot 'Medir-AmostraVisualizacao.ps1') -Nome 'amostra.xml' -Mas01 -Loja 01 -Amostra ([Text.Encoding]::UTF8.GetBytes($Texto))
    }
    $comQuantidade = $exemplo.Replace('</prod>', '<qCom>1.2500</qCom></prod>')
    Verificar-Resultado M31 ((Medir-Quantidade $comQuantidade).QuantidadeComercialOriginal -eq 'Positiva')
    Verificar-Resultado M32 ((Medir-Quantidade $exemplo).QuantidadeComercialOriginal -eq 'Ausente')
    Verificar-Resultado M33 ((Medir-Quantidade $comQuantidade.Replace('1.2500','0.0000')).QuantidadeComercialOriginal -eq 'Zero')
    Verificar-Resultado M34 ((Medir-Quantidade $comQuantidade.Replace('1.2500','1,25')).QuantidadeComercialOriginal -eq 'Inconclusiva')
    Verificar-Resultado M35 ((Medir-Quantidade $comQuantidade.Replace('</prod>','<qCom>2</qCom></prod>')).QuantidadeComercialOriginal -eq 'Inconclusiva')
    Verificar-Resultado M36 ((Medir-Quantidade $comQuantidade.Replace($alfa,'OUTRO')).QuantidadeComercialOriginal -eq 'Produto ausente')
    $outro = $varios.Replace('OUTRO</xProd>', 'OUTRO</xProd><qCom>1</qCom>')
    Verificar-Resultado M37 ((Medir-Quantidade $outro).QuantidadeComercialOriginal -eq 'Ausente')
    Verificar-Resultado M38 ((Medir-Quantidade $outro.Replace('OUTRO',$alfa)).QuantidadeComercialOriginal -eq 'Inconclusiva')
    $protegido = Medir-Quantidade "<nfeProc>$comQuantidade</nfeProc>"
    Verificar-Resultado M39 ($protegido.QuantidadeComercialOriginal -eq 'Positiva' -and $protegido.SinalDeProtecao -and $protegido.Marcador -eq 'Inconclusivo')
    Verificar-Resultado M40 (($protegido | ConvertTo-Json) -notmatch '1\.2500|PRODUTO 1')
    $dois = $exemplo.Replace($item, $item + $item.Replace("'1'", "'2'").Replace($alfa, 'OUTRO')).Replace('</prod>', '<qCom>2</qCom></prod>')
    $envolvido = "<nfeProc>$dois</nfeProc>"
    $medida = Medir-Quantidade $envolvido
    Verificar-Resultado M41 ($medida.ItensDet -eq 2 -and $medida.DescricoesXProd -eq 2 -and $medida.QuantidadeComercialOriginal -eq 'Positiva' -and $medida.EnvoltorioNfeProc -and !$medida.SinalDeProtocolo -and !$medida.SinalDeAssinatura)
    Verificar-Resultado M42 (!(Comparar-Exemplo $envolvido $envolvido.Replace($alfa,$beta)))
    Verificar-Resultado M43 ((Medir-Quantidade $comQuantidade.Replace('<qCom>','<qCom xmlns="">')).QuantidadeComercialOriginal -eq 'Inconclusiva')
    Verificar-Resultado M44 ((Medir-Quantidade $comQuantidade.Replace($alfa,"<texto>$alfa</texto>")).QuantidadeComercialOriginal -eq 'Inconclusiva')
    Verificar-Resultado M45 (!(Comparar-Exemplo $dois $dois.Replace($alfa,$beta).Replace('<qCom>2</qCom>','<qCom>3</qCom>')))
}

# Exercício local da substituição, inclusive uma falha por compartilhamento.
# Nunca mexer no XML monitorado para induzir erro ou testar restauração.
$pasta = [IO.Directory]::CreateTempSubdirectory('ccp-mas01-').FullName
$destino = Join-Path $pasta 'exemplo.xml'
$backup = Join-Path $pasta 'original.bak'
$preparado = Join-Path $pasta 'proposta.tmp'
try {
    [IO.File]::WriteAllBytes($destino, [Text.Encoding]::UTF8.GetBytes($a))
    [IO.File]::Copy($destino, $backup, $false)
    $hash = (Get-FileHash -LiteralPath $destino).Hash
    Verificar-Resultado M15 ($hash -eq (Get-FileHash -LiteralPath $backup).Hash)
    [IO.File]::WriteAllBytes($preparado, [Text.Encoding]::UTF8.GetBytes($b))
    $recusado = $false
    $leitura = [IO.File]::OpenRead($destino)
    # NullString evita a conversão de $null em caminho vazio pelo PowerShell.
    try { [IO.File]::Replace($preparado, $destino, [NullString]::Value) }
    catch [IO.IOException] { $recusado = ($_.Exception.HResult -band 0xffff) -eq 32 }
    finally { $leitura.Dispose() }
    Verificar-Resultado M16 ($recusado -and $hash -eq (Get-FileHash -LiteralPath $destino).Hash)
    [IO.File]::Replace($preparado, $destino, [NullString]::Value)
    $ok = & $comparar -Loja $Loja -Original ([IO.File]::ReadAllBytes($backup)) -Proposta ([IO.File]::ReadAllBytes($destino))
    Verificar-Resultado M17 ($ok -and $hash -eq (Get-FileHash -LiteralPath $backup).Hash)
}
finally {
    foreach ($arquivo in $destino,$backup,$preparado) { [IO.File]::Delete($arquivo) }
    [IO.Directory]::Delete($pasta, $false)
}
