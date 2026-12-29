# CKP-001 — Estado das etapas

| Etapa | Descrição | Estado |
| --- | --- | --- |
| 001-A | Validação do SDK .NET 10.0.405 | CONCLUÍDA |
| 001-B | Criação do repositório | CONCLUÍDA |
| 001-C | Clonagem no VS Code | CONCLUÍDA |
| 001-D | Documentação inicial | CONCLUÍDA |
| 001-E | Criação da solução C#/WPF | CONCLUÍDA |
| 001-F | Desenvolvimento da interface inicial | CONCLUÍDA |
| 001-G | Compilação e teste de portabilidade | CONCLUÍDA |

A–C refletem o estado informado no início do checkpoint. D abrange apenas documentação e governança, na branch `feature/001-d-documentacao-inicial`.

## Encerramento da etapa 001-D — 14/12/2026

- Revisão documental aprovada: dez arquivos revisados, dos quais nove foram criados e um foi modificado na etapa 001-D.
- Links internos verificados; nenhum espaço indevido no final das linhas.
- `git diff --check` retornou código de saída 0.
- A verificação das regras do Git ignorou o nome de exemplo `exemplo.XML` e não bloqueou `Tela.xaml`.

A aprovação se limita à documentação. A homologação do ACBr, os testes de portabilidade e as validações fiscais e estruturais permanecem pendentes, conforme o [planejamento](ROADMAP.md). Na data desse encerramento, a etapa 001-E ainda aguardava autorização.

## Encerramento da etapa 001-E — 14/12/2026

