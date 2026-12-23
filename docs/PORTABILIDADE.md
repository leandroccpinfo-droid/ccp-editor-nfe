# Publicação local e portabilidade — 001-G

> **Registro histórico.** Os comandos e o roteiro abaixo pertencem à 001-G. Preserve o destino ocupado. Para candidatos futuros, consulte o [procedimento para novas publicações](#novos-candidatos-locais).

## Gerar e conferir o pacote

A partir da raiz, com o SDK 10.0.405 e o diretório de saída vazio:

```powershell
dotnet build CCP.EditorNFe.slnx -c Release
dotnet publish src/CCP.EditorNFe/CCP.EditorNFe.csproj -c Release -p:PublishProfile=WinX64
Get-ChildItem -Force artifacts/publish/win-x64
Get-FileHash artifacts/publish/win-x64/CCP.EditorNFe.exe -Algorithm SHA256
```

O [perfil WinX64](../src/CCP.EditorNFe/Properties/PublishProfiles/WinX64.pubxml) inclui o runtime (SelfContained), reúne os componentes no EXE (PublishSingleFile) e permite extrair bibliotecas nativas (IncludeNativeLibrariesForSelfExtract). Não aplica trimming ao WPF. Desativa símbolos somente na publicação pelo perfil; o projeto mantém suas configurações de diagnóstico nos builds normais. Nenhum pacote de terceiros foi adicionado. A saída é local e ignorada pelo Git.

## Teste na máquina de desenvolvimento — 14/12/2026

| Verificação | Resultado |
| --- | --- |
| Host testado | Windows 11 Pro, versão informada 26H2, build 26300.10251, x64; SDK 10.0.405 e Microsoft.WindowsDesktop.App 10.0.16 já instalados |
| Distribuição | Somente CCP.EditorNFe.exe; 139.789.348 bytes, sem PDB ou DLL ao lado |
| SHA-256 da publicação e da cópia | `0AE8412A14354500527D64A4777ED50D709DC950BA3FA758138E3849DB9BB87B` |
| Execução isolada | Somente o EXE foi copiado para uma pasta temporária vazia, usada também como diretório de trabalho. A automação no Windows confirmou abertura, navegação ao editor, edição de descrição sintética, comparação de valores, conclusão simulada e fechamento normal (código 0). |
| Extração | DOTNET_BUNDLE_EXTRACT_BASE_DIR apontou apenas no processo testado para uma segunda pasta temporária nova. Após encerrar, a pasta da aplicação continha somente o EXE; na pasta de extração ficaram cinco DLLs (8.215.912 bytes): D3DCompiler_47_cor3, PenImc_cor3, PresentationNative_cor3, vcruntime140_cor3 e wpfgfx_cor3. Nenhum cache compartilhado foi apagado. |

Arquivo único **para copiar** não significa ausência de escrita em disco: a execução requer um destino gravável para extração. A conferência se limitou à pasta do EXE e à extração dedicada, não a todo o disco. O hash identifica esta publicação específica. O teste não comprova compatibilidade de outras versões de Windows, execução offline ou independência do runtime instalado.

## Teste independente confirmado pelo responsável — 14/12/2026

No [comentário da Issue #6](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/6#issuecomment-7710306573), o responsável técnico confirmou **8/8 testes aprovados**: conferiu o SHA-256 do mesmo EXE identificado acima e relatou execução offline como usuário comum, sem Desktop Runtime .NET 10 pré-instalado, navegação, edição sintética e encerramento normal.

O `winver` informado identificou **Windows 11 Pro 26H2, build 26300.10251**. O `Get-ComputerInfo` indicou arquitetura de 64 bits, mas retornou o nome divergente “Windows 10 Pro”. Adota-se a identificação do `winver`; o resultado não comprova suporte ao Windows 10 nem a outras builds.

A build coincide com a da máquina de desenvolvimento. A independência do ambiente e a ausência do runtime são declarações do responsável técnico, não verificadas remotamente. Não foi fornecido inventário, código numérico de saída nem medição de extração para o teste independente; os números da tabela acima pertencem apenas ao teste local.

## Divergência de integridade observada em 22/12/2026

Na recuperação, a conferência com `Get-FileHash -Algorithm SHA256` encontrou valores distintos para arquivos de mesmo tamanho.

| Identificação | Bytes | SHA-256 |
| --- | ---: | --- |
| 001-G homologada em 14/12/2026, conforme registro original | 139.789.348 | `0AE8412A14354500527D64A4777ED50D709DC950BA3FA758138E3849DB9BB87B` |
| Cópia encontrada em `artifacts/publish/win-x64/CCP.EditorNFe.exe` na árvore de desenvolvimento em 22/12/2026 | 139.789.348 | `319753CB44625B2A0F49023C644BBC66742C48C625B5957F5A76674EB0F5BB7C` |

**Causa indeterminada.** A cópia encontrada não corresponde ao hash homologado. Preservar o arquivo como encontrado, sem reconstruir, substituir, remover ou sobrescrever. Manter o hash original e o aceite histórico vinculados exclusivamente à publicação de 14/12. Não usar a cópia atual como evidência de execução daquela publicação.

## Roteiro para repetir o teste independente

As instruções de rede e de registro no PR abaixo documentam o roteiro da época. Não concedem permissão para mudar a rede ou escrever no GitHub. Para novas rodadas, usar o padrão corporativo e o procedimento ao fim deste documento.

1. Usar uma VM ou máquina de laboratório Windows x64 compatível com a [matriz oficial do .NET 10](https://github.com/dotnet/core/blob/main/release-notes/10.0/supported-os.md), sem SDK nem runtime Desktop .NET 10 previamente instalados. Registrar edição, versão, build e arquitetura. Confirmar pelo inventário da imagem e, se houver host dotnet, por `dotnet --list-runtimes`; ausência do comando no PATH, sozinha, não é prova. Não desinstalar componentes da estação de trabalho.
2. Copiar somente o EXE para uma pasta vazia e conferir tamanho e SHA-256. Usar uma VM já isolada da rede ou desconectar **somente a rede virtual de teste** antes da primeira execução. Não alterar a rede da estação nem usar ambiente de cliente.
3. Com usuário comum, abrir o EXE a partir da pasta da cópia (PowerShell: `$app = Start-Process .\CCP.EditorNFe.exe -PassThru`). Para medir a extração separadamente, definir DOTNET_BUNDLE_EXTRACT_BASE_DIR no shell de teste para uma pasta nova e gravável antes de iniciar. Registrar eventual pedido de instalação ou erro de permissão.
4. Simular depuração e chegada do XML; editar a descrição de um produto, salvar na sessão e conferir original e novo valor na revisão. Concluir a simulação e fechar a janela. Conferir `$app.WaitForExit(); $app.ExitCode` e o conteúdo das duas pastas após encerrar.
5. Registrar no PR o hash, ambiente sem runtime prévio, condição de rede, resultado de cada passo, código de saída e arquivos extraídos, sem caminhos pessoais ou logs brutos. Remover manualmente a cópia de teste, sem apagar cache compartilhado. Se houver falha, registrar o ponto da falha e manter a pendência.

O roteiro descreve como repetir o teste; não é um inventário das verificações realizadas pelo responsável técnico.

---

# Publicação local e portabilidade — 002-A

## Identidade visual

Em 14/12/2026, na etapa 002-A (Issue #8), foi incorporado o ícone oficial da CCP ao executável e à janela WPF.

O versionamento público do arquivo original foi autorizado pelo responsável técnico.

A implementação utiliza as propriedades ApplicationIcon e Icon, com recurso incorporado ao projeto, sem dependências adicionais ou necessidade de distribuir o arquivo ICO separadamente.

O perfil de publicação WinX64 permanece inalterado.

## Integridade do recurso

Arquivo: `src/CCP.EditorNFe/logo-ccp2.ico`

SHA-256:

`F780CD2102D86F55E3E3D18EAC651EBADB0B4380268B229A5FF1FBFDF803BA27`

O hash do arquivo incorporado corresponde ao hash do arquivo original disponibilizado pelo responsável técnico.

## Identificação da publicação

| Propriedade | Resultado |
| --- | --- |
| Data de geração | 14/12/2026 |
| Horário registrado | 16:13:02 |
| Executável | CCP.EditorNFe.exe |
| Diretório | artifacts/002-A/win-x64/ |
| Tamanho | 140.583.972 bytes |
| Tamanho da publicação 001-G | 139.789.348 bytes |
| Aumento de tamanho | 794.624 bytes (aproximadamente 0,57%) |

SHA-256 do executável 002-A:

`5E705AA9F0F2CFE8F7A380A723FA8AE92A1AAD77457DCAF8D4DF400385623C4E`

O hash identifica exclusivamente esta publicação e não substitui o registro histórico da etapa 001-G.

## Compilação de conferência

Comando executado manualmente:

```powershell
dotnet build CCP.EditorNFe.slnx -c Release
```

Resultados:

| Verificação | Resultado |
| --- | --- |
| Restauração | Sucesso em 1,1 segundo |
| Compilação | Sucesso em 3,8 segundos |
| Tempo total | 5,3 segundos |
| Framework | net10.0-windows |
| Avisos reportados | Nenhum |
| Erros reportados | Nenhum |

A compilação de conferência não substituiu a publicação previamente gerada no diretório artifacts/002-A/win-x64/.

## Validação manual

O responsável técnico confirmou a aprovação dos testes manuais da etapa 002-A.

A exibição do ícone no Windows Explorer e na janela WPF foi confirmada visualmente.

A revisão das alterações não identificou modificações na lógica funcional, no layout aprovado ou no perfil de publicação.

## Validação independente de portabilidade

Estado: APROVADA.

Em 15/12/2026, o responsável técnico confirmou a aprovação de 10/10 testes independentes de portabilidade do executável da etapa 002-A.

A validação foi realizada em outra máquina, utilizando a ISO padrão da CCP, com o conjunto habitual de programas corporativos instalados.

### Ambiente de homologação

A identificação do ambiente foi complementada em 16/12/2026 por meio do winver, da consulta ao registro do Windows e de comandos PowerShell.

| Propriedade | Resultado |
| --- | --- |
| Sistema operacional | Windows 10 Enterprise LTSC 2021 |
| EditionID | EnterpriseS |
| Versão | 21H2 |
| CurrentBuild | 19044 |
| UBR | 7943 |
| Compilação completa | 19044.7943 |
| Arquitetura | 64 bits |
| Instalação | ISO padrão da CCP |
| Programas instalados | Conjunto padrão da CCP |

### Identificação do executável validado

| Propriedade | Resultado |
| --- | --- |
| Executável | CCP.EditorNFe.exe |
| Tamanho registrado da publicação | 140.583.972 bytes |
| Distribuição | Executável único |
| Integridade SHA-256 da cópia | Confirmada pelo responsável técnico |

SHA-256 da publicação validada:

`5E705AA9F0F2CFE8F7A380A723FA8AE92A1AAD77457DCAF8D4DF400385623C4E`

### Resultados dos testes independentes

| Nº | Teste | Resultado |
| --- | --- | --- |
| 1 | Distribuição contendo somente o EXE | APROVADO |
| 2 | Conferência do SHA-256 da cópia | APROVADO |
| 3 | Execução em ambiente Windows independente | APROVADO |
| 4 | Execução offline | APROVADO |
| 5 | Execução como usuário comum | APROVADO |
| 6 | Ausência de Desktop Runtime .NET 10 previamente instalado | APROVADO |
| 7 | Ícone correto no Explorer, janela WPF, barra de tarefas e Alt+Tab | APROVADO |
| 8 | Regressão funcional do protótipo | APROVADO |
| 9 | Encerramento normal da aplicação | APROVADO |
| 10 | Conferência dos arquivos auxiliares e da extração do runtime | APROVADO |

Resultado consolidado: **10/10 testes aprovados (100%)**.

### Conferência complementar do ambiente

Em 16/12/2026, foram executados os seguintes comandos PowerShell na máquina de homologação:

```powershell
(Get-CimInstance Win32_OperatingSystem).OSArchitecture

Test-Path "C:\Program Files\dotnet\shared\Microsoft.WindowsDesktop.App\10.*"

Test-Path "C:\Program Files (x86)\dotnet\shared\Microsoft.WindowsDesktop.App\10.*"
```

Resultados informados:

```text
64 bits
False
False
```

Os resultados confirmam a arquitetura de 64 bits e a ausência do Desktop Runtime .NET 10 nos diretórios padrão consultados.

A execução bem-sucedida do aplicativo nesse ambiente, associada aos resultados dos testes independentes, sustenta a aprovação da publicação self-contained da etapa 002-A.

As evidências foram fornecidas pelo responsável técnico. Não houve inspeção remota da máquina de homologação.

Não foram fornecidos o código numérico de saída do processo, a relação detalhada dos arquivos extraídos ou medições quantitativas da extração para esta publicação.

### Padrão corporativo de homologação — decisão confirmada

Em 16/12/2026, o responsável técnico definiu que as homologações futuras do CCP Editor NF-e serão realizadas exclusivamente em ambientes Windows que utilizem o padrão corporativo da CCP.

O ambiente de referência atualmente identificado é:

- Windows 10 Enterprise LTSC 2021.
- Versão 21H2.
- Build 19044.7943.
- Arquitetura x64.
- ISO padrão da CCP.
- Conjunto habitual de programas corporativos instalados.

Não será exigida homologação em outras versões do Windows fora do padrão corporativo da CCP.

Essa decisão delimita o escopo de homologação, sem alterar a arquitetura da aplicação, o framework de destino ou o perfil de publicação WinX64.

As evidências históricas do CKP-001, obtidas em Windows 11 Pro 26H2, build 26300.10251, permanecem válidas exclusivamente para a publicação testada naquela etapa.

Os resultados da etapa 002-A não devem ser generalizados para outras versões, builds ou configurações do Windows que não tenham sido efetivamente testadas.

### Conclusão técnica

A publicação 002-A foi aprovada nos testes independentes de portabilidade e identidade visual.

Não foram identificadas pendências técnicas impeditivas nos testes realizados.

A etapa 002-A foi concluída em 18/12/2026, após aprovação técnica, revisão final, integração autorizada do [Pull Request #9](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/9) à branch main e encerramento da [Issue #8](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/8).

Baseline oficial de integração da etapa 002-A:

`909646d67ef4d347032425df90d52011ee2bf1c4`

A sincronização da branch main local e remota foi confirmada, com preservação dos commits de implementação e consolidação documental.

O encerramento formal não exigiu nova compilação, publicação ou repetição dos testes de portabilidade.

O executável homologado permanece identificado pelo SHA-256:

`5E705AA9F0F2CFE8F7A380A723FA8AE92A1AAD77457DCAF8D4DF400385623C4E`

A baseline de integração identifica o estado do código-fonte integrado, enquanto o SHA-256 identifica exclusivamente o executável efetivamente homologado.

O registro de encerramento da etapa está consolidado em [CHECKPOINTS.md](CHECKPOINTS.md).

## Limitações

O relatório original de execução do Codex não foi disponibilizado devido à interrupção por limite de utilização. As evidências desta etapa foram recuperadas por inspeção das alterações locais, conferência dos arquivos, compilação manual e aprovação dos testes pelo responsável técnico.

Nenhum executável foi versionado ou disponibilizado em release público.

Os critérios técnicos de aceitação da Issue #8 foram considerados atendidos pelo responsável técnico, com encerramento confirmado em 18/12/2026.

O encerramento formal da etapa 002-A não elimina as limitações das evidências registradas neste documento nem amplia o escopo de compatibilidade das publicações homologadas.

**Diretriz histórica da 002-A**

As publicações futuras deverão ser homologadas individualmente, conforme o padrão corporativo da CCP e os critérios estabelecidos em [ROADMAP.md](ROADMAP.md).

O registro acima preserva a orientação da época. Nos ciclos regidos pelo novo protocolo, cada candidato intermediário terá verificação técnica própria. A homologação humana independente se concentra no produto final. Permanecem obrigatórias as provas necessárias antes de uma operação dependente.

---

# Novos candidatos locais

A preparação documental e a aprovação humana antecedem a integração autorizada à `main`. Após a integração, exigir autorização efetiva do primeiro ciclo conforme o [protocolo](PROTOCOLO_DESENVOLVIMENTO_AUTONOMO.md#vigência). A preparação de 22/12/2026 não autoriza publicação.

Uma única autorização pode incluir as repetições previstas de publicação local de candidatos, commit, push, criação e atualização de Issues e PRs Draft. Executar as rodadas cobertas sem renovar pedidos. Respeitar os destinos e limites de cada ação. Integrações internas exigem previsão expressa no ciclo. Ações de maior risco, merge na `main`, encerramento definitivo e release oficial exigem autorização humana específica.

## Verificação técnica de cada candidato

1. Conferir o escopo, o perfil WinX64, os testes e o build Release aplicáveis. Registrar data, ambiente, SDK, branch, SHA e alterações locais. Se houver código sem commit, identificar também o diff, os arquivos novos e os hashes das fontes efetivamente usadas.
2. Escolher uma pasta nova e exclusiva por etapa e rodada. Conferir o destino antes de publicar. Informá-lo explicitamente com `-o` no comando `dotnet publish` do projeto da aplicação com `-c Release -p:PublishProfile=WinX64`. Se já existir, preservar a pasta e escolher outro destino autorizado. Não reutilizar o destino padrão ocupado da 001-G.
3. Registrar comando, saída, inventário, tamanho em bytes e SHA-256. Confirmar EXE único, autocontido, win-x64, sem instalador. Conferir novamente o hash na cópia de teste. Em caso de divergência, preservar a publicação e a cópia, suspender o uso da cópia e registrar a ocorrência.
4. Registrar por ID o comportamento comprovado, o método e os limites da cobertura. Admitir [evidência técnica equivalente](PROTOCOLO_DESENVOLVIMENTO_AUTONOMO.md#tratamento-de-verificações-humanas) quando o critério permitir. Manter pendentes os aspectos humanos diferidos. Impedir uso dependente enquanto faltar prova técnica obrigatória.
5. Vincular cada resultado ao candidato e ao ambiente testados. Registrar o relatório no GitHub somente se essa ação estiver coberta pelo ciclo. Não versionar ou anexar executáveis. A publicação local não autoriza distribuição a clientes, encerramento de Issue ou release oficial.

## Homologação independente final

1. Preparar cópia identificada do candidato final e roteiro por ID, incluindo as verificações diferidas. Usar o [padrão CCP](ROADMAP.md) em laboratório independente já offline, como usuário comum. Registrar ISO, edição, versão, build, arquitetura e inventário que comprove ausência prévia do Desktop Runtime .NET 10. Não alterar a estação, rede ou ACLs para obter o resultado.
2. Registrar regressão funcional e visual, abertura, código de saída, extração de DLLs, arquivos auxiliares e resíduos. Remover apenas a cópia de teste identificada no roteiro, preservando publicações e caches compartilhados. Distinguir extração do runtime, persistência de preferências e tentativas de comunicação. Documentar limites da auditoria.
3. Comparar as evidências anteriores com a versão final, repetir por impacto, registrar o parecer humano e preservar o histórico de cada candidato. Um novo hash exige nova avaliação da cobertura. Não transferir o aceite humano entre publicações.

---

# Publicação local e portabilidade — 002-B

**21/12/2026 — publicação de desenvolvimento; homologação independente pendente.**

Saída exclusiva: `artifacts/002-B/win-x64/CCP.EditorNFe.exe` · 140.624.932 bytes · SHA-256 `5615C2B34A801905D9B610C7B0D4F46F776A6FA6C12D63374B76DD9002B2D472`.

Windows 11 Pro 26H2 26300.10251 x64, SDK 10.0.405, usuário sem elevação. Restore bem-sucedido e build Release da solução com zero avisos e zero erros. Comandos e resultados por caso em [TESTES_002_B.md](TESTES_002_B.md). Publicação local às 16:04:14 pelo perfil WinX64 inalterado, com apenas o destino de saída explícito para preservar as publicações anteriores.

- `dotnet publish src/CCP.EditorNFe/CCP.EditorNFe.csproj -c Release -p:PublishProfile=WinX64 -o artifacts/002-B/win-x64` terminou com sucesso, sem avisos ou erros reportados.
- Distribuição: somente o EXE self-contained single-file, win-x64, sem trimming, com extração nativa habilitada. Nenhum PDB, DLL ou ICO ao lado. Não distribuir o executor de testes.
- O SHA-256 da cópia em pasta temporária exclusiva coincidiu com a publicação. A cópia foi removida sem execução e a publicação foi preservada. ICO original conferido: `F780CD2102D86F55E3E3D18EAC651EBADB0B4380268B229A5FF1FBFDF803BA27`.
- A automação WPF foi executada pelo projeto de testes, com ambiente sintético. O EXE distribuível não foi aberto na estação para evitar consultar caminhos operacionais reais. Extração, código de saída do EXE, funcionamento offline e sem runtime, conferência visual e remoção após uso ainda dependem do laboratório corporativo. Não extrapolar os resultados de 001-G ou 002-A.

## Publicação R02

**22/12/2026, 15:34:57 (horário local) — desenvolvimento, sem release.** Windows Professional 26H2, 26300.10251 x64, SDK 10.0.405. [Regressão e homologação pendente](TESTES_002_B_R02.md). Perfil WinX64, projeto da aplicação, XAML e ícone preservados. Self-contained, single-file, extração nativa habilitada, sem trimming. Não distribuir o executor.

| Rodada | Caminho relativo | Bytes | SHA-256 |
| --- | --- | ---: | --- |
| R01 | `artifacts/002-B/win-x64/CCP.EditorNFe.exe` | 140.624.932 | `5615C2B34A801905D9B610C7B0D4F46F776A6FA6C12D63374B76DD9002B2D472` |
| R02 | `artifacts/002-B/R02/win-x64/CCP.EditorNFe.exe` | 140.633.124 | `AB479F71F6A74FE1BC73E2F856515252E77846A4C6B6BE8FFC58DD64C82D973D` |

Cada saída continha somente o EXE. O destino R02 não existia antes da publicação. A R01 teve tamanho, inventário e hash idênticos antes e depois. Na R01 o EXE veio de ed2a681; o ajuste de TE-12 posterior não alterou a aplicação. O uso humano de outra cópia da R01 consta em [HI-08](TESTES_002_B.md#homologação-r01).

```powershell
dotnet publish src/CCP.EditorNFe/CCP.EditorNFe.csproj -c Release -p:PublishProfile=WinX64 -o artifacts/002-B/R02/win-x64
Get-ChildItem -Force -LiteralPath artifacts/002-B/R02/win-x64
Get-FileHash -LiteralPath artifacts/002-B/R02/win-x64/CCP.EditorNFe.exe -Algorithm SHA256
```

Publicação concluída (saída 0, sem erro ou aviso reportado). Comando histórico: não reutilizar o diretório já preenchido.

### Procedência local sem commit

Branch `feature/002-b-configuracao-operacional`, HEAD `3b8507c1fc13610c1379352e4a4e9a6b7c0ea105`, main `abc485a41391fa2203c6e6cdad0821f9b4a8ce4c`. **O HEAD sozinho não reproduz esta publicação.** Duas diferenças locais em src, ambas incorporadas:

| Fonte | Estado contra HEAD | SHA-256 dos bytes locais |
| --- | --- | --- |
| [InitialIni.cs](../src/CCP.EditorNFe/InitialIni.cs) | Novo | `F2A7B06E85DC9EABD53E2B6D17895E184061F3A3EE6160910D0CDB0F2542F501` |
| [WindowsOperationalEnvironment.cs](../src/CCP.EditorNFe/WindowsOperationalEnvironment.cs) | Modificado | `6D9FF834C6916D01BFD1CD361CB1A36EFBAD144172D20AD047B206971CBBB723` |

Inventários conferidos antes e depois da publicação. Para cada escopo, usar `git ls-files --cached --others --exclude-standard -- <escopo>` na raiz, ordenar os caminhos relativos com barras / por ordem ordinal, concatenar por arquivo o SHA-256 hexadecimal maiúsculo dos bytes locais, dois espaços, caminho e LF (inclusive no último). Calcular SHA-256 do manifesto UTF-8 sem BOM. Conversão de finais de linha altera esses identificadores.

- src (17 arquivos): `DB724157C77B8EC262BAB8D6F4DCADE7AE7C68953B41D8A91A7AF616E754C06F`.
- tests (7 arquivos, não distribuídos): `7E4101C5ECEE02561CD0E9C9AF5EB39F89C978A8AAC8D011B91405718D2B5A66`. Novo JunctionTests.cs; alterações no projeto de testes, OperationalTests.cs, Program.cs, SyntheticEnvironment.cs e WindowsTests.cs. Documentação consolidada após a publicação.
- Assembly da aplicação win-x64: 601.600 bytes, SHA-256 `B9A3FDC338B8F76CD3862CA1F5347D650303A8778D5072346039A41473F0F4D8`. Sequência integral encontrada no EXE a partir do deslocamento 10.260.480 (base zero). Inspeção de metadados: origem literal igual à constante operacional, Read sem argumentos, sem métodos parciais de sincronização e sem a classe de fixture. O nome parcial BeforeReading encontrado fora do assembly é parte de CloseXamlWriterBeforeReading do framework; não é o método do executor.

### Extração controlada e remoção

Em uma raiz temporária local exclusiva, cópia e publicação tiveram o mesmo hash. Somente no processo filho, `DOTNET_BUNDLE_EXTRACT_BASE_DIR` apontou para outra pasta da fixture, com diagnósticos habilitados e `DOTNET_DefaultDiagnosticPortSuspend=1` para aguardar antes do código gerenciado. Observou-se a porta diagnóstica local do PID e nenhuma janela. Não houve comando de retomada. A amostra de módulos não confirmou CoreCLR, nem houve mensagem textual de suspensão. O executor externo interrompeu deliberadamente a cópia (código -1); **não foi teste de abertura WPF ou saída normal do EXE**. Ver [suspensão do runtime](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/diagnostic-port) e [extração single-file](https://learn.microsoft.com/en-us/dotnet/core/deploying/single-file/overview).

| DLL extraída | Bytes |
| --- | ---: |
| D3DCompiler_47_cor3.dll | 4.741.488 |
| PenImc_cor3.dll | 157.992 |
| PresentationNative_cor3.dll | 1.235.240 |
| vcruntime140_cor3.dll | 124.544 |
| wpfgfx_cor3.dll | 1.956.648 |
| **Total (5)** | **8.215.912** |

Somente o EXE na pasta da cópia. Hash novamente conferido antes da remoção. A cópia, a extração dedicada e a raiz foram removidas por comando, com ausência confirmada e publicação íntegra. Nenhum cache compartilhado foi removido. A extração do runtime não é persistência de loja ou XML. Registros e caches do Windows não foram auditados globalmente; a origem de eventuais resíduos exige atribuição por processo e operação. TF-09 local não encerra HR02-15, TE-11 ou TF-10.

## Publicação R03

**Atualização posterior à publicação.** Ver [seis execuções e extração efetiva na estação](VALIDACAO_002_B_ESTACAO.md). As limitações no fim desta seção descrevem o momento da publicação.

**23/12/2026 · Candidato local de desenvolvimento.** Branch `feature/002-b-continuacao-r02`, commit `d9d971394de1f0de589696825d37381a117c6e94`, árvore e índice limpos ao publicar. Windows Professional 26H2 x64 26300.10251, SDK 10.0.405. [Execução e pendências](TESTES_002_B_R03.md). Destino novo na árvore de continuação. Não repetir o comando no mesmo destino.

```powershell
dotnet publish src/CCP.EditorNFe/CCP.EditorNFe.csproj -c Release -p:PublishProfile=WinX64 -o artifacts/002-B/R03/win-x64
Get-ChildItem -Force artifacts/002-B/R03/win-x64
Get-FileHash artifacts/002-B/R03/win-x64/CCP.EditorNFe.exe -Algorithm SHA256
```

Saída 0. Único arquivo `artifacts/002-B/R03/win-x64/CCP.EditorNFe.exe` com **140.633.124 bytes**, SHA-256 `016B97338EB757C07FFE4D92535856913F2A250AB0E4DD99248443DD6266C8E9`. Mesmo tamanho da R02 e hash distinto. Cópia exclusiva conferida por tamanho e hash, removida sem execução, ausência e hash da publicação reconferidos. Sem anexos binários.

Manifestos pelo método da R02, calculados sobre os bytes locais.

- 17 arquivos de fontes, `DB724157C77B8EC262BAB8D6F4DCADE7AE7C68953B41D8A91A7AF616E754C06F`.
- 9 arquivos de testes, `076736A9EF20494A9BFDFFB225EB3EB65D2C2A71547A37D399FFE0ABF14C4074`.

**Inspeção estática.** Cabeçalho PE AMD64. Perfil WinX64 autocontido preservado. Localizados no EXE os bytes de runtimeconfig com Microsoft.NETCore.App e Microsoft.WindowsDesktop.App 10.0.16, System.Private.CoreLib e as cinco bibliotecas nativas listadas na R02. O assembly da aplicação de 601.600 bytes coincide integralmente no deslocamento 10.260.480 e tem SHA-256 `33A49AC8EDB79FB7B7860CFFFCC8461E8DE256FF95FB5989BF8E4B6B04530454`. A consulta por PEReader encontrou o leitor InitialIni. Não encontrou tipos do executor ou referências diretas a System.Net, Registry ou Process no assembly da aplicação. Os imports nativos inspecionados dizem respeito a consultas de arquivo, volumes, token e permissões. A inspeção não cobre chamadas indiretas do framework.

A busca pela sequência completa da DLL avulsa coreclr.dll não encontrou cópia literal. O prefixo de 10.258.944 bytes comparado a singlefilehost.exe difere em quatro bytes. A conferência de empacotamento não comprova a execução sem runtime prévio. Não se abriu o EXE nos caminhos operacionais da estação. Extração efetiva, abertura, operação offline, saída normal, resíduos e homologação independente da R03 estão pendentes.
