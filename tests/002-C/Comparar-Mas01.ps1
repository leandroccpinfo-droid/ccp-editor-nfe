#requires -Version 7.3
# C06. Compara dois conjuntos de bytes sintéticos já vinculados à sessão.
# Não recebe caminhos nem autoriza gravação ou liberação.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][AllowEmptyCollection()][byte[]]$Original,
    [Parameter(Mandatory)][AllowEmptyCollection()][byte[]]$Proposta
)
$ErrorActionPreference = 'Stop'
if (!$Original.Length -or $Original.Length -gt 16MB -or $Original.Length -ne $Proposta.Length) {
    return $false
}
$medir = Join-Path $PSScriptRoot 'Medir-AmostraVisualizacao.ps1'
$antes = & $medir -Nome 'teste.xml' -Amostra $Original -Mas01
$depois = & $medir -Nome 'teste.xml' -Amostra $Proposta -Mas01
if ($antes.Marcador -ne 'Original' -or $depois.Marcador -ne 'Alterado') { return $false }

# Os dois textos são ASCII e têm o mesmo tamanho. Preservar BOM, quebras,
# atributos, espaços, entidades e todo byte fora da descrição.
$utf8 = [Text.UTF8Encoding]::new($false, $true)
try { $texto = $utf8.GetString($Original) }
catch [Text.DecoderFallbackException] { return $false }
$alfa = 'PRODUTO TESTE ALFA'
$beta = 'PRODUTO TESTE BETA'
$posicao = $texto.IndexOf($alfa, [StringComparison]::Ordinal)
if ($posicao -lt 0 -or $texto.Contains($beta) -or
    $posicao -ne $texto.LastIndexOf($alfa, [StringComparison]::Ordinal)) { return $false }
$esperado = $utf8.GetBytes($texto.Replace($alfa, $beta))
return [Linq.Enumerable]::SequenceEqual[byte]($esperado, $Proposta)
