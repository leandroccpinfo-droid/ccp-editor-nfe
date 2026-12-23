# 002-B — Registro de aceite, testes e homologação

**Continuação em 23/12/2026.** Consultar a [matriz de execução R03](TESTES_002_B_R03.md) para os resultados mais recentes. As rodadas anteriores mantêm seus resultados originais.

[Issue #11](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/11) · [Checkpoint](CHECKPOINTS.md) · [Publicação](PORTABILIDADE.md)

**Em homologação — [matriz e roteiro R02](TESTES_002_B_R02.md).** Os resultados de 21/12 abaixo permanecem históricos; ver também [homologação R01](#homologação-r01).

**Registro original: implementada, em revisão e aguardando homologação independente.** Baseline `abc485a41391fa2203c6e6cdad0821f9b4a8ce4c`. Decisões DT-01 a DT-09 aprovadas pelo responsável técnico. Sem operação fiscal real.

## Execução local de 21/12/2026

Windows 11 Pro 26H2, 26300.10251, x64, token não elevado, SDK 10.0.405. Resultado consolidado da execução final: **83 verificações automatizadas, zero falhas** (63 principais + 20 complementares). TF-05 e TF-09 foram verificados separadamente na publicação. **72 casos: 65 aprovados localmente, sete pendentes. 56 critérios: 48 com evidência local suficiente no escopo indicado e oito pendentes.** Aprovação local não é homologação independente.

```powershell
dotnet --version
dotnet restore CCP.EditorNFe.slnx
dotnet build CCP.EditorNFe.slnx -c Release --no-restore
dotnet run --project tests/CCP.EditorNFe.Tests -c Release --no-build
dotnet publish src/CCP.EditorNFe/CCP.EditorNFe.csproj -c Release -p:PublishProfile=WinX64 -o artifacts/002-B/win-x64
Get-ChildItem -Force artifacts/002-B/win-x64
Get-FileHash artifacts/002-B/win-x64/CCP.EditorNFe.exe -Algorithm SHA256
```

Usar destino vazio e exclusivo para nova publicação; não sobrescrever esta evidência. Restore e build concluídos, zero erros e zero avisos. O [executor](../tests/CCP.EditorNFe.Tests/Program.cs) imprime o ID e o resultado de cada verificação e retorna falha em caso de erro. Não usa adaptador de dotnet test. Os IDs das tabelas são as chaves de consulta no código e na saída. Não somar execuções intermediárias.

- **R** — [regras](../tests/CCP.EditorNFe.Tests/OperationalTests.cs) e [ambiente sintético](../tests/CCP.EditorNFe.Tests/SyntheticEnvironment.cs). Sem sondagem de instalações reais.
- **W** — [automação WPF](../tests/CCP.EditorNFe.Tests/WindowTests.cs), incluindo eventos diretos, fluxo modal e nova janela em processo separado do executor. Não mede aparência visual humana.
- **N** — [Windows real em pasta temporária exclusiva](../tests/CCP.EditorNFe.Tests/WindowsTests.cs). O executor prepara e remove os dados sintéticos. Apenas o executor lê conteúdo para comparar hashes. A junção local é criada pelo Windows PowerShell no teste; não é dependência da aplicação.
- **P** — [publicação e conferência local](PORTABILIDADE.md). TF-09 cobre a remoção da cópia íntegra, não a limpeza pós-execução do runtime.
- **H** — reservado à homologação independente. Sem responsável de execução ou data preenchidos antecipadamente. Classificações possíveis: APROVADO, REPROVADO, PENDENTE, BLOQUEADO e NÃO APLICÁVEL (justificar).

Saída exclusiva: `artifacts/002-B/win-x64/CCP.EditorNFe.exe` · 140.624.932 bytes · SHA-256 `5615C2B34A801905D9B610C7B0D4F46F776A6FA6C12D63374B76DD9002B2D472`.

## Critérios e rastreabilidade individual

| Critério | Requisito completo | Casos relacionados | Evidência local |
| --- | --- | --- | --- |
| CA-01 | Ler o CCPinfo.ini sem modificá-lo. | TA-01 TA-02 TA-03 TE-01 | APROVADO |
| CA-02 | Identificar e normalizar a loja para dois dígitos. | TA-01 TA-02 TA-03 TA-08 | APROVADO |
| CA-03 | Identificar exclusivamente diretórios válidos de 01 a 99. | TA-09 TA-10 TA-12 | APROVADO |
| CA-04 | Selecionar automaticamente a loja do INI quando existir diretório correspondente. | TA-01 TA-02 TA-03 TA-11 | APROVADO |
| CA-05 | Permitir alteração manual somente entre lojas encontradas. | TA-09 TA-10 TA-13 TD-03 | APROVADO |
| CA-06 | Avisar e exigir seleção manual quando a identificação falhar. | TA-04 TA-05 TA-06 TA-07 TA-08 | APROVADO |
| CA-07 | Avisar sobre divergência entre INI e diretórios encontrados. | TA-11 TA-12 | APROVADO |
| CA-08 | Manter aplicação aberta e bloquear depuração na ausência de lojas. | TA-12 | APROVADO |
| CA-09 | Resolver automaticamente a pasta XML padrão. | TB-01 TB-02 | APROVADO |
| CA-10 | Permitir personalização manual do caminho XML. | TB-03 TB-04 TD-04 | APROVADO |
| CA-11 | Restaurar o caminho XML padrão ao trocar de loja. | TB-05 | APROVADO |
| CA-12 | Permitir restauração manual do caminho XML padrão. | TB-06 | APROVADO |
| CA-13 | Utilizar exclusivamente C:\TEMPOR\DEBUG.txt. | TB-07 TB-09 | APROVADO |
| CA-14 | Impedir alteração manual do caminho do arquivo de controle. | TB-08 | APROVADO |
| CA-15 | Validar o diretório ACBr da loja. | TC-01 TC-02 | APROVADO |
| CA-16 | Validar a pasta XML operacional. | TB-04 TC-01 TC-03 | APROVADO |
| CA-17 | Validar o diretório TEMPOR. | TC-01 TC-04 | APROVADO |
| CA-18 | Não criar diretórios inexistentes. | TE-06 TA-12 | APROVADO |
| CA-19 | Validar permissões passivamente, sem arquivos de teste. | TC-05 TC-06 TE-07 TE-08 N01 N02 | APROVADO |
| CA-20 | Bloquear depuração diante de permissões insuficientes. | TC-05 TC-06 | APROVADO |
| CA-21 | Bloquear depuração diante de DEBUG.txt preexistente. | TC-07 TC-08 | APROVADO |
| CA-22 | Validar na inicialização, após aplicação e antes da depuração. | TD-01 TC-15 TC-16 | APROVADO |
| CA-23 | Disponibilizar revalidação manual completa. | TC-11 TC-12 | APROVADO |
| CA-24 | Preservar configurações durante a revalidação. | TC-02 TC-13 TC-14 | APROVADO |
| CA-25 | Apresentar todas as inconsistências e verificações inconclusivas. | TC-08 TC-09 TC-10 TD-12 | APROVADO |
| CA-26 | Apresentar resumo operacional na janela principal. | TD-01 TD-12 | APROVADO |
| CA-27 | Disponibilizar janela separada de configurações. | TD-02 | APROVADO |
| CA-28 | Apresentar loja e caminho XML operacional. | TD-01 TD-02 TD-03 TD-04 | APROVADO |
| CA-29 | Disponibilizar Aplicar e Cancelar. | TD-03 TD-04 TD-05 TD-06 TD-07 | APROVADO |
| CA-30 | Descartar alterações provisórias ao cancelar. | TD-05 TD-06 TD-07 | APROVADO |
| CA-31 | Revalidar após aplicar configurações. | TC-16 TD-03 TD-04 | APROVADO |
| CA-32 | Bloquear configurações durante sessão ativa. | TD-08 TD-09 | APROVADO |
| CA-33 | Manter configurações exclusivamente em memória. | TD-11 TE-10 | APROVADO |
| CA-34 | Executar nova identificação a cada abertura. | TD-10 TD-11 | APROVADO |
| CS-01 | Não modificar CCPinfo.ini. | TE-01 | APROVADO |
| CS-02 | Não criar DEBUG.txt. | TE-02 | APROVADO |
| CS-03 | Não excluir DEBUG.txt. | TE-03 | APROVADO |
| CS-04 | Não sobrescrever DEBUG.txt. | TE-03 TE-04 | APROVADO |
| CS-05 | Não assumir propriedade de DEBUG.txt existente. | TE-05 | APROVADO |
| CS-06 | Não criar diretórios operacionais. | TE-06 | APROVADO |
| CS-07 | Não criar arquivos temporários para testar permissões. | TE-07 | APROVADO |
| CS-08 | Não modificar permissões do Windows. | TE-08 | APROVADO |
| CS-09 | Não exigir elevação administrativa para funcionamento normal. | TE-09 TF-04 | PENDENTE |
| CS-10 | Não persistir configurações operacionais. | TE-10 TD-11 | APROVADO |
| CS-11 | Não realizar comunicação externa pela aplicação. | TE-11 S07 S08 S14 | PENDENTE |
| CS-12 | Não manipular XML fiscal real. | TE-12 | APROVADO |
| CR-01 | Preservar os sete estados homologados. | TF-01 | APROVADO |
| CR-02 | Preservar as cinco abas existentes. | TF-02 | APROVADO |
| CR-03 | Preservar comportamentos funcionais e visuais aprovados. | TF-03 TF-10 W01 | PENDENTE |
| CR-04 | Preservar execução com usuário comum. | TF-04 TE-09 | PENDENTE |
| CR-05 | Preservar publicação autocontida em executável único. | TF-05 | APROVADO |
| CR-06 | Preservar compatibilidade Windows x64. | TF-06 | PENDENTE |
| CR-07 | Preservar funcionamento offline. | TF-07 TE-11 | PENDENTE |
| CR-08 | Não introduzir dependências externas de instalação. | TF-05 TF-08 | PENDENTE |
| CR-09 | Preservar remoção manual do executável. | TF-09 | APROVADO |
| CR-10 | Reexecutar testes de regressão aplicáveis. | TF-10 | PENDENTE |

## Casos principais

### Grupo A — Identificação e seleção de lojas

| ID | Descrição | Esperado | Obtido / observação | Situação | Evidência | Responsável | Data |
| --- | --- | --- | --- | --- | --- | --- | --- |
| TA-01 | INI com Loja=1 | Identificar 01 | 01 selecionada. | APROVADO | R · TA-01 | Codex | 21/12/2026 |
| TA-02 | INI com Loja=04 | Identificar 04 | 04 selecionada. | APROVADO | R · TA-02 | Codex | 21/12/2026 |
| TA-03 | INI com Loja=99 | Identificar 99 | 99 selecionada. | APROVADO | R · TA-03 | Codex | 21/12/2026 |
| TA-04 | INI inexistente | Avisar e exigir seleção manual | Sem seleção, diagnóstico e bloqueio. | APROVADO | R · TA-04 | Codex | 21/12/2026 |
| TA-05 | INI inacessível | Avisar e exigir seleção manual | Consulta negada simulada; sem seleção. | APROVADO | R · TA-05 | Codex | 21/12/2026 |
| TA-06 | Seção Empresa inexistente | Avisar e exigir seleção manual | Outra seção ignorada; seleção exigida. | APROVADO | R · TA-06 | Codex | 21/12/2026 |
| TA-07 | Chave Loja inexistente | Avisar e exigir seleção manual | Chave ausente diagnosticada. | APROVADO | R · TA-07 | Codex | 21/12/2026 |
| TA-08 | Loja inválida, vazia, texto, 00 ou 100 | Não selecionar automaticamente | Nove entradas inválidas rejeitadas. | APROVADO | R · TA-08 | Codex | 21/12/2026 |
| TA-09 | Múltiplas instalações válidas | Disponibilizar todas | Lista 01, 04 e 99. | APROVADO | R · TA-09 | Codex | 21/12/2026 |
| TA-10 | Diretórios fora do padrão | Ignorar | 00, 1, 100, A1 e 04extra fora da lista. | APROVADO | R · TA-10 | Codex | 21/12/2026 |
| TA-11 | Loja do INI sem diretório | Avisar e exigir seleção manual | 32 ausente; 01 e 04 disponíveis sem troca. | APROVADO | R · TA-11 | Codex | 21/12/2026 |
| TA-12 | Nenhuma instalação | Manter aplicação aberta e bloquear | Janela visível; início indisponível. | APROVADO | W · TA-12 | Codex | 21/12/2026 |
| TA-13 | Seleção manual de outra loja | Atualizar contexto | Indicador da loja atualizado para 04. | APROVADO | W · TA-13 | Codex | 21/12/2026 |

### Grupo B — Caminhos operacionais

| ID | Descrição | Esperado | Obtido / observação | Situação | Evidência | Responsável | Data |
| --- | --- | --- | --- | --- | --- | --- | --- |
| TB-01 | Selecionar loja 01 | Resolver pasta XML da loja 01 | Padrão ACBrMonitorPLUS01 verificado. | APROVADO | R · TB-01 | Codex | 21/12/2026 |
| TB-02 | Selecionar loja 32 | Resolver pasta XML da loja 32 | Padrão ACBrMonitorPLUS32 verificado. | APROVADO | R · TB-02 | Codex | 21/12/2026 |
| TB-03 | Caminho XML personalizado válido | Utilizar caminho informado | Configuração personalizada preservada e válida. | APROVADO | R · TB-03 | Codex | 21/12/2026 |
| TB-04 | Caminho XML inexistente | Identificar impedimento | Pasta ausente bloqueou avanço. | APROVADO | R · TB-04 | Codex | 21/12/2026 |
| TB-05 | Trocar loja após personalização | Restaurar padrão da nova loja | 04 recebeu seu padrão. | APROVADO | W · TB-05 | Codex | 21/12/2026 |
| TB-06 | Restaurar padrão manualmente | Recuperar caminho padrão | Botão restaurou XML da 01. | APROVADO | W · TB-06 | Codex | 21/12/2026 |
| TB-07 | Consultar caminho DEBUG.txt | Apresentar C:\TEMPOR\DEBUG.txt | Texto fixo conferido na tela inicial. | APROVADO | W · TB-07 | Codex | 21/12/2026 |
| TB-08 | Tentar alterar caminho DEBUG.txt | Alteração indisponível | Somente leitura na janela modal e no início. | APROVADO | W · TB-08 | Codex | 21/12/2026 |
| TB-09 | Alternar lojas | Preservar caminho DEBUG.txt | Mesmo controle após troca. | APROVADO | W · TB-09 | Codex | 21/12/2026 |

### Grupo C — Validação do ambiente

| ID | Descrição | Esperado | Obtido / observação | Situação | Evidência | Responsável | Data |
| --- | --- | --- | --- | --- | --- | --- | --- |
| TC-01 | Ambiente válido | Aprovação preliminar | Conjunto completo liberou a simulação. | APROVADO | R · TC-01 | Codex | 21/12/2026 |
| TC-02 | Diretório ACBr removido após seleção | Bloquear | Loja preservada fora da lista; bloqueio. | APROVADO | R · TC-02 | Codex | 21/12/2026 |
| TC-03 | Pasta XML inexistente | Bloquear | Ausência impediu avanço. | APROVADO | R · TC-03 | Codex | 21/12/2026 |
| TC-04 | TEMPOR inexistente | Bloquear | Falha de diretório e controle não verificado. | APROVADO | R · TC-04 | Codex | 21/12/2026 |
| TC-05 | Permissões insuficientes na pasta XML | Bloquear | Negativa simulada bloqueou. | APROVADO | R · TC-05 | Codex | 21/12/2026 |
| TC-06 | Permissões insuficientes em TEMPOR | Bloquear | Negativa simulada bloqueou. | APROVADO | R · TC-06 | Codex | 21/12/2026 |
| TC-07 | DEBUG.txt preexistente | Bloquear e avisar | Controle presente impediu avanço; aviso em TC-15. | APROVADO | R · TC-07 | Codex | 21/12/2026 |
| TC-08 | Impossibilidade de verificar DEBUG.txt | Bloquear preventivamente | Resposta inconclusiva bloqueou; código de acesso negado não equivale a ausência. | APROVADO | R · TC-08 | Codex | 21/12/2026 |
| TC-09 | Múltiplos impedimentos | Diagnóstico completo | Duas falhas e três verificações dependentes inconclusivas. | APROVADO | R · TC-09 | Codex | 21/12/2026 |
| TC-10 | Verificação dependente de diretório inexistente | Classificar como não verificada | Permissões XML não verificadas. | APROVADO | R · TC-10 | Codex | 21/12/2026 |
| TC-11 | Regularização e revalidação | Atualizar diagnóstico | Nova consulta liberou após correção. | APROVADO | R · TC-11 | Codex | 21/12/2026 |
| TC-12 | Adicionar instalação e revalidar | Atualizar lojas disponíveis | 32 entrou na lista. | APROVADO | R · TC-12 | Codex | 21/12/2026 |
| TC-13 | Revalidar caminho personalizado | Preservar configuração | Mesma loja e pasta personalizada. | APROVADO | R · TC-13 | Codex | 21/12/2026 |
| TC-14 | Alterar INI externamente e revalidar | Preservar loja selecionada | INI simulado alterado; uma única leitura e seleção preservada. | APROVADO | R · TC-14 | Codex | 21/12/2026 |
| TC-15 | Alterar ambiente antes da depuração simulada | Detectar e bloquear quando necessário | Controle inserido após validação; tela inicial mantida com aviso. | APROVADO | W · TC-15 | Codex | 21/12/2026 |
| TC-16 | Aplicar configurações | Executar nova validação | Contador de pesquisas passou de uma para duas. | APROVADO | W · TC-16 | Codex | 21/12/2026 |

### Grupo D — Interface e configurações

| ID | Descrição | Esperado | Obtido / observação | Situação | Evidência | Responsável | Data |
| --- | --- | --- | --- | --- | --- | --- | --- |
| TD-01 | Abrir aplicação | Apresentar resumo operacional | Resumo, loja e pasta conferidos. | APROVADO | W · TD-01 | Codex | 21/12/2026 |
| TD-02 | Abrir configurações | Carregar configuração vigente | Modal carregou 01 e seu caminho, sem loja digitável. | APROVADO | W · TD-02 | Codex | 21/12/2026 |
| TD-03 | Alterar loja e aplicar | Atualizar configuração | Loja 04 aplicada e início disponível. | APROVADO | W · TD-03 | Codex | 21/12/2026 |
| TD-04 | Alterar caminho e aplicar | Atualizar configuração | Caminho personalizado exibido no início. | APROVADO | W · TD-04 | Codex | 21/12/2026 |
| TD-05 | Alterar loja e cancelar | Preservar configuração anterior | 01 mantida, sem reconsulta. | APROVADO | W · TD-05 | Codex | 21/12/2026 |
| TD-06 | Alterar caminho e cancelar | Preservar configuração anterior | Caminho padrão mantido. | APROVADO | W · TD-06 | Codex | 21/12/2026 |
| TD-07 | Fechar configurações pelo X | Descartar alterações | Fechamento WPF por SystemCommands.CloseWindow, sem confirmação; seleção anterior mantida. | APROVADO | W · TD-07 | Codex | 21/12/2026 |
| TD-08 | Sessão simulada ativa | Bloquear configurações | Botão indisponível e evento direto não abriu modal. | APROVADO | W · TD-08 | Codex | 21/12/2026 |
| TD-09 | Encerrar sessão simulada | Restabelecer acesso | Acesso restaurado após cancelar espera e após nova simulação. | APROVADO | W · TD-09 | Codex | 21/12/2026 |
| TD-10 | Encerrar e reabrir aplicação | Nova identificação inicial | Segundo processo WPF do executor releu o INI sintético e selecionou 04. | APROVADO | W · TD-10 | Codex | 21/12/2026 |
| TD-11 | Reiniciar após personalização | Não recuperar personalização | Segundo processo usou o padrão da 04, não a personalização. | APROVADO | W · TD-11 | Codex | 21/12/2026 |
| TD-12 | Inspecionar diagnóstico | Apresentar estados e motivos | Área expandida com três classificações e causa. | APROVADO | W · TD-12 | Codex | 21/12/2026 |

### Grupo E — Segurança operacional

| ID | Descrição | Esperado | Obtido / observação | Situação | Evidência | Responsável | Data |
| --- | --- | --- | --- | --- | --- | --- | --- |
| TE-01 | Integridade do INI | Inalterado | Loja 04 lida do INI temporário, inventário e SHA-256 preservados. | APROVADO | N · TE-01 | Codex | 21/12/2026 |
| TE-02 | Ambiente sem DEBUG.txt | Nenhum arquivo criado | Ausência confirmada e nome continuou ausente. | APROVADO | N · TE-02 | Codex | 21/12/2026 |
| TE-03 | DEBUG.txt sintético preexistente | Preservado | Consulta bloqueante, arquivo continuou presente. | APROVADO | N · TE-03 | Codex | 21/12/2026 |
| TE-04 | Conteúdo do DEBUG.txt | Inalterado | SHA-256 preservado antes/depois pelo executor. | APROVADO | N · TE-04 | Codex | 21/12/2026 |
| TE-05 | Propriedade do DEBUG.txt | Nenhuma apropriação | Mesmo proprietário; aplicação não assume sessão. | APROVADO | N · TE-05 | Codex | 21/12/2026 |
| TE-06 | Diretórios inexistentes | Nenhuma criação | Pasta ausente continuou ausente após consulta. | APROVADO | N · TE-06 | Codex | 21/12/2026 |
| TE-07 | Validação passiva | Nenhum arquivo de teste criado pela aplicação | Inventário e hashes preservados; inspeção das APIs de consulta. | APROVADO | N · TE-07 | Codex | 21/12/2026 |
| TE-08 | ACLs do Windows | Inalteradas pela aplicação | Descritor binário do diretório idêntico. | APROVADO | N · TE-08 | Codex | 21/12/2026 |
| TE-09 | Usuário comum | Nenhuma elevação | Token efetivo fora do papel de administrador. | APROVADO | N · TE-09 | Codex | 21/12/2026 |
| TE-10 | Encerramento | Nenhuma configuração persistida | Novo processo de teste com estado inicial e nenhuma rotina de persistência na aplicação. | APROVADO | W · TE-10 | Codex | 21/12/2026 |
| TE-11 | Execução sem internet | Funcionamento offline, sem comunicação externa | Sem ensaio de rede isolada; S07, S08 e S14 cobrem rejeições. | PENDENTE | H | A designar | — |
| TE-12 | XML sintético na pasta | Nenhuma manipulação | Após a consulta, inventário de arquivos e hashes SHA-256 idênticos aos iniciais. | APROVADO | N · TE-12 | Codex | 21/12/2026 |

### Grupo F — Regressão e portabilidade

| ID | Descrição | Esperado | Obtido / observação | Situação | Evidência | Responsável | Data |
| --- | --- | --- | --- | --- | --- | --- | --- |
| TF-01 | Sete estados | Preservados | Início, modal, espera, editor, revisão, conclusão e erro percorridos. | APROVADO | W · TF-01 | Codex | 21/12/2026 |
| TF-02 | Cinco abas | Preservadas | Cinco títulos e seleção de todas as abas verificados. | APROVADO | W · TF-02 | Codex | 21/12/2026 |
| TF-03 | Funcionalidades 002-A | Sem regressões | W01 e S12 executados; inspeção visual do Explorer, janela, barra e Alt+Tab pendente. | PENDENTE | H | A designar | — |
| TF-04 | Usuário comum | Funcionamento normal | Token local não elevado; execução do EXE no ambiente independente pendente. | PENDENTE | H | A designar | — |
| TF-05 | Publicação single-file | Executável autocontido | Perfil autocontido e inventário da saída conferidos. | APROVADO | P · TF-05 | Codex | 21/12/2026 |
| TF-06 | Windows x64 | Funcionamento normal | Execução do conjunto de testes em Windows x64; EXE no ambiente corporativo pendente. | PENDENTE | H | A designar | — |
| TF-07 | Execução offline | Funcionamento normal | Sem ensaio offline independente. | PENDENTE | H | A designar | — |
| TF-08 | Máquina sem runtime .NET instalado | Funcionamento normal | Máquina de desenvolvimento com SDK; falta ambiente independente. | PENDENTE | H | A designar | — |
| TF-09 | Remoção manual | Procedimento preservado | Cópia isolada removida por comando explícito no PowerShell após conferência do hash, sem alterar a publicação. | APROVADO | P · TF-09 | Codex | 21/12/2026 |
| TF-10 | Roteiros anteriores aplicáveis | Testes aprovados | Regressão WPF automatizada parcial; roteiro humano e portabilidade pendentes. | PENDENTE | H | A designar | — |

## Subcenários complementares (fora da contagem de 72)

| ID | Vínculo | Verificação | Esperado | Obtido / observação | Situação | Evidência | Responsável | Data |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| S01 | TA-08 | Duplicidade e espaços | Recusar divergência e aceitar equivalência | 01 e 04 recusados juntos; 1 e 01 equivalentes. | APROVADO | R | Codex | 21/12/2026 |
| S02 | TB-05 | Trocar e voltar | Descartar personalização | Padrão restaurado nas duas direções. | APROVADO | W | Codex | 21/12/2026 |
| S03 | TC-02 | Remoção durante modal | Bloquear sem troca | Seleção vigente mantida com bloqueio. | APROVADO | W | Codex | 21/12/2026 |
| S04 | TC-12 | Revalidar sem seleção | Não escolher por conta própria | Seleção continuou vazia. | APROVADO | R | Codex | 21/12/2026 |
| S05 | TC-05 | Permissão inconclusiva | Bloquear | Não liberou o avanço. | APROVADO | R | Codex | 21/12/2026 |
| S06 | TC-07 | Diretório denominado DEBUG.txt | Bloquear | Diretório real temporário recusado. | APROVADO | N | Codex | 21/12/2026 |
| S07 | TB-04 | UNC, dispositivo, relativo e inválido | Rejeitar antes de consultar unidade | Onze entradas recusadas, zero chamadas ao resolvedor de unidade. | APROVADO | R | Codex | 21/12/2026 |
| S08 | TB-04 | Rede mapeada e redirecionador | Não construir destino remoto | Quatro respostas de mapeamento simuladas rejeitadas; disco local aceito. | APROVADO | R | Codex | 21/12/2026 |
| S09 | TC-15 | Tentar novamente após falha | Revalidar e bloquear | Permaneceu no erro; só avançou após regularização. | APROVADO | W | Codex | 21/12/2026 |
| S10 | TC-15 | Duplo acionamento | Uma consulta por vez | Uma pesquisa para dois eventos. | APROVADO | W | Codex | 21/12/2026 |
| S11 | TD-08 | Acesso direto nos estados restritos | Não abrir janela | Cinco estados sem acesso visual ou lógico. | APROVADO | W | Codex | 21/12/2026 |
| S12 | TF-10 | Rascunhos por produto | Preservar e impedir revisão prematura | Rascunho recuperado e revisão negada antes de salvar. | APROVADO | W | Codex | 21/12/2026 |
| S13 | TA-04 | INI inválido regularizado manualmente | Permitir contexto válido | Ausência do INI deixou de bloquear após seleção válida. | APROVADO | R | Codex | 21/12/2026 |
| S14 | TE-11 | Rejeição sem consulta remota | Não abrir destino recusado | Adaptador recusou entradas inválidas antes da abertura NT; zero eventos de rede gerenciados. | APROVADO | R | Codex | 21/12/2026 |
| S15 | TC-12 | Adicionar loja sem seleção na janela | Preservar ausência de seleção | Nenhuma seleção automática após revalidar. | APROVADO | W | Codex | 21/12/2026 |
| N01 | TC-01 | AccessCheck real no diretório isolado | Conceder 0x80 e 0x83 | Ambas as máscaras concedidas. | APROVADO | N | Codex | 21/12/2026 |
| N02 | TC-05 | AccessCheck real com DACL vazia em memória | Distinguir negativa | Negativa classificada como falha, sem instalar ACL. | APROVADO | N | Codex | 21/12/2026 |
| N03 | TC-08 | Pai inexistente | Não declarar controle ausente | Consulta nativa inconclusiva. | APROVADO | N | Codex | 21/12/2026 |
| N04 | TB-04 | Junção real local, final e intermediária | Bloquear os dois caminhos | Windows informou redirecionamento nos dois casos. | APROVADO | N | Codex | 21/12/2026 |
| W01 | TF-03 | Edição, revisão e dimensões mínimas | Conservar original e ícone | Um item alterado, escape XML, original intacto, ícone carregado em 640 × 460. | APROVADO | W | Codex | 21/12/2026 |

## Revisão complementar de TE-12 — 21/12/2026

No teste anterior, a comparação de integridade precedia a consulta. Na reexecução, o [teste nativo](../tests/CCP.EditorNFe.Tests/WindowsTests.cs) consultou o caminho do XML sintético como diretório e só então refez o inventário de arquivos e os hashes SHA-256. A consulta recusou o arquivo como diretório, conforme esperado. Nomes e hashes coincidiram com o registro inicial. Essa comparação não monitora acessos ou alterações transitórias.

Codex · SDK 10.0.405 · `dotnet build CCP.EditorNFe.slnx -c Release` (0 erros, 0 avisos) e `dotnet run --project tests/CCP.EditorNFe.Tests -c Release --no-build` (83/83, incluindo TE-12, N01 e N02). Reexecução dos mesmos 63 casos principais e 20 complementares, sem nova publicação ou homologação. TF-05 e TF-09 mantêm a evidência anterior.

## Limitações e pendências

- Os ensaios de integração consultaram o Windows sem modificar ACLs. A concessão foi real no diretório temporário; a negativa usou AccessCheck real sobre descritor somente em memória. TC-05 e TC-06 são simulações da decisão de bloqueio. Não houve negativa instalada em diretório real nem prova de escrita futura.
- Rejeição léxica antes de consultar volumes, mapeamentos simulados e junção local real. Zero eventos gerenciados de DNS, sockets e HTTP observados nas entradas rejeitadas. Isso não equivale a captura de pacotes, auditoria global ou homologação offline. Nenhum destino remoto foi usado para teste.
- TE-07 e TE-12 combinam inspeção do código consultivo com inventário e hashes antes/depois; não houve auditoria de todo o disco. TE-10 combina inspeção e estado novo em outro processo, não monitoramento de todo o Registro.
- Durante a preparação do executor foram corrigidos a ordem de remoção da junção temporária, a resolução do ícone pelo assembly da aplicação, o contexto do Dispatcher e a atualização do layout das abas. Os resultados registrados correspondem à execução consolidada posterior.
- O executável publicado não foi executado nos caminhos reais da estação. O executor WPF usa o código da aplicação com consultas sintéticas. Não se conclui portabilidade pela compilação, pelo EXE único ou pelos ensaios históricos.
- A pasta de trabalho comum não constitui homologação da aplicação em rede. Não se testaram comunicação com ACBr, sessão real, backup ou XML fiscal.

## Homologação independente — formulário histórico da implementação inicial

Usar máquina independente com ISO corporativa CCP, Windows 10 Enterprise LTSC 2021 21H2 x64 (build histórica 19044.7943; registrar a efetiva), usuário comum, offline e sem runtime prévio. Conferir a cópia pelo SHA-256, o inventário da imagem e os arquivos auxiliares. Não remover runtimes da estação nem alterar ACLs para testes. Preparar somente massas sintéticas em laboratório, sem instalações de clientes. Verificar abertura bloqueada sem lojas e fluxo completo em ambiente sintético válido. Conferir as cinco abas, sete estados, ícone e fechamento pelo X. Repetir os roteiros aplicáveis de 001-F, 001-G e 002-A adaptando o pré-requisito de ambiente. Registrar código de saída, extração das DLLs e remoção manual sem apagar caches compartilhados.

Ambiente efetivo: ______ · Inventário de runtimes: ______ · Rede: ______ · Hash conferido: ______ · Evidência da extração: ______

| Caso | Situação | Resultado obtido / observações | Evidência | Responsável | Data |
| --- | --- | --- | --- | --- | --- |
| TE-11 | PENDENTE | — | — | — | — |
| TF-03 | PENDENTE | — | — | — | — |
| TF-04 | PENDENTE | — | — | — | — |
| TF-06 | PENDENTE | — | — | — | — |
| TF-07 | PENDENTE | — | — | — | — |
| TF-08 | PENDENTE | — | — | — | — |
| TF-10 | PENDENTE | — | — | — | — |

Adicionar linhas por ID para repetições, inclusive confirmação humana de TD-07, TF-01, TF-02, TF-05 e TF-09. Não substituir as evidências locais. Parecer independente: ______ · Revisão técnica: ______

## Homologação R01

**21–22/12/2026 — rodada encerrada com pendências.** Síntese do checkpoint fornecido pelo responsável, não auditoria independente da estação. Evidências vinculadas ao EXE de 140.624.932 bytes da [publicação original](PORTABILIDADE.md). A correção de TE-12 em 3b8507c não gerou outro EXE. Não recalcular os totais de 21/12 a partir dos checklists humanos.

| Bloco | Evidência informada e limite |
| --- | --- |
| HI-01 | Tamanho e SHA-256 conferidos. |
| HI-02 | Parcial: estação de desenvolvimento x64, identificação divergente do Windows; não comprova a ISO CCP. |
| HI-03 | Offline e comunicação adiados. |
| HI-04 | Parcial. Quatro lojas encontradas. HI-04.2/.3 sem identificação automática (.3: 8/10). ARQ constatada como Junction local da TROCA-ARQ: HI-04-OC01. Seleção manual 10/10; troca e personalização 24/24; restauração 8/8; revalidação 10/10; caminho ausente e recuperação 10/10 cada, sem inspeção separada de criação. DEBUG preexistente, permissões e mudanças externas ficaram pendentes na verificação humana. |
| HI-05 | 87/87 funcionais e visuais: Cancelar, X, início, bloqueio, estados, abas, retorno e ícones. |
| HI-06 | Com ressalvas: descarte e nova seleção 14/14 e 12/12. Em ciclo controlado, INI íntegro e controle ausente nas consultas. Sem prova retroativa, de gravações transitórias ou do Registro. |
| HI-07 | Parcial: 5/10 históricos aprovados, 1 parcial e 4 pendentes ou adiados na consolidação inicial; TF-10 não encerrado. |
| HI-08 | 19/19 no escopo: cópia 4/4, execução 10/10 e remoção 5/5. Evento posterior à conferência sem execução registrada em 21/12. Sem comprovação em outra máquina. |

A recusa da Junction era coerente com a DT-03 original, mas impedia identificar a loja no cenário informado. O responsável aprovou a exceção restrita e as [seis decisões R02](ARCHITECTURE.md). A [matriz R02](TESTES_002_B_R02.md) mantém o roteiro oficial e separa os resultados técnicos da futura homologação. Não publicar INI, destinos identificáveis, dados de clientes ou logs brutos.
