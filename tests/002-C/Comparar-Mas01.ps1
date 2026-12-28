#requires -Version 7.3
# C06. Compara dois conjuntos de bytes sintéticos já vinculados à sessão.
# Não recebe caminhos nem autoriza gravação ou liberação.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidateSet('01','04')][string]$Loja,
    [Parameter(Mandatory)][AllowEmptyCollection()][byte[]]$Original,
    [Parameter(Mandatory)][AllowEmptyCollection()][byte[]]$Proposta
)
$ErrorActionPreference = 'Stop'
if (!$Original.Length -or $Original.Length -gt 16MB -or !$Proposta.Length -or $Proposta.Length -gt 16MB) {
    return $false
}
$medir = Join-Path $PSScriptRoot 'Medir-AmostraVisualizacao.ps1'
$massa = (Import-PowerShellDataFile (Join-Path $PSScriptRoot 'Massas-Mas01.psd1'))[$Loja]
$antes = & $medir -Nome 'teste.xml' -Amostra $Original -Mas01 -Loja $Loja
$depois = & $medir -Nome 'teste.xml' -Amostra $Proposta -Mas01 -Loja $Loja
if ($antes.Marcador -ne 'Original' -or $depois.Marcador -ne 'Alterado') { return $false }
if ($massa.ExigirHml -and (!$antes.HmlXml -or !$depois.HmlXml -or
    !$antes.AmbienteHmlObservado -or !$depois.AmbienteHmlObservado)) { return $false }

# A extensão pode mudar. Comparar a proposta integral, inclusive BOM e quebras.
$utf8 = [Text.UTF8Encoding]::new($false, $true)
try { $texto = $utf8.GetString($Original) }
catch [Text.DecoderFallbackException] { return $false }
$alfa = $massa.Original
$beta = $massa.Alterada
$posicao = $texto.IndexOf($alfa, [StringComparison]::Ordinal)
if ($posicao -lt 0 -or $texto.Contains($beta) -or
    $posicao -ne $texto.LastIndexOf($alfa, [StringComparison]::Ordinal)) { return $false }
$esperado = $utf8.GetBytes($texto.Replace($alfa, $beta))
return [Linq.Enumerable]::SequenceEqual[byte]($esperado, $Proposta)
