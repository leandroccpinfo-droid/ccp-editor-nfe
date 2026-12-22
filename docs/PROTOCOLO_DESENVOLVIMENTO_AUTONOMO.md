# Protocolo de desenvolvimento autônomo do CCP Editor NF-e

## Vigência

**Versão REV02**, aprovada pelo responsável técnico em 22/12/2026. Vigente a partir da integração autorizada à `main`, conforme o [registro de aprovação e vigência](CHECKPOINTS.md#aprovação-e-vigência-da-rev02). A execução funcional depende da autorização expressa do ciclo.

| Marco | Efeito e evidência |
| --- | --- |
| 1. Preparação documental | O diff identifica a proposta em revisão. Continuam valendo as regras já integradas e as autorizações específicas. |
| 2. Aprovação humana | O responsável identifica a versão aprovada e registra a decisão. A aprovação do texto, por si só, não autoriza operações Git nem execução funcional. |
| 3. Integração | Com autorização específica, integrar os documentos aprovados à `main` e registrar o SHA resultante. O protocolo passa a vigorar nesse marco, sem iniciar um ciclo. |
| 4. Autorização efetiva do primeiro ciclo | Após a integração, conferir o SHA e registrar a autorização expressa do responsável com etapas, limites e operações permitidas. Só então iniciar a execução autônoma. |

Cada ciclo seguinte exige sua própria autorização. Um prompt mestre, a abertura de uma Issue, o planejamento ou o simples acesso a uma cópia destes documentos não conferem permissão. Consultar a [situação registrada](CHECKPOINTS.md#revisão-final-da-governança).

## 1. Autorização do ciclo

Uma autorização única por ciclo pode abranger uma ou mais etapas e todas as repetições previstas de commit, push, criação e atualização de Issues, criação e atualização de PRs Draft e publicação local de candidatos. Identificar os tipos de ação incluídos, etapas, destinos, limites e condições de parada. Dentro desses limites, executar cada repetição sem solicitar nova aprovação. Uma permissão não implica outra. Se o escopo, o destino ou o risco mudar, suspender apenas a ação que exceder a autorização.

### Registro mínimo para iniciar ou retomar

| Campo | O que registrar |
| --- | --- |
| Escopo | Responsável, data, etapas, objetivo, entregas, exclusões e decisões aprovadas. |
| Estado de partida | Repositório, branch e baseline por etapa, Issue, PR, checkpoint, dependências e evidências anteriores. Conferir no Git. |
| Candidatos locais | Etapas, perfil, locais de saída e rodadas ou condições de repetição permitidas. |
| Git e GitHub | Permissões para commit, push, criar e atualizar Issues, criar e atualizar PRs Draft. Indicar repositório, branches, destinos e repetições cobertas. |
| Integração interna | Estratégia, origens, destinos fora da `main`, método e repetições autorizadas. Sem essa permissão, não efetuar integrações internas. |
| Restrições | Ambientes permitidos, testes obrigatórios, decisões humanas pendentes e limites adicionais. |

Campo vazio ou marcador de preenchimento não concede autorização. Sem escopo definido, limitar-se à recuperação em leitura e à preparação documental expressamente permitida. Se faltar permissão para uma operação opcional, continuar o restante autorizado e registrar a pendência.

### Limites de decisão

| Ação | Regra |
| --- | --- |
| Analisar, planejar, implementar, corrigir, testar, repetir verificações por impacto e documentar | Executar autonomamente dentro do escopo e dos ambientes aprovados. Um ciclo apenas documental exclui implementação e execução funcional. |
| Gerar candidato local | Executar quando autorizado no ciclo, após as verificações técnicas aplicáveis, em destino novo. Não distribuir externamente. |
| Commit, push, criação e atualização de Issues e PRs Draft | Usar a autorização do ciclo. Antes de cada ação, conferir destino, índice, conteúdo e rastreabilidade. Excluir trabalho alheio, dados confidenciais e executáveis. Manter locais as minutas e o diff de operações não autorizadas. |
| Integrar alterações entre branches do ciclo | Somente com previsão expressa e revisão técnica, conforme a [estratégia Git](#branches-dependentes). Não inferir essa permissão de commit ou push. |
| Alterar escopo, requisito, arquitetura ou decisão aprovada | Aguardar decisão humana específica antes de aplicar a mudança. |
| Acessar clientes ou dados reais, instalar, elevar privilégios, alterar ACLs ou rede, introduzir dependência de impacto operacional | Exigir autorização humana específica para a ação e o ambiente. Não inferir permissão da autorização geral do ciclo. |
| Aceitação de risco, homologação do produto, merge na `main`, encerramento definitivo de Issue ou release oficial | Cada decisão exige aprovação humana específica. Não automatizar merge na `main` ou fechamento de Issue. |

Preservar os critérios e testes obrigatórios. A alteração de um requisito ou de um aceite humano expressamente exigido depende de decisão formal do responsável.

## 2. Recuperação e planejamento

1. Ler [AGENTS](../AGENTS.md), [README](../README.md), [CHECKPOINTS](CHECKPOINTS.md), [ROADMAP](ROADMAP.md), [REQUIREMENTS](REQUIREMENTS.md), [ARCHITECTURE](ARCHITECTURE.md), [UI_UX](UI_UX.md), [SECURITY](SECURITY.md), [PORTABILIDADE](PORTABILIDADE.md), [CHANGELOG](../CHANGELOG.md), este protocolo, o roteiro da etapa e o último relatório disponível.
2. Conferir Git local e remoto, branch, SHA, árvore, índice, arquivos novos e artefatos. Ler a Issue inteira, PR, revisões e últimos comentários aplicáveis. Identificar documentos ausentes, conflitos, divergências de hash e diferenças entre o código local e o integrado. Informar divergências antes de editar. Suspender a ação conflitante até resolução.
3. Preservar a `main`, o índice e alterações preexistentes. Não usar stash, reset, clean, descarte ou troca de branch para contornar uma árvore com alterações. Quando autorizado, usar worktree separada a partir da baseline confirmada.
4. Exigir Issue própria e branch específica antes da implementação de cada etapa. Sem a Issue e sem autorização para criá-la, preparar apenas a minuta e o trabalho documental permitido. Uma Issue existente não autoriza alterar seu escopo.
5. Mapear requisitos, riscos, critérios, testes e evidências por identificador. Separar decisões aprovadas, propostas, premissas informadas e resultados comprovados. Registrar as dependências que impedem avanço.

### Branches dependentes

1. Preferir branches encadeadas. Criar a branch da primeira etapa na baseline autorizada. Para cada sucessora, partir do commit tecnicamente validado da predecessora, identificando o SHA exato como base. O desenvolvimento pode continuar sem merge intermediário na `main`. Usar somente commits que incluam todas as alterações necessárias à sucessora. Se o commit necessário não estiver autorizado, registrar o bloqueio.
2. Em cada checkpoint, vincular etapa, Issue, branch, base e SHA final, commits próprios, PR Draft e sua base, testes, candidato e pendências. Quando autorizados, direcionar o PR da sucessora à branch predecessora e o primeiro PR ao destino do ciclo. Registrar o que estiver apenas em minuta. Referenciar a Issue sem fechamento automático.
3. Como alternativa expressa, usar uma branch de integração exclusiva do ciclo. Derivá-la da baseline aprovada, abrir branches por etapa e dirigir os PRs a ela. Integrar internamente somente as origens e destinos autorizados, após revisão técnica e testes aplicáveis. Registrar os SHAs antes e depois e validar a combinação. Essa autorização não inclui merge na `main` nem substitui permissões de commit e push. A mesma restrição vale para incorporar correções de uma predecessora em uma sucessora.
4. Se a base mudar, identificar as sucessoras afetadas, comparar os diffs, atualizar os vínculos e repetir os testes por impacto antes de confiar nos resultados. Não sobrescrever histórico compartilhado nem resolver conflitos de decisão por conta própria.
5. Para a entrega, conferir a ordem das dependências, o diff acumulado contra a `main`, o SHA testado e as evidências por etapa. Preparar integração ordenada ou consolidada conforme a estratégia aprovada. Alterações de destino de PR exigem cobertura da autorização. Exigir revisão e decisão humana específica para cada merge na `main`.

## 3. Execução, correções e regressão

- Preservar C#/.NET 10, WPF/XAML, distribuição local offline autocontida em EXE único win-x64 e ausência de banco, serviço ou instalação obrigatória. Priorizar bibliotecas nativas. Justificar necessidade, alternativas e impacto offline de novas dependências.
- Usar somente dados sintéticos e ambientes isolados nos testes. Revisar conteúdo e metadados antes de publicar exemplos. Não expor XML real, INI, dados de clientes, credenciais, certificados ou logs sensíveis. Respeitar as regras de inclusão de fixtures em [Segurança](SECURITY.md).
- Implementar mudanças mínimas. Repetir integralmente os testes do comportamento alterado, aplicar regressão dirigida ao que puder ser afetado e executar a regressão automatizada restante e os controles obrigatórios. Incluir testes unitários, integração Windows, segurança, interface e build Release conforme o impacto e o roteiro. Em trabalho exclusivamente documental, validar consistência, referências, diff e limites de arquivos.
- Corrigir erros rotineiros sem pedir nova autorização. Reexecutar as verificações afetadas, documentar falhas e correções e conservar resultados anteriores. Não enfraquecer critérios. Após três tentativas sem progresso verificável no mesmo item, interromper esse item e registrar o diagnóstico. Essa regra de parada não aprova o teste.
- Para cada caso, registrar ID, resultado esperado e observado, evidência, ambiente, data e responsável. Classificar como aprovado, reprovado, pendente, bloqueado ou não aplicável com justificativa. Distinguir simulação, API real, cenário sintético no Windows e homologação independente. Não somar subcenários ou reexecuções ao total oficial.

### Estados e progressão técnica

| Estado da etapa | Quando registrar |
| --- | --- |
| Em desenvolvimento | Trabalho iniciado. Ainda faltam implementação, revisão ou evidências técnicas. |
| Tecnicamente validada | Revisão técnica concluída, testes técnicos obrigatórios aprovados, dependências comprovadas e nenhum impedimento para o uso previsto. Registrar SHA e evidências. |
| Aguardando homologação final | Validação técnica registrada e verificações humanas não impeditivas encaminhadas por ID à entrega final. Preservar o marco de validação técnica. |
| Bloqueada | Uma condição necessária falhou ou carece de prova, autorização ou decisão. Registrar a ação afetada, o motivo e o que permite retomá-la. |
| Concluída | Todos os critérios aplicáveis atendidos, homologação independente e aceites exigidos registrados, documentação e encerramento da etapa confirmados pelo responsável. |

Manter “planejada” para o que ainda não começou. Preservar as classificações históricas. O estado da etapa é distinto do resultado de cada teste. É possível prosseguir de **Tecnicamente validada** ou **Aguardando homologação final** para uma sucessora autorizada, sem exigir homologação humana intermediária ou encerramento da Issue. Confirmar a dependência específica da sucessora e as condições Git antes de avançar.

### Tratamento de verificações humanas

- **Equivalência técnica.** Quando o critério permitir, comprovar o mesmo comportamento, risco, condições, artefato e resultado esperado por método reproduzível. Vincular ao ID original o método, a cobertura, as limitações, o resultado e a evidência revisada. Só registrar aprovação técnica após comprovação integral. Conservar a modalidade efetivamente executada e o histórico. Nunca registrar execução humana fictícia.
- **Diferimento.** Para verificação humana sem impacto impeditivo, manter o resultado pendente e registrar ID, justificativa, risco, responsável, candidato de origem e momento de revalidação na entrega final. Incluir a pendência no roteiro da 002-I. Uma prova parcial só cobre a parcela demonstrada.
- **Impedimento.** Não diferir falhas, testes técnicos obrigatórios, riscos de segurança sem controle, dependências não comprovadas ou decisão humana exigida antes do uso. Se faltar equivalência, preservar a verificação humana e registrar se ela impede avanço ou pode ser diferida. Se uma alteração invalidar a evidência, reabrir a avaliação por impacto.
- **Aceite final.** Concentrar a homologação humana independente no produto final. Reconciliar todos os IDs e critérios, inclusive os diferidos, com o candidato final e o ambiente CCP. Documentar diferenças entre versões. Uma aprovação posterior não comprova retroativamente a execução em versão anterior. Pendência obrigatória impede conclusão e release. Se o ensaio final não cobrir um critério específico de uma versão anterior, manter a pendência dessa versão até obter evidência adequada.

## 4. Dependências do CKP-002

| Etapa | Condição para prosseguir |
| --- | --- |
| 002-B | Aplicar a [classificação individual da R02](CHECKPOINTS.md#pendências-da-r02). Exigir revisão do diff, testes técnicos e comprovação dos controles usados pela sucessora. Preservar pendências humanas não impeditivas para a entrega final. A Issue #11 só poderá ser encerrada após revisão técnica, homologação independente e atualização documental definitiva. |
| 002-C | Exigir autorização e pré-requisitos técnicos da 002-B. Realizar homologação técnica real do ACBr em laboratório autorizado com nota sintética. Comprovar pausa antes da assinatura, completude do XML, releitura da alteração, retomada e resultado no emissor. Simulações não substituem essa prova. Bloquear todas as implementações dependentes até obtê-la. |
| 002-D | Definir e validar posse, vínculo com a loja, isolamento, concorrência e recuperação antes das operações de controle. Não presumir isolamento entre lojas. |
| 002-E a 002-H | Proteger o original e documentos assinados ou autorizados. Exigir leitura segura, revisão explícita, consistência, backup, controle de concorrência, revalidação da gravação e liberação segura da própria sessão. Não recalcular silenciosamente nem converter validação técnica em orientação fiscal. |
| 002-I | Homologar funcionalidade, segurança e portabilidade em ambiente independente no padrão CCP. |

Na 002-B, preservar o controle fixo e compartilhado `C:\TEMPOR\DEBUG.txt`, somente para consulta. Não criar, alterar, excluir ou assumir controle preexistente. A exceção da R02 vale somente para uma Junction local validada em ARQ na leitura inicial de `C:\AFM-3000\ARQ\CCPinfo.ini`. Verificar a cadeia e o objeto aberto. Se a origem for insegura ou inconclusiva, exigir seleção manual. Bloquear a simulação se uma verificação obrigatória falhar ou ficar inconclusiva. Não estender a exceção a XML, ACBr, TEMPOR ou DEBUG. Não alterar INI, Junction ou ACL de operação. Essas decisões pertencem à etapa em homologação e não indicam integração na baseline documental.

## 5. Publicação e homologação

Seguir o [procedimento de candidatos locais](PORTABILIDADE.md#novos-candidatos-locais). Registrar SHA do código, diff pendente, SDK, inventário, tamanho e SHA-256 do EXE. Cada publicação precisa de evidência própria. O hash identifica o arquivo e o SHA identifica o commit. Se a árvore tiver alterações, o commit isolado não reproduz necessariamente o candidato.

Preparar o roteiro humano final por impacto, com IDs, pré-condições, ações, resultados esperados e campos de evidência e ressalvas. Exigir homologação independente no [padrão corporativo](ROADMAP.md). Distinguir funcionamento offline de ausência de tentativas de comunicação. Se faltar auditoria de comunicação, persistência ou resíduos, registrar a lacuna sem declarar ausência dessas atividades.

## 6. Entrega, parada e retomada

1. Atualizar documentação, matriz de testes e [checkpoint](CHECKPOINTS.md) dentro do escopo. Antes de interromper, trocar de contexto ou atingir o limite de contexto, registrar autorização, estado, branch, baseline, SHA, arquivos e diff, Issue e PR, decisões, comandos, resultados, ambiente, artefatos, riscos, pendências e próximo passo seguro. Se o escopo não incluir edição desses arquivos, entregar o registro no relatório local.
2. Quando autorizado, criar ou atualizar o PR Draft da etapa com base na estratégia Git registrada. Informar o que foi executado, diferido ou bloqueado. Não fechar a Issue automaticamente.
3. Antes de avançar, confirmar a sucessora no ciclo, a Issue e a branch próprias, os pré-requisitos técnicos e as decisões humanas impeditivas. Levar adiante o registro das verificações diferidas sem repetir pedidos de aprovação cobertos pelo ciclo.
4. Diante de bloqueio técnico, risco de perda, dependência sem prova ou decisão humana necessária, preservar evidências e interromper a ação afetada. Continuar apenas tarefas independentes autorizadas. Ao retomar, reler o checkpoint e confrontá-lo com o estado efetivo antes de agir.