A [Issue #2](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/2) autorizou a criação da solução. O SDK 10.0.405 gerou o formato `.slnx`; o projeto WPF tem alvo `net10.0-windows`. Restore e build Release concluídos, com zero avisos e zero erros na compilação. No Windows, a automação de interface confirmou o título e o texto de protótipo na janela do executável Release; o processo encerrou normalmente (código 0).

Teste humano confirmado em 14/12/2026, [PR #3 integrado](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/3) e Issue #2 concluída, conforme registrado na [Issue #4](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/4).

## Encerramento da etapa 001-F — 14/12/2026

O protótipo usa somente dados sintéticos em memória. Restore e build Release concluídos, sem erros nem avisos de compilação. A automação no Windows percorreu os sete estados e as cinco abas, alterou uma descrição, verificou a preservação do XML original e redimensionou a janela. A referência utilizada foi a [especificação de interface](UI_UX.md), sem mockups anexados à Issue #4.

O [PR #5](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/5) foi integrado e a [Issue #4](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/4) encerrada após aprovação humana dos 12/12 testes, conforme a [Issue #6](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/6).

## 001-G — Validação de portabilidade — 14/12/2026

Além do teste isolado na máquina de desenvolvimento, o responsável técnico [confirmou a aprovação de 8/8 testes independentes](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/6#issuecomment-7710306573) com o mesmo EXE. O [registro de portabilidade](PORTABILIDADE.md) distingue as medições locais das condições declaradas pelo responsável.

**CKP-001 CONCLUÍDO em 14/12/2026.** O PR #7 foi integrado à branch main e a Issue #6 foi encerrada.

Baseline oficial de encerramento:

`f9a59b58b929b5c4cebe62825a52e9e15a178cf7`

Não houve release público. Integração com o ACBr e validações fiscais e estruturais continuam pendentes.

---

# CKP-002 — Desenvolvimento funcional

**Data de início:** 14/12/2026

**Estado:** EM ANDAMENTO

## Estado das etapas

| Etapa | Descrição | Estado |
| --- | --- | --- |
| 002-A | Incorporação do ícone oficial da CCP | CONCLUÍDA |
| 002-B | Configuração operacional de lojas, caminhos e validação do ambiente | AGUARDANDO HOMOLOGAÇÃO FINAL · [validação na estação](#validação-na-estação-atual) |
| 002-C | Depuração na visualização do AFM-3000 ou SGL-3000 | BLOQUEADA · [preparação da visualização](#preparação-da-visualização-na-002-c) |

Desde a integração do [protocolo REV02](PROTOCOLO_DESENVOLVIMENTO_AUTONOMO.md#vigência) e a autorização do ciclo em 22/12/2026, aplicam-se os [estados de progressão técnica](PROTOCOLO_DESENVOLVIMENTO_AUTONOMO.md#estados-e-progressão-técnica). Os registros anteriores preservam a classificação de cada época.

## 002-A — Incorporação do ícone oficial da CCP

### Governança

- Issue: [#8](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/8).
- Branch: `feature/002-a-icone-oficial`.
- Baseline: `f9a59b58b929b5c4cebe62825a52e9e15a178cf7`.
- Versionamento público do ícone autorizado pelo responsável técnico em 14/12/2026.
- Commit de implementação e documentação inicial: `e439812b3b830928e1e9d462eaa50b0121d34b55`.
- Commit e push realizados em 14/12/2026.
- Pull Request: [#9](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/9).
- Pull Request criado em 14/12/2026, inicialmente em estado Draft.
- Comparação remota confirmada: um commit à frente da main, nenhum commit atrás, oito arquivos alterados, 252 inserções e oito remoções.
- Branch main preservada durante a implementação e homologação.
- Commit de consolidação documental: `8569534aea2c29c33ea4b57db11597cc104951f5`.
- Commit e push da consolidação documental realizados em 17/12/2026.
- Comparação remota final confirmada: dois commits à frente da main, nenhum commit atrás, oito arquivos afetados, 516 inserções e nove remoções.
- Estado Draft removido após aprovação da homologação independente e da consolidação documental.
- Parecer técnico final registrado no Pull Request #9.
- Pull Request #9 integrado à branch main em 18/12/2026, utilizando merge commit e preservando os dois commits da etapa.
- Sincronização da main local e remota confirmada, sem alterações locais pendentes.
- Issue #8 encerrada em 18/12/2026, conforme confirmação do responsável técnico.
- Baseline oficial de integração da etapa 002-A: `909646d67ef4d347032425df90d52011ee2bf1c4`.
- Registro documental pós-merge conduzido na branch `docs/002-a-encerramento`, sem alterações funcionais.

### Implementação

Arquivos envolvidos:

- `src/CCP.EditorNFe/CCP.EditorNFe.csproj`
- `src/CCP.EditorNFe/MainWindow.xaml`
- `src/CCP.EditorNFe/logo-ccp2.ico`

O ícone original foi incorporado ao executável pela propriedade ApplicationIcon e à janela WPF pela propriedade Icon, utilizando um recurso incorporado ao projeto.

Nenhuma alteração funcional, nova dependência ou conversão do arquivo ICO foi necessária.

### Integridade do ícone

SHA-256 do arquivo original e do arquivo incorporado:

`F780CD2102D86F55E3E3D18EAC651EBADB0B4380268B229A5FF1FBFDF803BA27`

Os hashes são idênticos.

### Publicação local

- Executável: `CCP.EditorNFe.exe`.
- Diretório: `artifacts/002-A/win-x64/`.
- Data de geração: 14/12/2026, às 16:13:02.
- Tamanho: 140.583.972 bytes.
- SHA-256:

`5E705AA9F0F2CFE8F7A380A723FA8AE92A1AAD77457DCAF8D4DF400385623C4E`

### Validações realizadas

- Revisão técnica das alterações no projeto e no XAML aprovada.
- Integridade do ICO original confirmada.
- Testes manuais aprovados pelo responsável técnico.
- Exibição do ícone no Windows Explorer e na janela WPF confirmada visualmente.
- Build Release executado manualmente com sucesso em 5,3 segundos.
- Nenhum erro ou aviso reportado na saída da compilação.
- Verificação `git diff --check` sem inconsistências reportadas.

### Continuidade da execução

A implementação foi realizada pelo Codex. Após atingir o limite de utilização, a revisão, a compilação de conferência e a atualização documental passaram a ser conduzidas manualmente pelo responsável técnico, com orientação do ChatGPT.

### Validação independente de portabilidade

Em 15/12/2026, o responsável técnico confirmou a aprovação de 10/10 testes independentes de portabilidade da publicação 002-A.

A homologação foi realizada em outra máquina, utilizando a ISO padrão da CCP, com o conjunto habitual de programas corporativos instalados.

| Propriedade | Resultado |
| --- | --- |
| Sistema operacional | Windows 10 Enterprise LTSC 2021 |
| EditionID | EnterpriseS |
| Versão | 21H2 |
| Build completa | 19044.7943 |
| Arquitetura | x64 |
| Instalação | ISO padrão da CCP |
| Desktop Runtime .NET 10 x64 | Não encontrado no diretório padrão |
| Desktop Runtime .NET 10 x86 | Não encontrado no diretório padrão |
| Testes independentes | 10/10 aprovados |

Foram aprovadas as seguintes verificações:

- Distribuição contendo somente o executável.
- Integridade da cópia pelo SHA-256.
- Execução em ambiente Windows independente.
- Execução offline.
- Execução como usuário comum.
- Ausência de Desktop Runtime .NET 10 previamente instalado.
- Exibição correta do ícone no Explorer, janela WPF, barra de tarefas e Alt+Tab.
- Regressão funcional do protótipo.
- Encerramento normal da aplicação.
- Conferência dos arquivos auxiliares e da extração do runtime.

A identificação do ambiente e a conferência complementar dos diretórios padrão do runtime foram realizadas em 16/12/2026.

O executável homologado corresponde à publicação identificada pelo SHA-256:

`5E705AA9F0F2CFE8F7A380A723FA8AE92A1AAD77457DCAF8D4DF400385623C4E`

As evidências detalhadas, os comandos utilizados e as limitações da validação estão registrados em [PORTABILIDADE.md](PORTABILIDADE.md).

### Decisão confirmada — Padrão corporativo de homologação

Em 16/12/2026, o responsável técnico definiu que as homologações futuras do CCP Editor NF-e serão realizadas exclusivamente em ambientes Windows que utilizem o padrão corporativo da CCP.

O ambiente de referência atualmente identificado é Windows 10 Enterprise LTSC 2021, versão 21H2, build 19044.7943, arquitetura x64, instalado a partir da ISO padrão da CCP.

Não será exigida homologação em outras versões do Windows fora do padrão corporativo.

A decisão não altera o framework de destino, a arquitetura da aplicação ou o perfil de publicação WinX64.

As evidências históricas do CKP-001 permanecem preservadas e vinculadas exclusivamente à publicação validada naquela etapa.

### Resultado técnico da etapa 002-A

**Estado: CONCLUÍDA em 18/12/2026.**

A implementação do ícone oficial, a compilação de conferência, os testes manuais e a homologação independente foram aprovados.

Não foram identificadas pendências técnicas impeditivas nos testes realizados.

O Pull Request #9 foi integrado à branch main e a Issue #8 foi encerrada após aprovação técnica e autorização do responsável técnico.

A integração preservou os commits de implementação e consolidação documental, sem alterações adicionais no código-fonte.

Nenhuma nova compilação, publicação do executável ou repetição dos testes foi necessária para o registro documental pós-merge.

A etapa 002-A não altera os requisitos funcionais, a arquitetura operacional, as regras de segurança ou o perfil de publicação WinX64.

### Limitações

- O relatório original de execução do Codex não foi disponibilizado devido à interrupção por limite de utilização.
- As evidências foram recuperadas por inspeção das alterações locais, conferência dos arquivos, compilação manual e testes aprovados pelo responsável técnico.
- Não houve inspeção remota da máquina de homologação.
- Os resultados de compatibilidade são restritos aos ambientes e às publicações efetivamente testados.
- Nenhum executável foi versionado ou disponibilizado em release público.
- A integração com o ACBr, o processamento de XML real e as validações fiscais e estruturais permanecem fora do escopo desta etapa.

### Encerramento formal — 18/12/2026

Todos os critérios técnicos de aceitação da etapa 002-A foram considerados atendidos pelo responsável técnico.

- Atualização e revisão dos cinco documentos concluídas.
- Commit e push da consolidação documental realizados.
- Estado Draft do Pull Request #9 removido.
- Revisão final do Pull Request aprovada.
- Parecer técnico final registrado no GitHub.
- Merge autorizado e realizado na branch main.
- Sincronização da main local e remota confirmada.
- Encerramento da Issue #8 confirmado pelo responsável técnico.
- Baseline oficial de integração identificada e registrada.

**Baseline oficial de integração da etapa 002-A:**

`909646d67ef4d347032425df90d52011ee2bf1c4`

Esta baseline corresponde ao merge do Pull Request #9 e identifica o estado integrado da implementação homologada.

O registro documental pós-merge não modifica a baseline histórica de integração nem as evidências de homologação do executável.

Nenhum release público foi criado ou autorizado.

### Próximo passo registrado no encerramento da 002-A em 18/12/2026

**Etapa 002-B — Configuração operacional de loja, caminhos e parâmetros.**

Estado: PLANEJADA — NÃO AUTORIZADA.

A implementação da etapa 002-B depende de autorização específica do responsável técnico, definição do escopo, criação de Issue própria e branch de desenvolvimento correspondente.

Nenhuma etapa posterior deverá ser iniciada automaticamente.

O CKP-002 permanece EM ANDAMENTO.

## 002-B — Configuração operacional de lojas, caminhos e validação do ambiente

**21/12/2026 — IMPLEMENTADA, EM REVISÃO. Homologação independente pendente.**

O registro anterior descreve o encerramento de 002-A. Depois desse marco, o responsável técnico aprovou a análise da Fase 1, as decisões [DT-01 a DT-09](ARCHITECTURE.md) e autorizou expressamente a Fase 2 da [Issue #11](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/11).

- Baseline de trabalho: `abc485a41391fa2203c6e6cdad0821f9b4a8ce4c` (registro documental pós-002-A).
- Branch: `feature/002-b-configuracao-operacional`.
- Identificação, escolha em janela modal, caminho XML local e diagnóstico preliminar. Substituída a configuração do controle pelo caminho fixo compartilhado `C:\TEMPOR\DEBUG.txt`.
- Execução sintética preservada: não há geração de controle, comunicação com ACBr nem manipulação de XML fiscal.
- [Matriz da etapa](TESTES_002_B.md): 63 casos principais automatizados e 20 complementares aprovados na execução final. Mais duas verificações de publicação aprovadas; sete casos principais pendentes. O registro não substitui a revisão humana.
- [Publicação local](PORTABILIDADE.md) sem release. Aguardar revisão técnica, homologação independente e autorização específica para integração e encerramento. 002-C a 002-I não iniciadas.

### 22/12/2026 — 002-B em homologação: R01 e R02

- [R01](TESTES_002_B.md#homologação-r01): ocorrência HI-04-OC01 na identificação via Junction da TROCA-ARQ; seleção manual funcional. O responsável aprovou a exceção restrita e as seis decisões da R02.
- [R02 local](TESTES_002_B_R02.md): correção no adaptador e leitor inicial; 103/103 verificações automatizadas no escopo declarado, incluindo J01–J20. [Publicação independente da R01](PORTABILIDADE.md#publicação-r02) a partir de HEAD 3b8507c com alterações locais ainda não commitadas.
- Pendente: revisão técnica da entrega, validação TROCA-ARQ e HR02 em laboratório independente CCP, auditorias e fechamento dos critérios aplicáveis. A Issue #11 está aberta e o PR #12 segue Draft. Não houve integração, release ou início de 002-C.

## Preparação da governança em 22/12/2026

**Estado na preparação inicial** — preparação documental local para revisão. Naquele marco, o protocolo dependia de aprovação humana e integração à `main`. O registro de 18/12 acima conserva a decisão tomada naquela data.

- **Autorização** — worktree isolada, branch `docs/governanca-autonoma`, baseline `abc485a41391fa2203c6e6cdad0821f9b4a8ce4c`. Escopo restrito a AGENTS, README, ROADMAP, CHECKPOINTS, PORTABILIDADE e PROTOCOLO_DESENVOLVIMENTO_AUTONOMO.
- **Limites** — sem commit, push, escrita em Issues ou PRs, merge, release, nova publicação, alteração funcional da R02 ou início de 002-C. Entregar o diff e aguardar decisão humana sobre a integração.
- **Verificação documental** — conferidos os seis arquivos da proposta, a consistência das regras, as referências internas e as âncoras. `git diff --check` passou nos cinco arquivos rastreados. O protocolo é novo e deve acompanhar o diff de revisão. Não houve build, teste funcional ou homologação nesta preparação.
- **Ocorrência histórica** — [divergência da cópia 001-G](PORTABILIDADE.md#divergência-de-integridade-observada-em-22122026). Preservar arquivo e evidências originais.

### Ponto de retomada da 002-B

A [Issue #11](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/11) está aberta e o [PR #12](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/12) permanece Draft. A branch `feature/002-b-configuracao-operacional` está em `3b8507c1fc13610c1379352e4a4e9a6b7c0ea105`. A R02 inclui alterações locais sem commit e não está contida nesse SHA. Os textos sobre controle configurável em REQUIREMENTS e UI_UX refletem a baseline anterior à 002-B. Na [Issue #11](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/11), o controle passou a ser fixo e compartilhado. Essa mudança funcional pertence à 002-B. Ao retomar, consultar as decisões e os testes na árvore da etapa.

O relatório local `docs/TESTES_002_B_R02.md` na árvore da 002-B registra 103 verificações automatizadas sem falhas, 65/72 casos principais aprovados localmente e 48/56 critérios com evidência local. O candidato `artifacts/002-B/R02/win-x64/CCP.EditorNFe.exe` tem 140.633.124 bytes e SHA-256 `AB479F71F6A74FE1BC73E2F856515252E77846A4C6B6BE8FFC58DD64C82D973D`. Esses resultados pertencem à execução anterior.

Continuam pendentes a revisão técnica do diff, HI-04-OC01 em TROCA-ARQ, HR02-01 a HR02-15 em laboratório independente CCP, auditorias de comunicação, persistência e resíduos, TE-11, TF-03, TF-04, TF-06 a TF-08 e TF-10. Não transferir aprovações da R01. Antes de retomar, confirmar autorização, rever `git status --short --branch` nas duas árvores e conciliar as propostas locais de governança sem sobrescrever a R02.

## Revisão final da governança

**Preparação documental em 22/12/2026.** O primeiro diff de 34.374 bytes, SHA-256 `D7EFD6689A2EDBC8C49CA8A40E7CA0CAD8F7B47585AC0033B737E6C31441F3A1`, recebeu parecer favorável condicionado aos ajustes GOV-01 a GOV-04. O arquivo foi preservado e a REV02 foi entregue separadamente. Naquele marco, a aprovação consolidada, a integração à `main` e a autorização efetiva do primeiro ciclo estavam pendentes. A 002-C não foi iniciada.

| Apontamento | Onde conferir a revisão |
| --- | --- |
| GOV-01 | [Estados e progressão técnica](PROTOCOLO_DESENVOLVIMENTO_AUTONOMO.md#estados-e-progressão-técnica), [pendências da R02](#pendências-da-r02) e [homologação independente final](PORTABILIDADE.md#homologação-independente-final). |
| GOV-02 | [Autorização do ciclo](PROTOCOLO_DESENVOLVIMENTO_AUTONOMO.md#1-autorização-do-ciclo), com limites e repetições previstas. |
| GOV-03 | [Branches dependentes](PROTOCOLO_DESENVOLVIMENTO_AUTONOMO.md#branches-dependentes) e alternativa de integração interna autorizada. |
| GOV-04 | [Vigência](PROTOCOLO_DESENVOLVIMENTO_AUTONOMO.md#vigência) e evidência exigida em cada marco. |

### Aprovação e vigência da REV02

Em 22/12/2026, após revisão técnica independente favorável, o responsável técnico aprovou GOV-01 a GOV-04 e autorizou a integração exclusivamente documental, registrada na [Issue #13](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/13).

- Referência aprovada `ccp-editor-nfe-governanca-abc485a-20261222-rev02.diff`, 56.969 bytes, SHA-256 `82DD15B45C6356230894F064C17979E8ED2B9F822CC71E903BFF2C789D073C62`.
- O commit `117ee00c3cb72f70e02a0202d95624b03d935f95` contém os seis documentos aprovados sobre a baseline `abc485a41391fa2203c6e6cdad0821f9b4a8ce4c`. O ajuste posterior limita-se ao registro da aprovação e da vigência.
- A REV02 do [protocolo](PROTOCOLO_DESENVOLVIMENTO_AUTONOMO.md#vigência) vigora a partir do merge autorizado na `main`. O registro de integração na Issue #13 e no PR documental identifica o SHA desse merge. Conferir esse SHA ao retomar.
- A autorização de integração não inicia o ciclo funcional. A 002-B continua com pendências, a Issue #11 permanece aberta, o PR #12 continua Draft e a 002-C não foi iniciada.

### Registro dos próximos ciclos

- Vincular a autorização única às etapas, operações e repetições permitidas de commit, push, criação e atualização de Issues e PRs Draft e publicação local de candidatos. Não renovar pedidos dentro dos limites registrados. Identificar separadamente integrações internas autorizadas. Manter decisões específicas para ações de maior risco, merge na `main`, encerramento definitivo e release oficial.
- Registrar por etapa a estratégia Git, a Issue, a branch, a baseline, os commits, o SHA validado, a base e o destino do PR, a integração interna se houver, o estado técnico, os comandos e evidências, os hashes dos candidatos e as pendências levadas à sucessora e à homologação final.
- Conferir a validade das evidências sempre que mudar a base. Não usar o HEAD da 002-B sozinho como origem da sucessora enquanto o diff local necessário à R02 não estiver identificado em commit validado.

## Pendências da R02

Esta matriz conserva a situação anterior à retomada. A [revisão R03](TESTES_002_B_R03.md) atualiza a cobertura e os impedimentos de cada grupo.

**Classificação proposta para o próximo ciclo.** O registro de origem permanece “em homologação”. Pela nova escala, a 002-B está **em desenvolvimento**, com **progressão para a 002-C bloqueada** até comprovar os pré-requisitos abaixo e obter autorização. Não há declaração de validação técnica integral, homologação ou conclusão. Nenhum teste funcional foi executado nesta revisão. Os totais originais permanecem inalterados.

| Classe | Tratamento |
| --- | --- |
| Técnica | O Codex pode executar a verificação no ambiente autorizado, produzindo evidência por ID. Uma lacuna em teste técnico obrigatório impede a validação técnica. |
| Diferível | A parcela humana pode aguardar o aceite independente na 002-I se não sustentar uma dependência anterior. Continua pendente. |
| Impeditiva | Comprovar antes da operação dependente. A coluna de condição delimita o uso que fica bloqueado. O Codex pode produzir a prova técnica quando autorizado. |

As classes indicam o tratamento principal de cada pendência. Para casos mistos, separar a prova técnica da confirmação humana. Usar a [regra de equivalência e diferimento](PROTOCOLO_DESENVOLVIMENTO_AUTONOMO.md#tratamento-de-verificações-humanas). Todas as linhas abaixo permanecem pendentes no alcance indicado. O responsável técnico recebe as parcelas diferidas na homologação independente final. A classificação técnica pressupõe acesso autorizado ao ambiente necessário. Uma auditoria indisponível continua pendente. Não substituir uma exigência expressa de independência por teste local.

### Revisão, ocorrência e auditorias

| Pendência | Classe | Condição e evidência necessária |
| --- | --- | --- |
| Revisão do diff R02 | Impeditiva | Antes da 002-C, revisar fontes, testes, política da Junction, revalidação, bloqueios e procedência. Vincular resultados ao commit que a sucessora usará. Corrigir falhas e repetir os testes afetados. |
| HI-04-OC01 | Impeditiva | Para depender da identificação automática em TROCA-ARQ, comprovar HR02-03 e HR02-04 no cenário correspondente. J02 local não encerra a ocorrência. Não usar seleção manual como prova da correção. |
| Comunicação | Técnica | Verificar o processo e filhos por meios autorizados, com cobertura de tentativas gerenciadas e nativas. Registrar lacunas de TE-11 e CS-11. Bloquear uso que dependa de isolamento não comprovado. |
| Persistência | Técnica | Atribuir escritas de preferências ao processo, verificar arquivos, Registro e reinício. Preservar o alcance de TE-10 e CS-10. Bloquear se houver persistência indevida ou risco não controlado. |
| Resíduos | Técnica | Comparar inventários e operações atribuíveis ao processo, distinguindo extração, cache e dados operacionais. Vincular a HR02-15. Impedir avanço se houver exposição ou perda de dados. |
| Negativas por ACL instalada ou meios elevados | Técnica | Respeitar os limites dos ensaios anteriores. Meios que dependem de privilégios, instalação, ACL ou rede continuam bloqueados sem autorização específica. Não equiparar simulação a uma negativa real em diretório. |

### Roteiro independente

| ID | Classe | Condição e evidência necessária |
| --- | --- | --- |
| HR02-01 | Técnica | Conferir EXE único, tamanho e SHA-256 de cada cópia antes de usá-la. Divergência bloqueia a cópia. |
| HR02-02 | Diferível | Confirmar ISO CCP, edição, build, x64, inventário de runtime, usuário comum e condição offline na homologação final. Registrar o ambiente efetivo de cada ensaio técnico desde já. |
| HR02-03 | Impeditiva | Para o fluxo com identificação automática em TROCA-ARQ, demonstrar a leitura inicial do INI sintético conhecido pelo EXE via Junction local validada. |
| HR02-04 | Impeditiva | Antes de usar o contexto da loja na 002-C, comprovar loja, pasta XML e diagnóstico corretos. Vincular à origem de identificação testada. |
| HR02-05 | Técnica | Testar identificação ausente ou inválida, ausência de seleção presumida, escolha manual e bloqueio sem lojas. |
| HR02-06 | Técnica | Automatizar personalização, troca, retorno e restauração do XML padrão. |
| HR02-07 | Impeditiva | Antes de confiar na revalidação, demonstrar bloqueio, preservação da loja e do XML e recuperação após regularização, sem releitura do INI. |
| HR02-08 | Impeditiva | Antes de usar o controle compartilhado, demonstrar bloqueio por DEBUG preexistente e preservação de conteúdo e proprietário. |
| HR02-09 | Impeditiva | Antes de usar a pasta XML, demonstrar recusa de Junction operacional. A exceção limita-se ao INI inicial. |
| HR02-10 | Técnica | Verificar Aplicar, Cancelar, fechamento pelo X e controle não editável. Registrar a forma de acionamento de TD-07. |
| HR02-11 | Técnica | Percorrer sete estados e cinco abas, erro, repetição e retorno. Comprovar bloqueio por mouse e teclado na sessão. Conservar TF-01 e TF-02. |
| HR02-12 | Técnica | Demonstrar edição e revisão sintéticas, diferenças e original preservado. Relacionar a TF-10. |
| HR02-13 | Diferível | Inspeção visual do Explorer, janela, barra, Alt+Tab, modal e redimensionamento no candidato final. |
| HR02-14 | Técnica | Fechar e reabrir em novo processo, comprovar nova identificação sem preferência recuperada e correlacionar com a auditoria de persistência. |
| HR02-15 | Técnica | Medir extração, resíduos, saída normal, código e remoção da cópia identificada. A interrupção controlada anterior não comprova saída normal. |

### Casos principais e critérios de aceite

| Caso | Classe | Parcela pendente |
| --- | --- | --- |
| TE-11 | Técnica | Auditar tentativas de comunicação e execução offline separadamente. Manter confirmação independente final. |
| TF-03 | Diferível | Inspeção visual de HR02-13. |
| TF-04 | Diferível | Execução independente do EXE como usuário comum. |
| TF-06 | Diferível | Execução no Windows x64 da ISO CCP. |
| TF-07 | Diferível | Funcionamento offline independente. Não comprova sozinho TE-11. |
| TF-08 | Diferível | Execução independente sem Desktop Runtime .NET 10 previamente instalado. |
| TF-10 | Técnica | Completar regressão por impacto dos roteiros de 001-F, 001-G, 002-A e 002-B, incluindo TF-05 e TF-09. Manter parcelas visuais e independentes pendentes para o final. |

| Critério | Classe | Condição de aceite |
| --- | --- | --- |
| CS-09 | Diferível | TE-09 local e confirmação independente de TF-04. |
| CS-11 | Técnica | TE-11 com cobertura demonstrada. S07, S08, S14, J13 e J14 são complementares. |
| CR-03 | Diferível | Avaliação visual de TF-03 e parcela humana de TF-10, preservando W01. |
| CR-04 | Diferível | TF-04 e evidência de TE-09. |
| CR-06 | Diferível | TF-06 no ambiente independente registrado. |
| CR-07 | Diferível | TF-07 independente e evidência técnica de TE-11. |
| CR-08 | Diferível | TF-05 e TF-08 na publicação identificada. |
| CR-10 | Técnica | Cobertura técnica de TF-10, S12 e W01. Conservar a parcela humana final até sua execução. |

### Decisão de progressão

Para iniciar a 002-C em ciclo futuro, exigir escopo autorizado, Issue e branch próprias, base validada e rastreável, revisão técnica, testes técnicos obrigatórios aprovados e comprovação das dependências do cenário. Incluir identificação e revalidação corretas, proteção do controle, segurança dos caminhos e isolamento do laboratório. Para a identificação automática via TROCA-ARQ, exigir também a confirmação de HI-04-OC01. Se o cenário não depender dessa via, documentar a independência e manter a ocorrência aberta. Não presumir essa independência.

Manter o relatório original de 72 casos, 56 critérios e os complementares, inclusive J01 a J20. Reconciliar cada pendência com sua evidência e o candidato da entrega final. O aceite independente, a revisão técnica e a atualização documental definitiva permanecem condições de encerramento da Issue #11. A homologação técnica real do ACBr na 002-C continua obrigatória antes de implementar mecanismos dependentes.

## Ciclo funcional CKP-002 — 002-B a 002-I

**Autorização registrada em 22/12/2026 às 17:49:59 (São Paulo)**, horário da primeira conferência local após a confirmação expressa do responsável técnico. Proposta `PROPOSTA-CICLO-CKP-002-B-I-REV02.md`, SHA-256 `2E6F8A38FBA1B64A9B1AEEE0CED65610A1E8174FAEE8010F933E36A1033FD7F2`. Governança vigente em `328196c6fe925c48faa3cf8fe683526e6560b40e`. A autorização vale para a retomada deste ciclo, inclusive repetições previstas. Conferir o estado efetivo antes de escrever.

- Integração interna `integration/ckp-002-continuo`, criada na baseline da governança. Continuação da #11 em `feature/002-b-continuacao-r02`, worktree própria. Carga inicial autorizada do SHA `3b8507c1fc13610c1379352e4a4e9a6b7c0ea105`. O PR #12 e a árvore original permanecem preservados.
- Conciliar o histórico da 002-B com a REV02 em README, CHECKPOINTS, PORTABILIDADE e ROADMAP. Recuperar seletivamente o delta R02 sem os rascunhos de governança. Validar inventários, revisar fontes e testar em ambiente sintético.
- Autorizados commits, push normal das branches do ciclo, Issues, PRs Draft, candidatos locais exclusivos e merges internos delimitados na proposta após revisão e comprovação técnica. Sem merge na main, fechamento definitivo, release, clientes, elevação, instalação, alteração de ACL ou rede.
- A 002-C exige pré-requisitos técnicos e laboratório identificado. A prova real do ACBr é obrigatória para 002-D a 002-H. Manter homologação independente final na 002-I. Nenhuma autorização para presumir resultados.

### Recuperação da R02

Carga inicial `306411294ae5e81f31a3c7551ac4c10755789c80`. A recuperação seletiva reproduziu os manifestos dos 17 arquivos de fontes e sete arquivos de testes da [publicação R02](PORTABILIDADE.md#publicação-r02) após preservar os finais de linha originais em dez arquivos. O SDK 10.0.405 restaurou a solução. Build Release sem avisos ou erros. O executor integral passou nos mesmos 103 IDs em 22/12/2026. Sem execução do ACBr, aceite independente ou alteração dos resultados históricos. Próximo passo do ciclo autorizado, aprofundar os testes dos controles impeditivos e a auditoria local.

### Retomada R03

**23/12/2026 · 002-B em desenvolvimento.** O responsável confirmou a continuidade integral do mesmo ciclo de 22/12, sem ampliação. Em futuras retomadas, conferir a validade, o hash da proposta acima, os limites e o estado efetivo. Com esses elementos comprovados, prosseguir sem solicitar de novo a autorização integral. Usar somente a árvore funcional `ccp-editor-nfe-002b-ciclo` para esta continuação. Preservar a origem da R02, o PR #12, os artefatos anteriores e a main.

- [Issue #11](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/11) e [PR #15 Draft](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/15). Branch `feature/002-b-continuacao-r02`, base `integration/ckp-002-continuo` em `328196c6fe925c48faa3cf8fe683526e6560b40e`. Conferidos `git status -sb`, `git rev-parse HEAD`, `git ls-remote` e diffs da etapa. Partida limpa em `6bb319444f587c60a14dea4b2f3453b4f07f59d3`.
- Revisão do delta R02 concluída. Commit testado `d9d971394de1f0de589696825d37381a117c6e94`, sete arquivos de testes, 251 inserções e 35 remoções. Alterados Program, OperationalTests, WindowTests, WindowsTests e JunctionTests. Adicionados NetworkObserver e LocalScenario. Sem mudança nas fontes da aplicação. Documentação da rodada em README, CHANGELOG, ROADMAP, CHECKPOINTS, PORTABILIDADE e nos três registros de testes da 002-B.
- [Comandos, ambiente, evidências e limites por ID](TESTES_002_B_R03.md). Restore e build Release aprovados. Windows Professional 26H2 x64 26300.10251, SDK 10.0.405. Executor com 114/114, controles com código 20 e zero eventos gerenciados nas execuções normais. [EXE R03](PORTABILIDADE.md#publicação-r03) com 140.633.124 bytes e SHA-256 `016B97338EB757C07FFE4D92535856913F2A250AB0E4DD99248443DD6266C8E9`.
- **Progressão bloqueada.** Falta comprovar o cenário TROCA-ARQ usado pela sucessora e completar auditorias de comunicação, persistência e resíduos em laboratório CCP identificado. Manter HI-04-OC01, HR02-01 a 15, TE-11, TF-03/04/06/07/08/10 e os oito critérios abertos. Preservar a homologação independente final. Próxima ação no laboratório conforme [roteiro](TESTES_002_B_R03.md#pendências-e-roteiro-para-o-laboratório). Sem integração interna, início da 002-C, teste do ACBr, encerramento ou release.

### Validação na estação atual

**23/12/2026 · Continuidade autorizada.** O responsável determinou o uso exclusivo da estação disponível durante o ciclo. Não instalar ferramentas, elevar privilégios, modificar políticas, ACL, rede, arquivos fiscais, INI, configurações ou Junctions operacionais. Não solicitar VM ou infraestrutura adicional. Não interferir em processos ativos. Permitir leitura passiva das estruturas existentes e reservar criações e alterações de teste a diretórios temporários exclusivos. A determinação atual substitui a exigência anterior de laboratório separado para a progressão técnica.

**002-B tecnicamente validada no alcance consultivo em 23/12 e aguardando homologação final.** [Matriz dos 30 IDs e seis verificações de revisão, ocorrência e auditoria](VALIDACAO_002_B_ESTACAO.md). Partida `a10a24196cd1de83d4b40e7d63a646de7e76db1c` na branch do PR #15. Mesmo R03 de `d9d971394de1f0de589696825d37381a117c6e94`. Seis aberturas do EXE e saídas 0, 114/114 verificações automatizadas. Delta documental em README, CHANGELOG, ROADMAP, CHECKPOINTS, PORTABILIDADE, TESTES_002_B_R03 e VALIDACAO_002_B_ESTACAO. Sem alteração da aplicação ou novo binário.

O EXE leu o INI via Junction e rejeitou um valor de loja inválido. O contexto manual foi confirmado. Não depender da identificação automática positiva em TROCA-ARQ. A avaliação passiva da 002-C pode prosseguir após integração interna conferida, com Issue e branch próprias. Para ensaio real, faltam isolamento dos destinos, fluxo sintético seguro e comprovação dos cinco elos do ACBr. Preservar pendências de auditoria e homologação, principalmente HI-04-OC01, TE-11 e TF-10. Manter #11 aberta, PR #12 preservado e main intacta.

### Integração interna da 002-B

Em 23/12/2026 o [PR #15](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/15) foi integrado por merge commit em `integration/ckp-002-continuo`. Resultado `acb8333068875e2d0657f39cabd0a9a5a863357a`, primeiro pai `328196c6fe925c48faa3cf8fe683526e6560b40e` e segundo pai `8b8a30c55c80cf4fabd9113624f83e58f0f53173`. A ponta validada e o merge têm o mesmo conteúdo. Diff acumulado com 34 arquivos, 2.862 inserções e 52 remoções. Conferidos git ls-remote, git show, git diff --exit-code e git diff --check. Atualização local por fast-forward após confirmar a árvore limpa.

Reexecutados restore, build Release sem erros ou avisos e executor integral no merge com os comandos da [R03](TESTES_002_B_R03.md#execução-reproduzível). Resultado de 114 IDs distintos, zero falhas e saída 0. As execuções do EXE referem-se ao R03 previamente identificado. A [Issue #11](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/11) permanece aberta. O [PR #17 consolidado](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/17) permanece Draft para main, sem autorização de merge.

### Avaliação inicial da 002-C

**23/12/2026 · Prova real bloqueada.** [Issue #16](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/16), [PR #18 Draft](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/18) contra a integração, branch `feature/002-c-homologacao-acbr` criada na base validada `acb8333068875e2d0657f39cabd0a9a5a863357a` na mesma árvore funcional. [Avaliação C01 a C08](TESTES_002_C.md) em `fd2a5b5db29f5738fa32fb3046c0efbcc223dbe2`. Documentação complementar em README, CHANGELOG, CHECKPOINTS e ROADMAP. Sem alteração em src, tests ou publicação.

Na mesma estação, consultas passivas por Get-Process, Get-Service, Get-Item, Get-ChildItem e leitura compartilhada de opções operacionais. C01 aprovado para inventário. C02 parcial. Encontrados canais relativos e destinos compartilhados. Um monitor estava ativo na rodada 002-B e nenhum foi observado nas novas consultas da 002-C. A mudança não foi provocada pelo ensaio. C03 sem garantia de isolamento, identificação de modo seguro do emissor e bloqueio de envio. C04 a C08 não executados. Nenhuma alteração fiscal, de configuração ou controle. Nenhum novo ensaio de código na alteração apenas documental.

Próximo passo permitido, identificar o procedimento local do emissor para uma nota sintética sem transmissão e comprovar separação de canais, destinos e controle antes de qualquer acionamento. Se for preciso mudar a instalação ou houver risco de interferência, preservar o bloqueio. Não implementar 002-D a 002-H antes da prova de pausa, completude, releitura, retomada e confirmação no emissor. Mantida a autorização original com as diretrizes da estação, sem pedido de infraestrutura adicional.

### Preparação da visualização na 002-C

**23/12/2026 · Mesma autorização de ciclo.** [Issue #16](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/16) atualizada, [PR #18 Draft](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/18), `feature/002-c-homologacao-acbr` contra `integration/ckp-002-continuo` em `acb8333068875e2d0657f39cabd0a9a5a863357a`. Partida limpa em `1b72609e332b844d56017d88823f17028fd931da`. Ambiente da estação mantido, Windows x64 e PowerShell 7.7.1. Main preservada em `328196c6fe925c48faa3cf8fe683526e6560b40e`.

O responsável informou a depuração pelo emissor e o modo **Visualização da NF-e**. Essa é a única operação permitida no ensaio, sem transmissão nem emissão. Segundo o relato, o primeiro alerta ocorre após a geração do XML temporário. O nome conteria um grupo de 35 dígitos. Verificar o padrão real sem confundir com chave de 44. A ferramenta deve retirar exclusivamente seu controle após validar a alteração. Observar o alerta e reservar o OK ao operador. Não presumir cancelamento, retomada automática ou releitura pelo ACBrMonitorPLUS.

- **C01 e C02.** Sondagens por Get-Item, Get-ChildItem e Get-Process. Quatro diretórios XML convencionais. No primeiro par de consultas, nenhum processo candidato. Nas consultas posteriores, três candidatos, dois associados ao SGL e um monitor. Sem DEBUG ou arquivos de canal nas bases consultadas. Sem confirmação de vínculo desses processos com uma sessão de teste. Nenhuma inferência de exclusividade. Sem leitura de XML operacional.
- **C03.** Aguardar associação de emissor, loja e diretório pelo responsável, massa sintética autorizada e marcador visível, confirmação de exclusividade e disponibilidade para o OK manual. O cancelamento seguro segue desconhecido. Definir conduta de recuperação antes de armar a sessão para evitar deixar o controle compartilhado sem saída segura. Repetir verificações imediatamente antes de qualquer acionamento. [Roteiro único do operador](TESTES_002_C.md#roteiro-único-para-o-operador).
- **C04 a C08.** Não executados. Nenhuma criação ou exclusão de DEBUG, edição de XML, intervenção em processo ativo, clique no emissor ou transmissão. Aguardar a prova real de todos os elos e da ausência de transmissão antes de 002-D a 002-H. Não contar o relato como evidência.
- **Instrumentação de C05.** Em `70ab4357500ee19e6207e02d1a8062de50ba0904`, dois scripts isolados em tests/002-C. Comando `pwsh -NoProfile -File tests/002-C/Testar-AmostraVisualizacao.ps1`, V01 a V15 aprovados em memória. Não implementam controle de sessão nem edição. [Critérios e limites](TESTES_002_C.md#verificação-do-instrumento-de-c05). Documentação em README, CHANGELOG, ARCHITECTURE, REQUIREMENTS, UI_UX, SECURITY, ROADMAP, TESTES_002_C e CHECKPOINTS. Conferir git diff --check, índice, links e escopo. Sem alteração do aplicativo, da suíte da 002-B ou dos caminhos padrão. Sem nova publicação. Hash conferido do [R03](PORTABILIDADE.md#publicação-r03).

### Conferência de metadados da visualização

**23/12/2026 · Continuação da #16 e PR #18 Draft.** Partida `bf7be480a159b33455c31f3a161baaf2b420a02d`, mesma branch e base da preparação anterior. Responsável indicou loja, pasta, nome de arquivo anterior e disponibilidade do operador. Get-Item, Get-ChildItem e Get-Process confirmaram o diretório local, a associação ao monitor ativo e o nome da única entrada XML na raiz. Duas sondagens encontraram dois processos associados ao SGL, um monitor e nenhum DEBUG. Revalidar no momento do ensaio.

O [nome observado](TESTES_002_C.md#conferência-posterior-do-nome-informado) contém 44 dígitos e sufixo `-nfe.xml`. O grupo de 35 não foi observado nesse exemplo. Não publicar a sequência nem confundir o arquivo preexistente com o da nova sessão. C02 parcial, C03 bloqueado, C05 apenas metadados prévios. Sem abrir XML, criar controle, acionar visualização ou clicar em alerta.

Em `a51b4bae0ed531986e92ce3006a8bd92ac0a51bf`, os dois scripts em tests/002-C passaram a tratar o nome sem receber conteúdo. PowerShell 7.7.1, `pwsh -NoProfile -File tests/002-C/Testar-AmostraVisualizacao.ps1`, 19/19 controles sintéticos aprovados. Atualizados README, REQUIREMENTS, TESTES_002_C e CHECKPOINTS. Sem alteração do aplicativo ou da suíte da 002-B.

Próximo passo seguro, confirmar o emissor da visualização, a reserva da sessão, a massa sintética e o marcador visível, com destino que preserve o arquivo encontrado. Definir uma conduta segura em caso de falha antes de criar o controle. Manter o OK manual e as etapas dependentes bloqueadas até a comprovação real.

### Ensaio acompanhado autorizado no SGL-3000

**23/12/2026 · Codex · 002-C bloqueada para acionamento.** Mantida a autorização do ciclo REV02. O responsável autorizou exclusivamente a visualização sintética acompanhada no SGL-3000 da loja confirmada. [Issue #16](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/16) aberta, [PR #18 Draft](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/18), branch `feature/002-c-homologacao-acbr`. Partida limpa e sincronizada em `3ae67bcdd3642979e4ab4f73b7731c5e0e646d93`, integração `acb8333068875e2d0657f39cabd0a9a5a863357a`, main `328196c6fe925c48faa3cf8fe683526e6560b40e`.

- **C02 parcial.** Associação SGL, loja, monitor e diretório confirmada pelo responsável. Get-Process, Get-Item e Get-ChildItem localizaram o monitor esperado e um processo do SGL na mesma sessão. Na raiz XML já não havia o arquivo anterior. Nenhuma intervenção nossa nesse arquivo. Sem DEBUG ou canais nas consultas. Ainda falta a correlação da geração com a sessão real.
- **C03.** Exclusividade, massa sintética autorizada, disponibilidade do operador e existência de recuperação confirmadas. Solicitados os passos concretos de recuperação, inclusive após a gravação, e a identificação fictícia da amostra com alteração visível. Antes de criar qualquer controle, obter a sequência do operador e revalidar processos, exclusividade, pastas, canais, ausência de controle, destino livre e observação ativa. Não reaproveitar a sondagem em repouso como autorização de acionamento.
- **C04 a C08 não executados.** Nenhuma operação no emissor, nenhum XML operacional aberto ou alterado, nenhuma criação ou exclusão do controle compartilhado e nenhum envio pelo agente. A prova de ausência de transmissão durante a visualização continua pendente. Em falha seguir exclusivamente a recuperação confirmada. OK manual apenas na retomada prevista. 002-D e demais implementações dependentes aguardam a prova real.

Em `e3f13f6b0d0297ed8b0fd79fdadbe00203036fb6`, três scripts de teste em tests/002-C, 303 linhas adicionadas. Windows x64, PowerShell 7.7.1. [Comandos, resultados e cobertura](TESTES_002_C.md#preparação-do-ensaio-acompanhado) de O01 a O11, F01 a F07 e V01 a V19, todos aprovados após correção da compilação do teste F. Sondagem passiva em repouso com nove amostras. Documentados limites em TESTES_002_C, roteiro, README, CHANGELOG, SECURITY e neste checkpoint. Conferir git diff --check, índice, links e referências remotas. Nenhum diff no aplicativo. Sem nova publicação. R03 preservado, 140633124 bytes e SHA-256 `016B97338EB757C07FFE4D92535856913F2A250AB0E4DD99248443DD6266C8E9`. Não repetir a contagem histórica da 002-B como regressão desta preparação.

### Reavaliação de REC-01, REC-02 e MAS-01

**28/12/2026 · Codex · 002-C bloqueada para acionamento.** REV02 e autorização do ciclo mantidas. [Issue #16](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/16) aberta, [PR #18 Draft](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/18). Árvore de continuação na branch `feature/002-c-homologacao-acbr`, partida limpa e sincronizada em `150409fefe18ac5b40dab95291506764a1f17b71`. Integração `acb8333068875e2d0657f39cabd0a9a5a863357a` e main `328196c6fe925c48faa3cf8fe683526e6560b40e` preservadas.

- **Decisões recebidas.** [REC-01, REC-02 e MAS-01](REQUIREMENTS.md#recuperação-e-massa-do-ensaio) esclarecidos. A operação iniciada segue até o fim mesmo sem edição ou se terminar em erro. Descartar a edição não cancela o processamento. Para 002-D separar posse, pausa e encerramento. Para 002-H conservar backup e distinguir qual versão ficou no destino. Restauração não confirmada. Sem liberação automática em falha.
- **C02 parcial e C03 pendente na estação.** Windows x64 10.0.26300, PowerShell 7.7.1. Na nova sessão, sondagens entre 12h05 e 12h11 encontraram as instalações, sem processos candidatos. Consultas nativas de pastas, permissões preliminares e ausência do controle passaram. Pasta XML vazia e sem canais padrão nas bases consultadas. Ausência em repouso não comprova exclusividade ou ausência de transmissão. [Medições e critérios](TESTES_002_C.md#reavaliação-em-28-de-dezembro).
- **Instrumentação.** Em `3672cf90cf4a8a6a5e78f0cc22973904ec3c7443`, Medir-AmostraVisualizacao, Comparar-Mas01 e Testar-Mas01 em tests/002-C, 119 linhas adicionadas. [Comandos e resultados de MAS-01](TESTES_002_C.md#verificação-de-mas-01) com 20/20 após corrigir o parâmetro de File.Replace. Regressões V 19/19, F 7/7 e O 11/11. Falha de compartilhamento induzida somente em TEMP. Nenhum resultado equivale a ensaio do emissor.
- **C04 a C08 não executados.** Sem controle operacional criado ou removido, leitura de XML operacional, alteração no emissor ou envio pelo agente. Próxima interação solicitada ao operador no [roteiro único](TESTES_002_C.md#roteiro-único-para-o-operador). Preparar o SGL sem visualizar e manter a reserva. Repetir C02 e C03 com os processos ativos, iniciar observação e avaliar a conclusão segura antes de armar. Manter 002-D a 002-H dependentes da prova real.

Atualizados README, CHANGELOG, REQUIREMENTS, ARCHITECTURE, SECURITY, UI_UX, ROADMAP, TESTES_002_C e CHECKPOINTS. Conferir referências, git diff --check e SHAs remotos ao publicar a documentação. Sem alteração em src ou nova publicação de aplicativo. R03 conferido antes e depois, 140633124 bytes, SHA-256 `016B97338EB757C07FFE4D92535856913F2A250AB0E4DD99248443DD6266C8E9`.

### Visualização da loja 01 e recuperação sem edição

**28/12/2026 · Codex e operador · 002-C bloqueada em C05.** Ciclo REV02 vigente. [Issue #16](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/16), [PR #18 Draft](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/18), `feature/002-c-homologacao-acbr`. Partida limpa em `32698b5298eabedd633b7ddbf7d5ee126a3a8254`. Integração `acb8333068875e2d0657f39cabd0a9a5a863357a`, main `328196c6fe925c48faa3cf8fe683526e6560b40e`. Windows x64, PowerShell 7.7.1. O responsável alterou apenas o cenário MAS-01 da 04 para a 01. Preservados histórico e regras do editor.

- **C01 a C03.** SGL0525 e monitor da loja ativa, caminhos, permissões e ausência de controle verificados. Operador confirmou HML, produto na grade, reserva e modo Visualizar NF. [Cronologia e limites](TESTES_002_C.md#visualização-acompanhada-na-loja-01).
- **C04 parcial, C05 reprovado, C06 não executado.** XML novo disponível durante a primeira pausa, 44 dígitos e sufixo esperado. Modelo 55 em HML, envoltório nfeProc sem namespace, sem itens nem descrição. Não detectados elementos de assinatura ou protocolo. Não alterar o arquivo. Não foi possível comprovar o momento anterior à assinatura nem releitura.
- **C07 parcial, C08 inconclusivo quanto ao envio.** REC-01 confirmada pelo operador. Retirada assistida pelo próprio objeto de criação após diagnóstico do supervisor local de teste. Controle ausente antes do OK manual e na conferência final. Prévia sem os produtos, sem erro ou aviso de envio segundo operador. Sonda encerrada sem falha, 766 amostras, 15 eventos de canal e nenhum ponto TCP ou UDP observado. Não equiparar amostragem à prova de ausência de transmissão.
- **Instrumentos.** Em `67c485d931d96cd960b988ab3639040ca0bc1d80`, parâmetros, comparação integral e diagnóstico estrutural em tests/002-C. Em `34e5a54d076e7b11dabd224ec9ade952b00457c2`, separação das fases e testes de recuperação assistida. [Comandos e resultados](TESTES_002_C.md#instrumentos-parametrizados) de MAS-01 (01 com 30/30 e 04 com 20/20), V 25/25, F 16/16 e O 13/13. Sem mudança em src, publicação, merge ou release. R03 conferido com 140633124 bytes e SHA-256 `016B97338EB757C07FFE4D92535856913F2A250AB0E4DD99248443DD6266C8E9`.

Atualizados README, CHANGELOG, REQUIREMENTS, ROADMAP, TESTES_002_C e CHECKPOINTS. Preservar o XML local sem publicar nome ou conteúdo. Antes de repetir, conferir no SGL a efetiva inclusão do item em nova massa sintética com destino distinto. Revalidar a sessão, testar o fluxo assistido e obter documento completo e seguro para edição. Não presumir que o arquivo encontrado será editável com a inclusão do item. Aguardar prova real completa para integração e etapas dependentes.

### Quantidade corrigida na amostra posterior

**28/12/2026 · 002-C bloqueada em C05 · mesma autorização REV02.** [Issue #16](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/16) e [PR #18 Draft](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/18), `feature/002-c-homologacao-acbr`, partida limpa em `2284623df912315f23f5bc924cc8876cdbbc8bbc`. Mesmas referências de integração e main do registro anterior.

Após correção da quantidade e inclusão de outro produto, o responsável confirmou a origem sintética do arquivo da visualização das 12h38 e autorizou leitura. [Medição e limitações](TESTES_002_C.md#conferência-após-a-correção-da-quantidade). Dois produtos com quantidades positivas, alvo único, BETA ausente. Permanece nfeProc externo sem namespace. A NFe interna usa o namespace esperado. Sem edição, criação de controle ou acionamento pelo agente. O arquivo da primeira rodada já não era identificável pelos metadados conhecidos. A segunda geração não foi acompanhada. Não atribuir a ela as medições de rede ou pausa da primeira.

Em `89130908c39055f210a9e7c81606269be6bdd4b8`, Medir-AmostraVisualizacao e Testar-Mas01, 50 linhas adicionadas. PowerShell 7.7.1, perfis 01 e 04 com 45/45 e 20/20, analisador 25/25. Atualizados README, CHANGELOG, TESTES_002_C e CHECKPOINTS. Sem alterações em src ou nova publicação. Preservar a amostra e o bloqueio. Para retomar, identificar o ponto de geração de documento apto no SGL e um destino distinto. C06 e as implementações dependentes continuam pendentes.

### Investigação do formato nfeProc na loja 01 — 28/12/2026

CKP-002 em andamento. [Issue #16](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/16) e [PR #18 Draft](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/18). Árvore de continuação, `feature/002-c-homologacao-acbr` a partir de `d827e3cb1414769c96ff28a829c3f73cb3ac6402`. Base de integração `acb8333068875e2d0657f39cabd0a9a5a863357a`. Main preservada em `328196c6fe925c48faa3cf8fe683526e6560b40e`.

[Relatório técnico e proposta DT-C05-01](INVESTIGACAO_002_C_NFEPROC.md). O envoltório sem namespace estava presente no primeiro alerta acompanhado e reapareceu na segunda amostra. A preparação pelo SGL0502B é provável. O monitor recebeu o caminho para impressão em prévia. A validação contra os XSD locais falhou. O estágio anterior à assinatura e a releitura de uma alteração continuam sem prova. A observação de rede terminou antes da resposta de impressão. Não houve novo acionamento, controle, alteração dos XMLs, configurações ou mudança das proteções.

Em `0e205773537c0a4a4da26862e84804b547778376`, testes de envoltório e correção do vetor M11. [Comandos, falha inicial e resultados](INVESTIGACAO_002_C_NFEPROC.md#testes-e-limites-desta-revisão) em PowerShell 7.7.1, E01 a E20 20/20, MAS-01 45/45 e 20/20, analisador 25/25. Atualizados README, CHANGELOG, ROADMAP, TESTES_002_C e CHECKPOINTS. Sem alteração de src ou nova publicação. Candidato histórico R03 de 140633124 bytes, SHA-256 `016B97338EB757C07FFE4D92535856913F2A250AB0E4DD99248443DD6266C8E9`.

**002-C permanece bloqueada em C05.** Buscar evidência da rotina geradora e do estágio do arquivo, distinguindo cópia de impressão de documento anterior à assinatura. A decisão proposta não autoriza edição. C06 e C08 pendentes. Manter suspensos o ensaio, a integração e a 002-D.

### Preparação do ensaio restrito na loja 01 — 28/12/2026

CKP-002 em andamento sob REV02, árvore de continuação em `feature/002-c-homologacao-acbr`, retomada de `b802c2d323f89f6f4ea82b5fb4271438cac0854f`. [Issue #16](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/16) e [PR #18 Draft](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/18). Integração em `acb8333068875e2d0657f39cabd0a9a5a863357a`, main em `328196c6fe925c48faa3cf8fe683526e6560b40e`. R03 preservado, 140633124 bytes, SHA-256 `016B97338EB757C07FFE4D92535856913F2A250AB0E4DD99248443DD6266C8E9`. Sem nova publicação.

[RO-11 a RO-18, revisão DT-C05-01 e diagnóstico individual dos XSD](RETOMADA_002_C_LOJA_01.md). Duas amostras sintéticas preexistentes autorizadas exclusivamente em leitura. Nove ocorrências em cada NFe interna. Sem comparação entre visualizações. O perfil reconhece o formato para investigação da prévia. Não comprova autoria, ordem da assinatura, validade fiscal ou aptidão para editar um arquivo preexistente.

Instrumentos em `c920a1201ca655efa8e604a7af5d414bdf48197a`, oito arquivos em tests/002-C, 707 inserções e quatro remoções. [Comandos, resultados e falhas corrigidas](RETOMADA_002_C_LOJA_01.md#regressão-da-preparação). Windows x64, PowerShell 7.7.1, 221/221. Backup e substituição somente em TEMP sintético. Nova sonda exige retorno final conferido, atividade posterior à pausa e encerramento acompanhado. Nenhuma alteração de src, controle operacional, XML ou configuração. Atualizados README, CHANGELOG, REQUIREMENTS, ROADMAP, INVESTIGACAO_002_C_NFEPROC, TESTES_002_C, relatório de retomada e este checkpoint.

**Aguardar confirmação específica antes do controle ou da visualização.** A pasta não estava vazia na conferência. Não limpar. Revalidar C01 a C03 e assegurar exclusividade, continuidade sem transmissão e proteção contra troca concorrente. O instrumento não substitui o destino operacional. Sem condições seguras, não gravar. Seguir o [roteiro humano](TESTES_002_C.md#roteiro-único-para-o-operador) somente após liberação. C04 a C08 não comprovados integralmente. Manter a integração e 002-D suspensas.

### Autorização e impedimento antes do controle — 29/12/2026

CKP-002, REV02. A autorização específica foi recebida para a loja 01 em Visualizar NF do SGL-3000. Árvore de continuação em `feature/002-c-homologacao-acbr` a partir de `b5e833b45a78901c9a6bbb66aa7bf5760a26477f`. [Issue #16](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/16) e [PR #18 Draft](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/18). Integração preservada em `acb8333068875e2d0657f39cabd0a9a5a863357a` e main em `328196c6fe925c48faa3cf8fe683526e6560b40e`. R03 reconferido com 140633124 bytes e SHA-256 `016B97338EB757C07FFE4D92535856913F2A250AB0E4DD99248443DD6266C8E9`.

[Conferência, C01 a C08, comandos e limites](TESTES_002_C.md#conferência-prévia-da-loja-01-em-29122026). C01 atendido para inventário, C02 impedido por duas entradas na pasta XML, C03 parcial. C04 a C08 sem execução nesta tentativa. Controle ausente. Nenhum arquivo operacional removido, movido ou editado. Nenhuma visualização iniciada pelo agente. Não há recuperação ou OK pendentes de uma sessão criada pelo agente.

Windows x64, PowerShell 7.7.1, NTFS. Em `f59d764c5de56688765fba3f569177d9731523c9`, Testar-Concorrencia01.ps1 com 118 linhas novas. CC01 a CC05 aprovados em TEMP após ajuste do leitor de teste. Sem repetição das 221 verificações. Não se adotou TxF na aplicação ou na operação. Atualizados README, CHANGELOG, ROADMAP, RETOMADA_002_C_LOJA_01, TESTES_002_C e CHECKPOINTS. Sem nova publicação.

**Retomada condicionada a pasta vazia sem manipular preexistentes.** Revalidar exclusividade entre lojas, situação dos canais e fila, HML, grade e massa sintética, além dos demais controles. Proteger o intervalo até a substituição na sessão real antes de gravar. Não presumir equivalência entre TEMP e a estação em processamento. Autorização registrada, sem solicitar novamente a autorização integral. Manter 002-C bloqueada e não integrar ou iniciar 002-D.
