#requires -Version 7.3
# Fragmento integralmente fictício, sem chave real, montado em memória.
$ErrorActionPreference='Stop'
Add-Type -Path (Join-Path $PSScriptRoot 'Esquema01.cs'),(Join-Path $PSScriptRoot 'Perfil01.cs'),(Join-Path $PSScriptRoot 'Sessao01.cs')
$chave='0'*44
$nome="$chave-nfe.xml"
$pis='<PIS><PISOutr><CST>99</CST></PISOutr></PIS><COFINS><COFINSOutr><CST>99</CST></COFINSOutr></COFINS>'
$itens=foreach($k in 1,2){
    $icms=if($k -eq 1){'<ICMS00><orig>0</orig><CST>00</CST><modBC>0</modBC><vBC>0.00</vBC><pICMS>0.00</pICMS><vICMS>0.00</vICMS></ICMS00>'}
        else{'<ICMS60><orig>0</orig><CST>60</CST><vBCSTRet>0.00</vBCSTRet><vICMSSTRet>0.00</vICMSSTRet></ICMS60>'}
    @"
<det nItem="$k"><prod><cProd>$k</cProd><cEAN>SEM GTIN</cEAN><xProd>PRODUTO $k</xProd><NCM>00000000</NCM><CFOP>5102</CFOP><uCom>UN</uCom><qCom>1</qCom><vUnCom>2.00</vUnCom><vProd>2.00</vProd><cEANTrib>SEM GTIN</cEANTrib><uTrib>UN</uTrib><qTrib>1</qTrib><vUnTrib>2.00</vUnTrib><indTot>1</indTot></prod>
<imposto><ICMS>$icms</ICMS>$pis</imposto></det>
"@
}
$texto=@"
<?xml version="1.0" encoding="UTF-8"?>
<nfeProc versao="4.00"><NFe xmlns="http://www.portalfiscal.inf.br/nfe"><infNFe versao="4.00" Id="NFe$chave">
<ide><cUF>35</cUF><cNF>00000000</cNF><natOp>SIMULAÇÃO</natOp><mod>55</mod><serie>1</serie><nNF>1</nNF><dhEmi>2026-01-01T12:00:00-03:00</dhEmi><tpNF>1</tpNF><idDest>1</idDest><cMunFG>3500000</cMunFG><tpImp>1</tpImp><tpEmis>1</tpEmis><cDV>0</cDV><tpAmb>2</tpAmb><finNFe>1</finNFe><indFinal>1</indFinal><indPres>1</indPres><procEmi>0</procEmi><verProc>TESTE</verProc></ide>
<emit><CNPJ>00000000000000</CNPJ><xNome>EMPRESA FICTICIA</xNome><xFant/><enderEmit><xLgr>RUA FICTICIA</xLgr><nro>1</nro><xBairro>BAIRRO</xBairro><cMun>3500000</cMun><xMun>TESTE</xMun><UF>SP</UF><CEP>00000000</CEP></enderEmit><IE>000000000000</IE><CRT>3</CRT></emit>
<dest><CNPJ>00000000000000</CNPJ><xNome>TESTE</xNome><indIEDest>9</indIEDest></dest>
$itens
<total><ICMSTot><vBC>0.00</vBC><vICMS>0.00</vICMS><vICMSDeson>0.00</vICMSDeson><vFCP>0.00</vFCP><vBCST>0.00</vBCST><vST>0.00</vST><vFCPST>0.00</vFCPST><vFCPSTRet>0.00</vFCPSTRet><vProd>4.00</vProd><vFrete>0.00</vFrete><vSeg>0.00</vSeg><vDesc>0.00</vDesc><vII>0.00</vII><vIPI>0.00</vIPI><vIPIDevol>0.00</vIPIDevol><vPIS>0.00</vPIS><vCOFINS>0.00</vCOFINS><vOutro>0.00</vOutro><vNF>4.00</vNF></ICMSTot></total>
<transp><modFrete>9</modFrete><vol><esp/></vol></transp><pag><detPag><tPag>90</tPag></detPag></pag>
</infNFe></NFe></nfeProc>
"@
$utf8=[Text.UTF8Encoding]::new($false,$true)
$bytes=$utf8.GetBytes([char]0xfeff+$texto)

function Verificar-Caso([int]$Numero,[bool]$Passou) {
    $id='R{0:D2}' -f $Numero
    if(!$Passou){throw "$id REPROVADO"}
    "$id APROVADO"
}
function Testar-Recusa([scriptblock]$Bloco) {
    try { & $Bloco | Out-Null; return $false }
    catch { return $true }
}

