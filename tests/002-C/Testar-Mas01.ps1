#requires -Version 7.3
# Apenas massa artificial e um diretório temporário exclusivo. Sem controle ou emissor.
$ErrorActionPreference = 'Stop'
$comparar = Join-Path $PSScriptRoot 'Comparar-Mas01.ps1'
function Verificar-Resultado([string]$Id, [bool]$Ok) {
    if (!$Ok) { throw "$Id REPROVADO" }
    "$Id APROVADO"
}
function Comparar-Exemplo([string]$A, [string]$B) {
    & $comparar -Original ([Text.Encoding]::UTF8.GetBytes($A)) -Proposta ([Text.Encoding]::UTF8.GetBytes($B))
}
$alfa = 'PRODUTO TESTE ALFA'
$beta = 'PRODUTO TESTE BETA'
$item = "<det nItem='1'><prod><xProd>$alfa</xProd></prod></det>"
$exemplo = "<NFe xmlns='http://www.portalfiscal.inf.br/nfe'><infNFe><ide><mod>55</mod></ide>$item<total/></infNFe></NFe>"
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
    @('M11', '<!DOCTYPE NFe>' + $exemplo),
    @('M12', $a.Replace($alfa, " $alfa")),
    @('M13', $a.Replace('Ação', $alfa)),
    @('M14', $a.Replace('<total/>', '<total>PRODUTO TESTE BET&#65;</total>')),
    @('M18', $a.Replace('</prod>', '<xProd>OUTRO</xProd></prod>'))
)) {
    $id, $entrada = $caso
    Verificar-Resultado $id (!(Comparar-Exemplo $entrada $entrada.Replace($alfa, $beta)))
}

$varios = $a.Replace($item, $item + $item.Replace("'1'", "'2'").Replace($alfa, 'OUTRO'))
Verificar-Resultado M19 (Comparar-Exemplo $varios $varios.Replace($alfa, $beta))
Verificar-Resultado M20 (!(Comparar-Exemplo $varios $varios.Replace($alfa, $beta).Replace('OUTRO', 'OUTRA')))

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
    $ok = & $comparar -Original ([IO.File]::ReadAllBytes($backup)) -Proposta ([IO.File]::ReadAllBytes($destino))
    Verificar-Resultado M17 ($ok -and $hash -eq (Get-FileHash -LiteralPath $backup).Hash)
}
finally {
    foreach ($arquivo in $destino,$backup,$preparado) { [IO.File]::Delete($arquivo) }
    [IO.Directory]::Delete($pasta, $false)
}
