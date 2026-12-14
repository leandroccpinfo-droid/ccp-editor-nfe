# Publicação local e portabilidade — 001-G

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

## Roteiro para repetir o teste independente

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

Estado: PENDENTE DE CONFIRMAÇÃO.

A aprovação independente da etapa 001-G refere-se exclusivamente ao executável identificado pelo hash registrado naquela etapa.

Para a publicação 002-A, deverão ser confirmados:

- Distribuição contendo somente o executável.
- Integridade da cópia pelo SHA-256.
- Execução offline como usuário comum.
- Execução sem Desktop Runtime .NET 10 previamente instalado.
- Exibição correta do ícone no Explorer, janela WPF, barra de tarefas e Alt+Tab.
- Regressão funcional do protótipo.
- Encerramento normal.
- Comportamento dos arquivos auxiliares e da extração do runtime.
- Identificação do ambiente Windows efetivamente testado.

Utilizar o roteiro de validação independente da etapa 001-G, adaptando o caminho e o hash do executável.

Não generalizar os resultados para versões do Windows ainda não testadas.

## Limitações

O relatório original de execução do Codex não foi disponibilizado devido à interrupção por limite de utilização. As evidências desta etapa foram recuperadas por inspeção das alterações locais, conferência dos arquivos, compilação manual e aprovação dos testes pelo responsável técnico.

Nenhum executável foi versionado ou disponibilizado em release público.

O encerramento da etapa 002-A permanece condicionado ao atendimento dos critérios de aceitação da Issue #8.
