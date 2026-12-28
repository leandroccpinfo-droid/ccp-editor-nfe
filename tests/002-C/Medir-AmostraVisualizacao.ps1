#requires -Version 7.0
# C05. Para metadados use -SomenteNome. Reserve -Amostra para bytes sintéticos autorizados.
# Não abre arquivos nem determina se o documento pode ser editado.
[CmdletBinding(DefaultParameterSetName = 'Conteudo')]
param(
    [Parameter(Mandatory)][ValidateNotNullOrEmpty()][string]$Nome,
    [Parameter(Mandatory, ParameterSetName = 'Conteudo')][AllowEmptyCollection()][byte[]]$Amostra,
    [Parameter(ParameterSetName = 'Conteudo')][switch]$Mas01,
    [Parameter(ParameterSetName = 'Conteudo')][ValidateSet('01','04')][string]$Loja,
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
    EnvoltorioNfeProc = $null
    SinalDeAssinatura = $null
    SinalDeProtocolo = $null
    ItensDet = $null
    DescricoesXProd = $null
    AmbienteHmlObservado = $null
}

if ($PSCmdlet.ParameterSetName -eq 'Nome') {
    $resultado.Leitura = 'Não solicitada'
    return [pscustomobject]$resultado
}
$resultado.Bytes = $Amostra.Length
if ($Mas01) {
    if (!$Loja) { throw 'Identifique a loja da amostra MAS-01.' }
    $massa = (Import-PowerShellDataFile (Join-Path $PSScriptRoot 'Massas-Mas01.psd1'))[$Loja]
    $resultado.Marcador = 'Inconclusivo'
    $resultado.HmlXml = $null
    $resultado.QuantidadeComercialOriginal = 'Inconclusiva'
}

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
    # Diagnóstico mesmo fora do leiaute previsto. Nunca autorizar uma edição por nome local.
    $resultado.EnvoltorioNfeProc = $null -ne $doc.SelectSingleNode("//*[local-name()='nfeProc']")
    $resultado.SinalDeAssinatura = $null -ne $doc.SelectSingleNode("//*[local-name()='Signature' or local-name()='SignatureValue' or local-name()='SignedInfo' or namespace-uri()='http://www.w3.org/2000/09/xmldsig#']")
    $resultado.SinalDeProtocolo = $null -ne $doc.SelectSingleNode("//*[local-name()='protNFe' or local-name()='infProt' or local-name()='nProt']")
    $resultado.ItensDet = $doc.SelectNodes("//*[local-name()='infNFe']/*[local-name()='det']").Count
    $resultado.DescricoesXProd = $doc.SelectNodes("//*[local-name()='infNFe']/*[local-name()='det']/*[local-name()='prod']/*[local-name()='xProd']").Count
    $ambientes = $doc.SelectNodes("//*[local-name()='infNFe']/*[local-name()='ide']/*[local-name()='tpAmb']")
    if ($ambientes.Count -eq 1 -and $ambientes[0].ChildNodes.Count -eq 1 -and
        $ambientes[0].FirstChild.NodeType -eq 'Text' -and $ambientes[0].InnerText -cin '1','2') {
        $resultado.AmbienteHmlObservado = $ambientes[0].InnerText -ceq '2'
    }
    $minimo = $doc.SelectSingleNode("/n:NFe[count(n:infNFe)=1]/n:infNFe[count(n:ide/n:mod)=1 and n:ide/n:mod='55' and n:det/n:prod/n:xProd and n:total]", $ns)
    $resultado.SinalDeProtecao = $resultado.EnvoltorioNfeProc -or $resultado.SinalDeAssinatura -or $resultado.SinalDeProtocolo
    $resultado.EstruturaMinima = $null -ne $minimo
    $resultado.Leitura = 'Fim do XML'
    if ($Mas01) {
        # Evidência da massa, inclusive em documentos recusados. Nunca expor o valor.
        $descricoes = $doc.SelectNodes("//*[local-name()='infNFe']/*[local-name()='det']/*[local-name()='prod']/*[local-name()='xProd']")
        $originais = @($descricoes | Where-Object { $_.InnerText.Equals($massa.Original, [StringComparison]::Ordinal) })
        if ($originais.Count -eq 0) {
            $resultado.QuantidadeComercialOriginal = 'Produto ausente'
        } elseif ($originais.Count -eq 1) {
            $produto = $originais[0].ParentNode
            $quantidades = $produto.SelectNodes("*[local-name()='qCom']")
            if ($originais[0].ChildNodes.Count -eq 1 -and $originais[0].FirstChild.NodeType -eq 'Text' -and
                $originais[0].NamespaceURI -ceq $produto.NamespaceURI -and
                $produto.SelectNodes("*[local-name()='xProd']").Count -eq 1 -and
                $produto.ParentNode.SelectNodes("*[local-name()='prod']").Count -eq 1) {
                if (!$quantidades.Count) {
                    $resultado.QuantidadeComercialOriginal = 'Ausente'
                } elseif ($quantidades.Count -eq 1 -and $quantidades[0].NamespaceURI -ceq $produto.NamespaceURI -and
                    $quantidades[0].ChildNodes.Count -eq 1 -and
                    $quantidades[0].FirstChild.NodeType -eq 'Text' -and
                    $quantidades[0].InnerText -cmatch '\A[0-9]+(?:\.[0-9]+)?\z') {
                    $resultado.QuantidadeComercialOriginal = if ($quantidades[0].InnerText -match '[1-9]') { 'Positiva' } else { 'Zero' }
                }
            }
        }
    }
    if ($Mas01 -and $minimo -and !$resultado.SinalDeProtecao) {
        $itens = $minimo.SelectNodes('n:det[count(n:prod)=1]/n:prod[count(n:xProd)=1]/n:xProd', $ns)
        $ambiente = $minimo.SelectSingleNode("self::n:infNFe[count(n:ide)=1]/n:ide[count(n:tpAmb)=1]/n:tpAmb", $ns)
        if ($ambiente -and $ambiente.ChildNodes.Count -eq 1 -and $ambiente.FirstChild.NodeType -eq 'Text') {
            $resultado.HmlXml = $ambiente.InnerText -ceq '2'
        }
        $alfa = $massa.Original
        $beta = $massa.Alterada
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