$erros=[Ensaio002C.Perfil01]::Examinar($bytes,$nome)
Verificar-Caso 1 (($erros -join ',') -ceq 'emit/xFant,PIS/PISOutr,COFINS/COFINSOutr,ICMS60/vICMSSTRet,PIS/PISOutr,COFINS/COFINSOutr,vol/esp,pag/detPag,-/NFe')
$casos=@(
    @('<nfeProc ','<nfeProc xmlns="http://www.portalfiscal.inf.br/nfe" '),
    @('</NFe>','<Signature xmlns="http://www.w3.org/2000/09/xmldsig#"/></NFe>'),
    @('</nfeProc>','<protNFe/></nfeProc>'),
    @('</infNFe>','<infProt/></infNFe>'),
    @('<xFant/>','<xFant><SignedInfo/></xFant>'),
    @('<esp/>','<esp xml:lang="pt"/>'),
    @('<tPag>90','<tPag>XYZ'),
    @('<CST>99','<CST>XXX'),
    @('<vICMSSTRet>0.00','<vICMSSTRet>xyz'),
    @('</ICMS60>','<nProt/></ICMS60>'),
    @('<qCom>1','<qCom>0'),
    @('<qTrib>1','<qTrib>2'),
    @('<vNF>4.00','<vNF>0.00'),
    @('<vProd>4.00','<vProd>8.00'),
    @('<vUnCom>2.00','<vUnCom>1.00'),
    @('<vOutro>0.00','<vOutro>1.00'),
    @('nItem="2"','nItem="1"'),
    @('PRODUTO 2','PRODUTO 1'),
    @('PRODUTO 2','PRODUTO TESTE BETA'),
    @('PRODUTO 1','PRODUTO &#49;'),
    @('PRODUTO 1','<![CDATA[PRODUTO 1]]>'),
    @('PRODUTO 1','PRODUTO 10'),
    @('<tpAmb>2','<tpAmb>1'),
    @('<mod>55','<mod>65'),
    @('<nfeProc ','<!DOCTYPE nfeProc><nfeProc '),
    @('<cNF>00000000','<cNF>ERRO'),
    @('<nfeProc ','<nfeProc atributo="x" '),
    @('</NFe>','<infNFe/></NFe>'),
    @('</nfeProc>','<NFe/></nfeProc>'),
    @('UTF-8','ISO-8859-1'),
    @('</infNFe>','<evento/></infNFe>'),
    @('<cProd>1</cProd>',''),
    @('<dest>','<dest xmlns="">'),
    @('<vICMSSTRet>0.00','<vICMSSTRet><Signature/>'),
    @('<pag>','<pag><detPag/>')
)
$numero=1
foreach($par in $casos) {
    $invalido=$texto.Replace($par[0],$par[1])
    if($invalido -ceq $texto){throw 'Mutação ausente'}
    Verificar-Caso (++$numero) (Testar-Recusa { [Ensaio002C.Perfil01]::Examinar($utf8.GetBytes($invalido),$nome) })
}
Verificar-Caso 37 (Testar-Recusa { [Ensaio002C.Perfil01]::Examinar($bytes,('1'+$nome.Substring(1))) })
Verificar-Caso 38 (Testar-Recusa { [Ensaio002C.Perfil01]::Examinar($bytes,'anterior.xml') })

