#requires -Version 7.0
# Sonda passiva para C04 e C08. Executar em ThreadJob com uma tabela sincronizada
# nova por sessão. O condutor valida as pastas e os processos antes do uso.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$PastaXml,
    [Parameter(Mandatory)][string[]]$Bases,
    [Parameter(Mandatory)][int[]]$Raizes,
    [Parameter(Mandatory)][hashtable]$Estado,
    [string]$DiretorioSonda = $PSScriptRoot
)
$ErrorActionPreference = 'Stop'
$vigias = [Collections.Generic.List[IO.FileSystemWatcher]]::new()
$fontes = @{}
$ids = [Collections.Generic.HashSet[int]]::new()
$relogio = [Diagnostics.Stopwatch]::StartNew()
$resumo = [ordered]@{
    Amostras = 0; MaiorIntervaloMs = 0; Filhos = 0; RaizAusente = $false
    TcpObservado = $false; UdpObservado = $false
    CriacoesXml = 0; AlteracoesXml = 0; ExclusoesXml = 0; RenomeacoesXml = 0
    PrimeiraCriacao = $null; EventosCanal = 0; Falha = $false
    Entradas = 0; Saidas = 0; EventosLog = 0; FimCoberto = $false
}

function Adicionar-Vigia([string]$Pasta, [string]$Grupo) {
    if ($Pasta -notmatch '^[A-Za-z]:\\') { throw 'Pasta inválida' }
    $caminho = [IO.DirectoryInfo]::new($Pasta)
    if ([IO.DriveInfo]::new($caminho.Root.FullName).DriveType -ne 'Fixed') { throw 'Volume inválido' }
    for ($d = $caminho; $null -ne $d; $d = $d.Parent) {
        if ($d.Attributes -band [IO.FileAttributes]::ReparsePoint) { throw 'Redirecionamento' }
    }
    $vigia = [IO.FileSystemWatcher]::new($caminho.FullName)
    $vigias.Add($vigia)
    if ($Grupo -eq 'XML') { $vigia.Filter = '*.xml' }
    else {
        $vigia.Filters.Add('ENT.TXT')
        $vigia.Filters.Add('SAI.TXT')
        $vigia.Filters.Add('ENT.TMP')
        $vigia.Filters.Add('SAI.TMP')
        $vigia.Filters.Add('LOG.TXT')
    }
    foreach ($tipo in 'Created','Changed','Deleted','Renamed','Error') {
        $chave = [guid]::NewGuid().ToString()
        Register-ObjectEvent -InputObject $vigia -EventName $tipo -SourceIdentifier $chave
        $fontes[$chave] = $Grupo
    }
    $vigia.EnableRaisingEvents = $true
}

function Ler-Eventos {
    foreach ($evento in Get-Event) {
        $grupo = $fontes[$evento.SourceIdentifier]
        if (!$grupo) { continue }
        if ($evento.SourceEventArgs -is [IO.ErrorEventArgs]) { $resumo.Falha = $true }
        elseif ($grupo -eq 'Canal') {
            $resumo.EventosCanal++
            switch -Wildcard ($evento.SourceEventArgs.Name) {
                'ENT.*' { $resumo.Entradas++ }
                'SAI.*' { $resumo.Saidas++ }
                'LOG.TXT' { $resumo.EventosLog++ }
            }
        }
        else {
            switch ($evento.SourceEventArgs.ChangeType) {
                'Created' {
                    $resumo.CriacoesXml++
                    $resumo.PrimeiraCriacao ??= $evento.TimeGenerated
                }
                'Changed' { $resumo.AlteracoesXml++ }
                'Deleted' { $resumo.ExclusoesXml++ }
                'Renamed' { $resumo.RenomeacoesXml++ }
                default { $resumo.Falha = $true }
            }
        }
        Remove-Event -EventIdentifier $evento.EventIdentifier
    }
}

try {
    if ($Estado.AteRespostaFinal) {
        $avaliador = Get-Command -Name (Join-Path $DiretorioSonda 'Avaliar-Encerramento.ps1') -CommandType ExternalScript
    }
    foreach ($idRaiz in $Raizes) { [void]$ids.Add($idRaiz) }
    if (!$ids.Count) { throw 'Sem processo' }
    $inicio = @{}
    foreach ($idRaiz in $ids) {
        $inicio[$idRaiz] = (Get-Process -Id $idRaiz).StartTime
        if (!$inicio[$idRaiz]) { throw 'Processo não identificado' }
    }
    Adicionar-Vigia $PastaXml XML
    foreach ($base in $Bases) { Adicionar-Vigia $base Canal }
    $anterior = $relogio.ElapsedMilliseconds
    do {
        $processos = @(Get-CimInstance -Query 'SELECT ProcessId,ParentProcessId FROM Win32_Process')
        if (!$processos.Count) { throw 'Inventário indisponível' }
        # Conservar descendentes já observados mesmo se o pai sair entre coletas.
        do {
            $quantidade = $ids.Count
            foreach ($p in $processos) {
                if ($ids.Contains($p.ParentProcessId)) { [void]$ids.Add($p.ProcessId) }
            }
        } while ($quantidade -ne $ids.Count)
        $resumo.Filhos = $ids.Count - $inicio.Count
        foreach ($idRaiz in $inicio.Keys) {
            $p = Get-Process -Id $idRaiz -ErrorAction SilentlyContinue
            if (!$p -or $p.StartTime -ne $inicio[$idRaiz] -or $idRaiz -notin $processos.ProcessId) {
                $resumo.RaizAusente = $true
            }
        }
        foreach ($tcp in Get-NetTCPConnection) {
            if ($ids.Contains($tcp.OwningProcess)) { $resumo.TcpObservado = $true }
        }
        foreach ($udp in Get-NetUDPEndpoint) {
            if ($ids.Contains($udp.OwningProcess)) { $resumo.UdpObservado = $true }
        }
        Ler-Eventos
        $agora = $relogio.ElapsedMilliseconds
        $resumo.MaiorIntervaloMs = [Math]::Max([long]$resumo.MaiorIntervaloMs, ($agora - $anterior))
        $anterior = $agora
        $resumo.Amostras++
        $Estado.Resumo = [pscustomobject]([ordered]@{} + $resumo)
        if ($Estado.Parar -or $resumo.Falha -or $resumo.RaizAusente) { break }
        # Só o condutor pode atestar o retorno correspondente. Uma prévia aberta
        # ou um evento no TXT não concluem a operação. Parar é aborto explícito.
        if ($Estado.AteRespostaFinal -and $Estado.Termino) {
            $parecer = & $avaliador -Estado $Estado
            if ($parecer -eq 'Fim acompanhado') { break }
        }
        Start-Sleep -Milliseconds 100
    } while ($true)
}
catch {
    # Não publicar nomes de arquivos, endereços nem mensagens nativas.
    $resumo.LinhaFalha = $_.InvocationInfo.ScriptLineNumber
    $resumo.TipoFalha = $_.Exception.GetType().Name
    $resumo.Falha = $true
}
finally {
    foreach ($vigia in $vigias) { $vigia.Dispose() }
    Ler-Eventos
    if ($Estado.AteRespostaFinal -and !$Estado.Parar -and !$resumo.Falha) {
        $Estado.Resumo = [pscustomobject]([ordered]@{} + $resumo)
        $resumo.FimCoberto = (& $avaliador -Estado $Estado) -eq 'Fim acompanhado'
    }
    foreach ($chave in $fontes.Keys) { Unregister-Event -SourceIdentifier $chave }
    $Estado.Resumo = [pscustomobject]$resumo
    $Estado.Encerrado = $true
}
