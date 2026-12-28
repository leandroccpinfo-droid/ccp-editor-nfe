#requires -Version 7.0
# C05. Para metadados use -SomenteNome. Reserve -Amostra para bytes sintéticos autorizados.
# Não abre arquivos nem determina se o documento pode ser editado.
[CmdletBinding(DefaultParameterSetName = 'Conteudo')]
param(
    [Parameter(Mandatory)][ValidateNotNullOrEmpty()][string]$Nome,
    [Parameter(Mandatory, ParameterSetName = 'Conteudo')][AllowEmptyCollection()][byte[]]$Amostra,
    [Parameter(ParameterSetName = 'Conteudo')][switch]$Mas01,
    [Parameter(Mandatory, ParameterSetName = 'Nome')][switch]$SomenteNome
)

$ErrorActionPreference = 'Stop'
if ($Nome -match '[\\/:]') { throw 'Informe só o nome, sem caminho.' }

$base = [IO.Path]::GetFileNameWithoutExtension($Nome)
$grupos = @([regex]::Matches($base, '[0-9]+') | ForEach-Object { $_.Length })
$resultado = [ordered]@{
    ExtensaoXml = [IO.Path]::GetExtension($Nome) -ieq '.xml'
    Comprimentos = $grupos
    ContemGrupo35 = $grupos -contains 35
    Apenas35 = $base -cmatch '\A[0-9]{35}\z'
    ContemGrupo44 = $grupos -contains 44
    Formato44NFe = $Nome -imatch '\A[0-9]{44}-nfe\.xml\z'
    Bytes = $null
    Leitura = 'Inconclusiva'
    EstruturaMinima = $null
    SinalDeProtecao = $null
}

if ($PSCmdlet.ParameterSetName -eq 'Nome') {
    $resultado.Leitura = 'Não solicitada'
    return [pscustomobject]$resultado
}
$resultado.Bytes = $Amostra.Length
if ($Mas01) { $resultado.Marcador = 'Inconclusivo' }

# Limite da análise local, sem alterar os requisitos de produto.
if ($Amostra.Length -eq 0 -or $Amostra.Length -gt 16MB) {
    return [pscustomobject]$resultado
}

$config = [Xml.XmlReaderSettings]::new()
$config.DtdProcessing = [Xml.DtdProcessing]::Prohibit
$config.XmlResolver = $null
$config.MaxCharactersInDocument = 16MB
$entrada = [IO.MemoryStream]::new($Amostra, $false)
$leitor = $null
try {
    $leitor = [Xml.XmlReader]::Create($entrada, $config)
    $doc = [Xml.XmlDocument]::new()
    $doc.XmlResolver = $null
    $doc.Load($leitor)
    $ns = [Xml.XmlNamespaceManager]::new($doc.NameTable)
    $ns.AddNamespace('n', 'http://www.portalfiscal.inf.br/nfe')
    $protecao = $doc.SelectSingleNode("//*[local-name()='Signature' or local-name()='SignatureValue' or local-name()='protNFe' or local-name()='nfeProc' or local-name()='infProt' or local-name()='nProt' or namespace-uri()='http://www.w3.org/2000/09/xmldsig#']")
    $minimo = $doc.SelectSingleNode("/n:NFe[count(n:infNFe)=1]/n:infNFe[count(n:ide/n:mod)=1 and n:ide/n:mod='55' and n:det/n:prod/n:xProd and n:total]", $ns)
    $resultado.SinalDeProtecao = $null -ne $protecao
    $resultado.EstruturaMinima = $null -ne $minimo
    $resultado.Leitura = 'Fim do XML'
    if ($Mas01 -and $minimo -and !$protecao) {
        $itens = $minimo.SelectNodes('n:det[count(n:prod)=1]/n:prod[count(n:xProd)=1]/n:xProd', $ns)
        $alfa = 'PRODUTO TESTE ALFA'
        $beta = 'PRODUTO TESTE BETA'
        # Correlacionar o texto literal com um único campo simples, sem reserializar.
        $texto = $doc.DocumentElement.InnerText
        foreach ($par in @(@($alfa, $beta, 'Original'), @($beta, $alfa, 'Alterado'))) {
            $valor, $outro, $estado = $par
            $alvos = @($itens | Where-Object {
                $_.ChildNodes.Count -eq 1 -and $_.FirstChild.NodeType -eq 'Text' -and
                $_.InnerText.Equals($valor, [StringComparison]::Ordinal)
            })
            if ($alvos.Count -eq 1 -and !$texto.Contains($outro) -and
                $texto.IndexOf($valor, [StringComparison]::Ordinal) -eq
                $texto.LastIndexOf($valor, [StringComparison]::Ordinal)) {
                $resultado.Marcador = $estado
            }
        }
    }
}
catch [Xml.XmlException] {
    # Mensagens do parser podem conter dados da amostra.
    $resultado.Leitura = 'XML recusado'
}
finally {
    if ($null -ne $leitor) { $leitor.Dispose() }
    $entrada.Dispose()
}
[pscustomobject]$resultado