# Somente diretórios novos em TEMP. Não há criação de DEBUG ou acesso a documentos da loja.
$script:posse=$true
function Iniciar-Fixture([byte[]]$Dados) {
    $script:posse=$true
    $script:sessao=[Ensaio002C.Sessao01]::new([Func[bool]]{$script:posse},$true)
    if(!$sessao.Simulacao){throw 'Exige TEMP'}
    $script:arquivo=Join-Path $sessao.Pasta $nome
    $script:outro=Join-Path $sessao.Pasta 'extra.tmp'
    # Separar o início da sessão do instante de criação no relógio do volume.
    Start-Sleep -Milliseconds 80
    [IO.File]::WriteAllBytes($arquivo,$Dados)
    $espera=[Diagnostics.Stopwatch]::StartNew()
    while(!$sessao.CriacaoObservada -and $espera.ElapsedMilliseconds -lt 3000){
        Start-Sleep -Milliseconds 20
    }
}
function Encerrar-Fixture {
    $sessao.Dispose()
    foreach($f in $arquivo,$outro){[IO.File]::Delete($f)}
    [IO.Directory]::Delete($sessao.Pasta,$false)
    if($sessao.Reserva){
        [IO.File]::Delete($sessao.Reserva)
        [IO.File]::Delete($sessao.Candidato)
        [IO.Directory]::Delete([IO.Path]::GetDirectoryName($sessao.Reserva),$false)
    }
}
function Ler-Fixture { $sessao.Revisar('ATIVO','RENOMEANDO ARQUIVO',$true,$true,$true) }
Verificar-Caso 55 (Testar-Recusa { [Ensaio002C.Perfil01]::Examinar($utf8.GetBytes($texto.Replace($pis,'')),$nome) })
Verificar-Caso 56 (Testar-Recusa { [Ensaio002C.Perfil01]::Examinar($utf8.GetBytes($texto.Replace('<detPag><tPag>90</tPag></detPag>','')),$nome) })
Verificar-Caso 57 (Testar-Recusa { [Ensaio002C.Perfil01]::Examinar($utf8.GetBytes($texto.Replace('<xFant/>','<xFant><nfeProc/></xFant>')),$nome) })
$esperado=$utf8.GetBytes([char]0xfeff+$texto.Replace('PRODUTO 1','PRODUTO TESTE BETA'))
Iniciar-Fixture $bytes
try {
    Ler-Fixture
    Verificar-Caso 39 (Testar-Recusa { $sessao.Separar($true,$false) })
    $sessao.Separar($true,$true)
    Verificar-Caso 40 ([Linq.Enumerable]::SequenceEqual[byte]($bytes,[IO.File]::ReadAllBytes($sessao.Reserva)) -and
        [IO.Path]::GetDirectoryName($sessao.Reserva) -ne $sessao.Pasta)
    Verificar-Caso 41 ([Linq.Enumerable]::SequenceEqual[byte]($esperado,[IO.File]::ReadAllBytes($sessao.Candidato)))
    Verificar-Caso 42 (Testar-Recusa { $sessao.ConferirPersistencia() })
    $sessao.AntesDaSubstituicao()
    [IO.File]::Replace($sessao.Candidato,$arquivo,[NullString]::Value)
    $sessao.ConferirPersistencia()
    Verificar-Caso 43 ([Linq.Enumerable]::SequenceEqual[byte]($esperado,[IO.File]::ReadAllBytes($arquivo)))
    [IO.File]::AppendAllText($arquivo,' ')
    Verificar-Caso 44 (Testar-Recusa { $sessao.ConferirPersistencia() })
} finally { Encerrar-Fixture }
foreach($falha in 45..54){
    Iniciar-Fixture $bytes
    try {
        switch($falha) {
            45 { $script:posse=$false }
            46 { [IO.File]::WriteAllText($outro,'x') }
            47 { [IO.File]::Move($arquivo,$outro);[IO.File]::WriteAllBytes($arquivo,$bytes);[IO.File]::Delete($outro);Start-Sleep -Milliseconds 180 }
            48 { Ler-Fixture;[IO.File]::AppendAllText($arquivo,' ') }
            49 { Ler-Fixture;$sessao.Separar($true,$true);[IO.File]::AppendAllText($sessao.Reserva,' ') }
            50 { Ler-Fixture;$sessao.Separar($true,$true);[IO.File]::AppendAllText($sessao.Candidato,' ') }
        }
        $recusado=Testar-Recusa {
            if($falha -le 47){Ler-Fixture}
            elseif($falha -eq 48){$sessao.Separar($true,$true)}
            elseif($falha -le 50){$sessao.AntesDaSubstituicao()}
            elseif($falha -eq 51){$sessao.Revisar('OUTRO','RENOMEANDO ARQUIVO',$true,$true,$true)}
            else{$sessao.Revisar('ATIVO','RENOMEANDO ARQUIVO',($falha -ne 52),($falha -ne 53),($falha -ne 54))}
        }
        Verificar-Caso $falha $recusado
    } finally { Encerrar-Fixture }
}

# Outra sessão com variação de conteúdo. Somente as leituras dela são vinculadas.
Iniciar-Fixture ($utf8.GetBytes($texto.Replace('PRODUTO 2','OUTRO ITEM')))
try {
    Ler-Fixture
    Verificar-Caso 58 ($sessao.PendenciasXsd.Count -eq 9 -and !$sessao.Reserva)
} finally { Encerrar-Fixture }
Iniciar-Fixture $bytes
try {
    Verificar-Caso 59 (Testar-Recusa { $sessao.Revisar('ATIVO','OUTRO',$true,$true,$true) })
} finally { Encerrar-Fixture }
Iniciar-Fixture $bytes
try {
    Ler-Fixture
    $sessao.Separar($true,$true)
    $sessao.AntesDaSubstituicao()
    # Bytes corretos em um objeto diferente não comprovam a identidade preparada.
    [IO.File]::WriteAllBytes($arquivo,$esperado)
    Verificar-Caso 60 (Testar-Recusa { $sessao.ConferirPersistencia() })
} finally { Encerrar-Fixture }
