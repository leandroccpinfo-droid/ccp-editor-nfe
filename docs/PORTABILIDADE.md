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

## Evidências de 14/12/2026

| Verificação | Resultado |
| --- | --- |
| Host testado | Windows 11 Pro, versão informada 26H2, build 26300.10251, x64; SDK 10.0.405 e Microsoft.WindowsDesktop.App 10.0.16 já instalados |
| Distribuição | Somente CCP.EditorNFe.exe; 139.789.348 bytes, sem PDB ou DLL ao lado |
| SHA-256 da publicação e da cópia | `0AE8412A14354500527D64A4777ED50D709DC950BA3FA758138E3849DB9BB87B` |
| Execução isolada | Somente o EXE foi copiado para uma pasta temporária vazia, usada também como diretório de trabalho. A automação no Windows confirmou abertura, navegação ao editor, edição de descrição sintética, comparação de valores, conclusão simulada e fechamento normal (código 0). |
| Extração | DOTNET_BUNDLE_EXTRACT_BASE_DIR apontou apenas no processo testado para uma segunda pasta temporária nova. Após encerrar, a pasta da aplicação continha somente o EXE; na pasta de extração ficaram cinco DLLs (8.215.912 bytes): D3DCompiler_47_cor3, PenImc_cor3, PresentationNative_cor3, vcruntime140_cor3 e wpfgfx_cor3. Nenhum cache compartilhado foi apagado. |

Arquivo único **para copiar** não significa ausência de escrita em disco: a execução requer um destino gravável para extração. A conferência se limitou à pasta do EXE e à extração dedicada, não a todo o disco. O hash identifica esta publicação específica. O teste não comprova compatibilidade de outras versões de Windows, execução offline ou independência do runtime instalado.

## Teste humano independente — pendente

1. Usar uma VM ou máquina de laboratório Windows x64 compatível com a [matriz oficial do .NET 10](https://github.com/dotnet/core/blob/main/release-notes/10.0/supported-os.md), sem SDK nem runtime Desktop .NET 10 previamente instalados. Registrar edição, versão, build e arquitetura. Confirmar pelo inventário da imagem e, se houver host dotnet, por `dotnet --list-runtimes`; ausência do comando no PATH, sozinha, não é prova. Não desinstalar componentes da estação de trabalho.
2. Copiar somente o EXE para uma pasta vazia e conferir tamanho e SHA-256. Usar uma VM já isolada da rede ou desconectar **somente a rede virtual de teste** antes da primeira execução. Não alterar a rede da estação nem usar ambiente de cliente.
3. Com usuário comum, abrir o EXE a partir da pasta da cópia (PowerShell: `$app = Start-Process .\CCP.EditorNFe.exe -PassThru`). Para medir a extração separadamente, definir DOTNET_BUNDLE_EXTRACT_BASE_DIR no shell de teste para uma pasta nova e gravável antes de iniciar. Registrar eventual pedido de instalação ou erro de permissão.
4. Simular depuração e chegada do XML; editar a descrição de um produto, salvar na sessão e conferir original e novo valor na revisão. Concluir a simulação e fechar a janela. Conferir `$app.WaitForExit(); $app.ExitCode` e o conteúdo das duas pastas após encerrar.
5. Registrar no PR o hash, ambiente sem runtime prévio, condição de rede, resultado de cada passo, código de saída e arquivos extraídos, sem caminhos pessoais ou logs brutos. Remover manualmente a cópia de teste, sem apagar cache compartilhado. Se houver falha, registrar o ponto da falha e manter a pendência.

Não foi disponibilizado um segundo Windows limpo e isolado para esta execução. A rede da estação não foi alterada.
