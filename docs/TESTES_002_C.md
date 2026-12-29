# 002-C · Depuração na visualização do AFM-3000 ou SGL-3000

**28/12/2026 · Codex e operador · [Issue #16](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/16) · [PR #18 Draft](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/18).** Ensaio acompanhado encerrado por REC-01. C05 reprovado. Etapas dependentes bloqueadas.

## Conferência prévia da loja 01 em 29/12/2026

**Autorização específica recebida** para Visualizar NF no SGL-3000 com a [preparação de 28/12](RETOMADA_002_C_LOJA_01.md) em `b5e833b45a78901c9a6bbb66aa7bf5760a26477f`. Somente PRODUTO 1 para PRODUTO TESTE BETA na massa sintética. **Ensaio não iniciado.** A pasta da loja não estava vazia. Não houve criação de controle, abertura de XML operacional, movimentação de arquivo preexistente, acionamento do emissor, OK, alteração de configurações ou transmissão pelo agente.

### Evidências da conferência

- Horários de Brasília. Por volta das 10h26 estavam abertos o monitor 01 e o AFM. O SGL não estava presente. Após a preparação pelo operador, às 10h28 o SGL e o monitor estavam na mesma sessão. O AFM já não aparecia no inventário. A enumeração passiva de janelas identificou SGL0525 e SGL0502B. Nenhuma janela visível com título ATIVO foi detectada. Os prefixos SHA-256 de SGL0525, SGL0502B e ACBrMonitor coincidiram com os da [investigação](INVESTIGACAO_002_C_NFEPROC.md). A presença dos módulos não prova autoria do XML.
- ACBrMonitorPLUS01 1.4.0.531, modo TXT ativo e modo TCP inativo na configuração consultada. Entrada e saída na base esperada. Indicador WebService compatível com HML registrado anteriormente. Sem confirmação pelo título do monitor. HML não impede transmissão. Havia metadados de ENT.TMP e SAI.TXT, sem leitura do conteúdo ou comprovação de fila vazia. Nenhum endpoint TCP ou UDP dos dois processos na consulta pontual. Não houve sonda de uma visualização.
- Verificações nativas DirectoryAt e Permissions aprovadas para a base, XML e TEMPOR e ControlAbsent aprovado. Get-ChildItem com Force e Directory.EnumerateFileSystemEntries detectaram duas entradas XML, inclusive na reconferência às 10h31. Cada uma com 5122 bytes e horários do dia anterior às 18h00min04s e 18h01min40s. O exame foi limitado aos metadados. Esses dados não provam identidade, origem ou condição de descarte. A pasta deve estar efetivamente vazia antes de armar. Não apagar, mover ou renomear entradas para cumprir a condição.
- O operador confirmou o SGL aberto e pronto. Reserva entre lojas, ausência de fila e conferência integral da massa atual não foram declaradas individualmente. Revalidar antes de qualquer início. Não transformar autorização em comprovação das condições. O registro de RO-11 a RO-18 está na preparação. A pesquisa por identificadores literais RO-01 a RO-10 na documentação da branch não encontrou uma tabela numerada. Preservar os controles operacionais descritos em requisitos, segurança e roteiro, sem inventar equivalências de numeração.

### Resultado por critério nesta tentativa

| Critério | Estado de 29/12 | Evidência ou pendência |
| --- | --- | --- |
| C01 | Atendido para o inventário passivo | Versões, sessão, processos, janelas, modo e canais identificados. Repetir a conferência imediatamente antes de uma operação. |
| C02 | Impedido | Instalação e caminhos compatíveis. Duas entradas preexistentes impedem provar uma criação em pasta inicialmente vazia. |
| C03 | Parcial | Autorização e disponibilidade do SGL recebidas. Falta reconfirmar exclusividade, fila, HML e os dois itens sintéticos na grade. |
| C04 | Não executado | Sem controle, visualização, criação acompanhada ou pausa. |
| C05 | Não executado | Sem novo objeto identificado na sessão. Nenhum documento anterior é elegível. |
| C06 | Não executado no emissor | Prova de concorrência exclusivamente em TEMP. Sem edição ou evidência de releitura operacional. |
| C07 | Não executado | Nenhum controle criado, retirado ou OK solicitado. |
| C08 | Não executado | Sem prévia, resposta final ou cobertura de comunicação da operação. Não inferir ausência de envio por outros processos. |

### Prova complementar de concorrência

A [prova isolada](../tests/002-C/Testar-Concorrencia01.ps1) examinou especificamente o intervalo entre a última conferência e a substituição, não coberto pelas 221 verificações anteriores. Aquelas suítes não foram repetidas. Execução local Windows x64, PowerShell 7.7.1, mesmo volume NTFS da estação, em diretórios descartáveis exclusivos. Sem argumentos de caminho. O corpo executado em memória foi comparado com o script versionado. Para reprodução isolada usar `pwsh -NoProfile -File tests/002-C/Testar-Concorrencia01.ps1`.

| Caso | Resultado |
| --- | --- |
| CC01 | Aprovado. Descarte da transação artificial deixou o destino original intacto. |
| CC02 | Aprovado. Confirmação da troca com identidade e bytes da proposta, cópia externa intacta. |
| CC03 | Aprovado. Objeto diferente contendo os mesmos bytes recusado antes da troca. |
| CC04 | Aprovado. Alteração concorrente dos bytes do destino detectada e preservada. |
| CC05 | Aprovado. Proposta adulterada recusada. |

Em CC01 e CC02, aberturas independentes para escrever e tentativas de renomear ou excluir foram recusadas após a conferência dos dois objetos e novamente no destino antes da confirmação. Um leitor externo observou o original antes da confirmação. A primeira medição desse leitor falhou por compartilhamento incompatível. Foi corrigido somente o compartilhamento do leitor de teste e os cinco casos passaram. Não foram identificados diretórios residuais das provas na conferência final.

A prova utilizou [MoveFileTransactedW](https://learn.microsoft.com/en-us/windows/win32/api/winbase/nf-winbase-movefiletransactedw) somente em TEMP. A Microsoft recomenda alternativas ao NTFS transacional e alerta sobre disponibilidade futura. Não se incorporou essa técnica ao aplicativo ou ao fluxo operacional. A prova não atesta direitos sobre o destino real, compatibilidade com o emissor, proteção contra todos os agentes concorrentes ou recuperação operacional. Antes de gravar é indispensável demonstrar a proteção por identidade e bytes do original, proposta e backup da mesma sessão até a troca. Nunca substituir por caminho desprotegido. A volta atrás de uma transação artificial não é cancelamento da operação no SGL.

**Retomada.** A autorização recebida permanece registrada. Aguardar a condição de pasta vazia sem manipular preexistentes. Revalidar C01 a C03, a grade, a exclusividade e o acompanhamento até a resposta final do monitor. Preservar a [recuperação assistida](SECURITY.md#encerramento-e-recuperação), a revisão DT-C05-01 e a suspensão da integração e da 002-D.

## Preparação da retomada na loja 01

**Registro da preparação de 28/12.** A [revisão DT-C05-01 e as regras RO-11 a RO-18](RETOMADA_002_C_LOJA_01.md) aplicam-se ao instrumento de ensaio sintético. Os 221 casos de preparação e regressão passaram. A pasta continha duas amostras na conferência. Ambas permaneceram somente em leitura. A confirmação específica chegou em 29/12. Persistem as condições impeditivas acima.

## Investigação posterior do envoltório

O [relatório técnico de 28/12](INVESTIGACAO_002_C_NFEPROC.md) correlaciona os dois registros da loja 01 com o log, os componentes presentes, os XSD e o código de referência do monitor. A hipótese mais forte é uma representação de trabalho preparada pelo SGL para a prévia. A [DT-C05-01](INVESTIGACAO_002_C_NFEPROC.md#dt-c05-01--proposta-para-decisão-técnica) não altera os critérios em vigor. E01 a E20 passaram com fragmentos em memória, preservada a recusa do envoltório. **O roteiro abaixo está suspenso enquanto as condições iniciais não forem cumpridas. Não visualizar nem armar o controle.**

## Roteiro único para o operador

1. **Depois da confirmação específica**, reservar a estação e o controle entre lojas, sem fila. Pode usar a mesma nota sintética na loja 01. Conferir dois produtos, quantidades, valores e totais, `PRODUTO 1` uma única vez e BETA ausente. Aguardar a pasta vazia e a orientação do técnico. Não apagar arquivos nem criar DEBUG.
2. **Só após a confirmação do técnico de que o controle próprio foi criado**, escolher uma vez **Visualizar NF** em HML. Se a tela oferecer emissão ou envio, não prosseguir.
3. **Parar no primeiro alerta de SGL0502B.** Confirmar título ATIVO, mensagem RENOMEANDO ARQUIVO e botão OK. Avisar o técnico sem clicar. Manter a pausa para revisão e conferência da retirada do controle próprio. Se o alerta diferir, informar a divergência sem confirmar.
4. **Somente após a confirmação explícita do técnico no fluxo normal**, clicar pessoalmente uma vez em **OK** no primeiro alerta. Conferir `PRODUTO TESTE BETA` na prévia da mesma nota. Informar o resultado terminal, inclusive eventual erro, aviso ou indicação de envio. Não confirmar outras ações automaticamente.

**Se surgir uma divergência**, manter a pausa se ainda existir e informar o estado ao técnico. Aplicar [REC-01 ou REC-02](SECURITY.md#encerramento-e-recuperação) conforme o arquivo e o controle verificados. A operação iniciada deve chegar ao término mesmo sem a edição. Não há cancelamento intermediário. Não fechar à força, parar serviços ou apagar arquivos por iniciativa própria.

## Conferência após a correção da quantidade

**28/12/2026 · Loja 01 · leitura autorizada de amostra sintética preexistente.** O operador esclareceu que havia omitido a quantidade na primeira tentativa. Informou ter corrigido a quantidade, reaberto o SGL, incluído um segundo produto e realizado nova visualização. A geração das 12h38 ocorreu fora do acompanhamento. A conferência posterior não permite determinar o estado desse arquivo no primeiro alerta.

Na consulta das 12h39, a instância do SGL tinha mudado. Havia um XML com metadados diferentes da primeira execução. A entrada anterior já não era identificável pelos metadados registrados. Não foi possível estabelecer se houve substituição, exclusão ou mudança de nome. O agente não realizou essas operações. Após confirmação do escopo pelo operador, foram feitas leituras compartilhadas por handle, sem seguir redirecionamento, com identidade e bytes iguais em cada par. Tamanho e horário de gravação permaneceram estáveis nas verificações. Nenhuma criação de DEBUG ou solicitação de visualização pelo agente nessa conferência.

| Verificação | Observado |
| --- | --- |
| Documento | Modelo 55, tpAmb de homologação, um grupo de 44 dígitos e sufixo esperado. Id interno coerente com o nome. |
| Produtos | Dois elementos det com números de item distintos, duas descrições e duas quantidades comerciais positivas. Um único `PRODUTO 1` com quantidade positiva. BETA ausente. A quantidade exata não foi comparada com a grade do emissor. |
| Estrutura | Raiz nfeProc sem namespace, NFe e infNFe internas no namespace esperado. Sem sinais de assinatura XML ou protocolo nas consultas. O envoltório mantém o bloqueio. |
| Alcance | A inclusão dos produtos foi constatada na nova amostra. Não se observaram a pausa, a prévia nem os canais durante sua geração. Não classificar como uma segunda execução acompanhada, edição ou prova de ausência de envio. |

O [analisador](../tests/002-C/Medir-AmostraVisualizacao.ps1) agora distingue quantidade positiva, zero, ausente, produto ausente ou resultado inconclusivo para a descrição original de MAS-01. Verifica o qCom no mesmo prod da descrição sem retornar o valor. Esse diagnóstico não autoriza alteração e não recalcula valores. Reutilizados os comandos dos [instrumentos parametrizados](#instrumentos-parametrizados) para Testar-Mas01 e Testar-AmostraVisualizacao. Em Windows x64, PowerShell 7.7.1, Codex confirmou 45/45 no perfil 01, 20/20 no 04 e 25/25 do analisador. M31 a M45 cobrem ausência, zero, quantidade ambígua, associação ao produto correto, múltiplos itens, namespace, preservação do bloqueio e recusa de alteração adicional. Sem diretório residual de MAS-01 em TEMP.

**Pendência atual.** Identificar se há uma etapa da visualização que produza um XML completo, sem proteção e anterior à assinatura. Preservar esta amostra, não retirar o envoltório e não repetir a operação sobre o mesmo destino. A primeira execução e a matriz abaixo mantêm seus resultados históricos.

## Visualização acompanhada na loja 01

**28/12/2026 · MAS-01 · horário de Brasília.** Ao retomar o cenário da loja 04, Get-Process e Get-CimInstance identificaram o único monitor na instalação 01. A divergência impediu o acionamento na 04. O responsável alterou explicitamente o ensaio para a loja 01. A 04 continua como histórico e regressão sintética. Não houve troca automática de loja no editor.

| Hora | Evidência observada |
| --- | --- |
| 12h24 a 12h27 | SGL 1.0.0 e monitor 1.4.0.531 na mesma sessão, instalação 01 e diretórios convencionais confirmados. SGL0525 identificada por título, sem leitura da grade pelo agente. Operador confirmou o produto uma vez, BETA ausente, botão disponível, reserva exclusiva e ausência de fila. Verificações nativas da 002-B aprovadas. Pasta XML vazia, controle e canais consultados ausentes. |
| 12h27min34s a 12h27min57s | Observação ativa antes do acionamento. Revalidados processos, configuração, controle e diretórios. Criado DEBUG vazio por criação exclusiva. Mantido o handle original. Nenhuma interação automatizada com janelas. |
| 12h28min30s | Após a solicitação de visualização ao operador, uma criação de XML e uma notificação de alteração. O instante exato do clique não foi capturado. Nome com 44 dígitos e sufixo `-nfe.xml`, sem grupo independente de 35. Parte numérica coerente com o Id interno. |
| 12h28min39s em diante | Operador confirmou a primeira pausa. Observadas janelas adicionais do SGL e indicação de HML. Leituras locais por handle sem seguir redirecionamento, um vínculo, pares estáveis por identidade e comparação integral de bytes. XML lido até o fim. Modelo 55 e tpAmb igual a 2. Sem item ou descrição. Nenhuma edição ou cópia para substituição. |
| 12h32min03s | Após confirmação expressa do operador para REC-01, revalidados pausa, metadados e posse. Retirada manualmente comandada do único controle próprio pelo handle original. Ausência confirmada por ControlAbsent. A janela continuou aberta. Só então foi solicitado OK manual. |
| 12h32min37s a 12h33min29s | Mudança nas janelas do SGL e do monitor. O operador confirmou a prévia após o OK, sem PRODUTO 1, BETA, erro ou indicação de envio. Releitura com o mesmo resultado estrutural e mesmos metadados. Controle ausente, arquivo preservado. Observação encerrada. |

**Causa da recusa.** A raiz era `nfeProc` sem namespace. Dentro dela havia uma NFe e uma infNFe. Não havia `det`, `prod`, `cProd` ou `xProd`. O único nome iniciado por det era `detPag`, de pagamento. A abertura completa pelo parser não comprova completude da nota. Nenhum elemento de assinatura XMLDSig, Signature, SignatureValue, protNFe, infProt ou nProt foi encontrado. O envoltório mantém o bloqueio de segurança. Sua presença não demonstra assinatura ou autorização. Não houve validação fiscal nem determinação da causa da falta do produto.

**Ambiente e comunicação.** A leitura compartilhada do INI indicou o código de homologação na seção WebService, coerente com a confirmação do operador, o título e o XML. O [manual do monitor](https://acbr.sourceforge.io/ACBrMonitor/WebServices.html) descreve a configuração do destino. Não confundir o [código do INI com o da nota](https://www.projetoacbr.com.br/forum/profile/2488-hintz/content/page/3/?type=forums_topic_post). Nenhum comando fiscal foi emitido pelo agente. A sonda terminou sem falha, com 766 amostras, intervalo máximo medido de 1015 ms, um descendente observado e 15 notificações em canais. Houve arquivo de saída durante a pausa. Não houve leitura do conteúdo dos canais. Nenhum ponto TCP ou UDP dos processos acompanhados apareceu nas amostras. Atividades breves e filas internas podem escapar. Não foi possível excluir transmissão por evidência independente.

**Limitação do supervisor de ensaio.** A rotina normal de retirada reutilizava as condições iniciais de repouso. Eventos nos canais e um descendente impediam usar esse percurso. A REC-01 foi conduzida separadamente após confirmação do operador. Por diagnóstico local do próprio processo PowerShell de teste, o técnico recuperou a referência ao objeto ainda aberto, conferiu sua identidade, o arquivo vazio, a pausa e o destino sem alteração e solicitou a retirada pelo mesmo objeto. Não houve exclusão por caminho, depuração do SGL ou do monitor, ou liberação automática. Não contar como aprovação da rotina normal. Antes de repetir, separar a verificação inicial da recuperação assistida e testar os dois percursos com atividade simulada.

**Correção posterior em teste.** O [parecer da sonda](../tests/002-C/Avaliar-Sonda.ps1) distingue início, revisão e REC-01. Atividade anterior ao início suspende o ensaio. Depois do acionamento exige-se conferência de processos e canais. Na recuperação, o parecer exige pausa, original e decisão confirmados antes de orientar a conferência da posse. Não há retirada automática. Os testes F08 a F16 reproduzem a decisão com contagens simuladas e objeto real em TEMP, incluindo bloqueios por rede e criação ambígua. O12 e O13 conferem atividade no início e sonda encerrada. Novas execuções dos scripts de posse e observação passaram em 16/16 e 13/13. O percurso assistido ainda precisa ser acompanhado na estação em eventual novo ensaio.

**Próximo ensaio.** Preservar o arquivo desta sessão e toda entrada anterior. Só iniciar com destino distinto comprovado e item efetivamente incluído. Não inventar produto ausente, reconstruir o documento, remover o envoltório ou enfraquecer a validação para viabilizar C06. Caso se repita o formato incompatível, identificar a etapa em que o emissor disponibiliza o documento completo antes de propor outra intervenção.

### Instrumentos parametrizados

Os [perfis de teste](../tests/002-C/Massas-Mas01.psd1) limitam os pares autorizados. Passar `-Loja 01` ou `-Loja 04` ao comparador e à análise com `-Mas01`. Na 01 a substituição acrescenta nove bytes UTF-8. Comparar a proposta integral com a única troca prevista. Exigir ambiente HML inequívoco no XML padrão. O diagnóstico por nome local permite compreender uma recusa, sem autorizar gravação. O perfil 04 só reproduz os testes anteriores.

```powershell
pwsh -NoProfile -File tests/002-C/Testar-Mas01.ps1 -Loja 01
pwsh -NoProfile -File tests/002-C/Testar-Mas01.ps1 -Loja 04
pwsh -NoProfile -File tests/002-C/Testar-AmostraVisualizacao.ps1
pwsh -NoProfile -File tests/002-C/Testar-PosseTemporaria.ps1
pwsh -NoProfile -File tests/002-C/Testar-Observacao.ps1
```

Em 28/12, Windows x64 e PowerShell 7.7.1, Codex executou M01 a M30 da 01 (30/30), M01 a M20 da 04 (20/20), V01 a V25 (25/25), F01 a F07 (7/7) e O01 a O11 (11/11). M21 a M30 verificaram extensão, HML ausente, duplicado, contraditório ou de produção, texto parcial, perfil incorreto, byte adicional, envoltório e sinal de assinatura. V20 a V25 distinguiram pagamento, itens, proteção, ambiente e diagnóstico indisponível. Dados artificiais em memória e TEMP. Os testes compartilhados não devem ser somados como critérios novos. As regressões após a pausa complementam o diagnóstico e não substituem a observação original.

## Reavaliação em 28 de dezembro

**Estação atual, 28/12/2026, a partir das 12h05 de Brasília.** O responsável esclareceu [REC-01, REC-02 e MAS-01](REQUIREMENTS.md#recuperação-e-massa-do-ensaio). Essas decisões substituem as pendências de definição de recuperação e de escolha de textos de 23/12. As medições anteriores continuam históricas.

Get-Item, Get-ChildItem, Get-Process, Get-CimInstance e Get-Service localizaram os executáveis instalados do gerenciador SGL 1.0.0 e do monitor 1.4.0.531. Não foram encontrados processos candidatos nas sondagens nem serviço correspondente pelo nome consultado. A pasta XML estava vazia. Nenhum controle ou canal padrão nas bases examinadas. O INI consultado em leitura compartilhada ainda indica nomes relativos de entrada e saída. A localização efetivamente usada pelo processo permanece por conferir.

As consultas da 002-B na DLL Release local passaram em DirectoryAt e Permissions na base do monitor, XML e TEMPOR, e em ControlAbsent. Disco local NTFS. Essas verificações não reservam as pastas nem garantem direitos sobre um XML futuro. Nenhum arquivo de prova foi criado nesses locais.

**Decisão antes de armar.** A conclusão sem edição é compatível com a visualização informada se o original estiver íntegro e o operador conseguir manter a pausa e acompanhar a mesma operação sem envio. Após gravação, comprovar a versão persistida. Em falha, cessar intervenções automáticas e aplicar a [conduta por estado](SECURITY.md#encerramento-e-recuperação). Não depender de restauração para prosseguir. Sem o SGL e o monitor ativos, não foi possível associar os processos à sessão reservada, verificar o estado do emissor e das filas ou iniciar a observação da operação. Não criar DEBUG com base apenas nas pastas existentes. Não houve início de visualização ou interação automatizada.

### Verificação de MAS-01

Em Windows x64, PowerShell 7.7.1, executar na raiz da árvore funcional.

```powershell
pwsh -NoProfile -File tests/002-C/Testar-Mas01.ps1
pwsh -NoProfile -File tests/002-C/Testar-AmostraVisualizacao.ps1
pwsh -NoProfile -File tests/002-C/Testar-PosseTemporaria.ps1
pwsh -NoProfile -File tests/002-C/Testar-Observacao.ps1
```

O [comparador](../tests/002-C/Comparar-Mas01.ps1) recebe somente bytes de duas amostras já identificadas. Exige um alvo literal único em det/prod/xProd no namespace previsto, o outro marcador ausente e igualdade byte a byte com a única substituição autorizada. O [analisador](../tests/002-C/Medir-AmostraVisualizacao.ps1) usa a opção `-Mas01` para classificar o marcador. A comparação cobre a representação em UTF-8 testada, sem reserialização. Não comprova validade fiscal, completude da nota, releitura pelo emissor ou autorização para gravar.

| IDs | Verificação e resultado em 28/12, Codex |
| --- | --- |
| [M01 a M14, M18 a M20](../tests/002-C/Testar-Mas01.ps1) | 17/17 em memória. Aceitou só a troca prevista nos exemplos de um e vários produtos. Recusou ausência de alteração, alterações adicionais, campo ou marcador ambíguo, proteção, truncamento e DTD. |
| M15 a M17 | 3/3 no Windows em TEMP exclusivo. Backup com hash igual. Substituição recusada por compartilhamento, código 32, e destino com hash original. Depois de retirar o bloqueio artificial, substituição e releitura corretas, backup preservado. |
| V01 a V19, F01 a F07 e O01 a O11 | Regressões dos instrumentos anteriores com 19/19, 7/7 e 11/11 aprovados, respectivamente. O08 a O11 usam tabelas simuladas. Sem diretórios residuais desses testes na consulta a TEMP. |

A primeira tentativa de M16 encontrou argumento de caminho vazio antes de exercitar o bloqueio. O PowerShell converteu `$null` em texto vazio. O teste passou a usar `[NullString]::Value` no terceiro parâmetro de File.Replace, pois a cópia já havia sido criada separadamente. A nova execução chegou ao erro de compartilhamento esperado. Não foi ensaiada restauração após falha parcial. Não repetir tentativas automaticamente no emissor.

## Relato operacional e alcance

Segundo o responsável, a presença de `C:\TEMPOR\DEBUG.txt` vazio antes de visualizar faz o **emissor** apresentar alertas. O XML temporário já estaria disponível no primeiro alerta, em `C:\ACBrMonitorPLUSNN\XML\`, com um grupo de 35 dígitos no nome e extensão .xml. O operador mantém a pausa durante a edição. Após a retirada do controle próprio, o OK manual permitiria continuar. A visualização usaria a mesma pasta da emissão sem transmitir à SEFAZ. Essa informação identifica o modo permitido e as hipóteses a testar. Não demonstra o comportamento real nem define o ambiente fiscal configurado.

O emissor coordena o fluxo informado. Atribuir cada evento ao processo de fato observado. Não presumir que o ACBrMonitorPLUS pausa, relê ou retoma. O inventário anterior de INIs continua pertinente para concorrência. Não substitui o caminho aprovado na 002-B. A simulação do R03 não cria o controle e não serve como acionamento da 002-C.

### Conferência posterior do nome informado

Em 23/12/2026 o responsável indicou a loja, a pasta padrão correspondente e um arquivo atribuído a uma visualização anterior. Confirmou disponibilidade do operador. Em leitura, o executável do monitor ativo pertencia à instalação indicada. A pasta XML era local e convencional. O único XML na raiz correspondia exatamente ao nome informado. Havia dois processos associados ao SGL e um monitor. As sondagens não encontraram o controle nem os arquivos de canal nas bases consultadas. A presença dos processos não identifica quem produziu o arquivo nem demonstra exclusividade.

**Formato observado em uma entrada preexistente** — um grupo de **44 dígitos** seguido de `-nfe.xml`, sem grupo independente de 35. Este exemplo diverge da hipótese inicial. Não validar uma chave por comprimento nem impor esse padrão a outros arquivos. Não foram coletados o conteúdo, o hash do documento ou os dígitos para publicação. A geração e o estado no primeiro alerta ainda não foram observados.

Incluir a entrada na linha de base antes de novo ensaio. Não abrir, remover, renomear ou alterar o arquivo preexistente. Não usá-lo como massa sintética por inferência. Se a operação puder sobrescrevê-lo, utilizar outra massa sintética autorizada com destino distinto e comprovado ou manter o ensaio bloqueado.

## Critérios revisados e evidências exigidas

| ID | Prova mínima na estação | Situação após o esclarecimento |
| --- | --- | --- |
| C01 | Conferir versões, instâncias, processos e canais antes de iniciar. | Aprovado para o inventário. SGL e um monitor correspondente. |
| C02 | Vincular a loja, o emissor e o diretório convencional. Verificar consumidores e redirecionamentos. | Aprovado para a sessão 01. Diretórios conferidos, pasta inicialmente vazia e uma criação correlacionada à visualização. Não identifica o processo gravador isoladamente. |
| C03 | Confirmar reserva, massa sintética, visualização, operador, acompanhamento e recuperação. | Atendido para iniciar. Grade e exclusividade confirmadas pelo operador, HML coerente e sonda ativa. A presença do produto no XML falhou em C05. |
| C04 | Observar geração e pausa no primeiro alerta antes da assinatura. | Parcial. Primeiro alerta mantido com XML disponível e sem elementos de assinatura. Ordem exata no emissor e fase anterior à assinatura não demonstradas. |
| C05 | Comprovar origem, padrão, completude e estado sem proteção. | Reprovado na sessão acompanhada. [Perfil sintético preparado](RETOMADA_002_C_LOJA_01.md#dt-c05-01-revisada). Nenhuma amostra preexistente comprova o estado no alerta ou permite edição. |
| C06 | Revisar, alterar uma descrição e demonstrar consumo da nova versão após C07 e C08. | Não executado por C05. O comando recebe um caminho e há carga de arquivo no código de referência. Falta provar o consumo de bytes alterados no executável instalado. |
| C07 | Conferir posse, retirar controle próprio, observar pausa, OK manual e retomada. | Parcial. REC-01 observada até a prévia com retirada assistida e ausência confirmada. Falta o percurso normal após alteração. |
| C08 | Confirmar BETA na mesma prévia e ausência de transmissão em toda a operação. | Não comprovado. Prévia sem os dois textos. Não apareceu envio no trecho examinado. A primeira sonda terminou 15 segundos antes da resposta de impressão e não exclui transmissão. |

## Preparação do ensaio acompanhado

**23/12/2026 · Codex · estação atual, Windows x64, PowerShell 7.7.1.** Autorização específica para acompanhar somente a visualização no SGL-3000 da loja indicada. Não executar o AFM nem comandos fiscais. Preservar todos os arquivos anteriores. A raiz XML que antes continha um arquivo estava vazia na nova consulta. A quantidade de processos do SGL passou de dois para um. Desconhecemos a causa dessas mudanças. A sessão anterior não constitui linha de base da próxima.

O monitor ativo estava na instalação confirmada. O gerenciador do SGL e o monitor compartilhavam a sessão do Windows. Sem redirecionamento observado nas pastas examinadas, sem controle comum e sem arquivos de canal nas bases consultadas. O responsável garantiu exclusividade. A conferência local é pontual e precisa ser renovada.

**Sondagem em repouso, 17h15min26s a 17h15min31s, horário de Brasília.** A [sonda passiva](../tests/002-C/Observar-Visualizacao.ps1) acompanhou a raiz XML da loja e os nomes ENT.TXT e SAI.TXT em quatro bases do monitor e na do SGL. Nove coletas, maior intervalo medido de 950 ms incluindo a primeira coleta. Sem eventos nesses arquivos, descendentes identificados, conexões TCP ou pontos UDP observados nos processos acompanhados. Nenhum acionamento. Sem leitura de XML, comandos ou retornos operacionais.

Para repetir, usar uma tabela sincronizada vazia por sessão e iniciar a sonda em Start-ThreadJob com os parâmetros PastaXml, Bases, Raizes (IDs dos processos) e Estado, nessa ordem. Verificar a primeira amostra antes da ação. Registrar o resumo em cada transição. Incluir a operação inteira até a prévia e conferência final. Sinalizar Estado.Parar, aguardar o término e conferir Estado.Encerrado, Resumo.Falha, RaizAusente, contagens e intervalos. Falha, perda de processo ou evento ambíguo exigem interrupção e avaliação. Usar só pastas locais previamente conferidas.

**Cobertura.** FileSystemWatcher recebe notificações de nomes e gravações, sem identificar o autor, o conteúdo ou leituras. Eventos podem se repetir ou se perder. Get-CimInstance identifica descendentes por amostragem. Um PID reutilizado pode causar atribuição indevida. Get-NetTCPConnection e Get-NetUDPEndpoint mostram pontos de rede, sem identificar operação ou destino fiscal. Processos breves, caminhos não cobertos, filas internas e conexões entre coletas podem escapar. O log Security estava sem acesso, Sysmon indisponível na consulta e o canal operacional DNS desativado. Não houve mudança de configuração. Correlacionar com evidências da mesma operação, inclusive comandos, retornos e filas. Na falta de cobertura suficiente manter C08 inconclusivo.

### Testes dos instrumentos

Executados na raiz da árvore de continuação em processos separados.

```powershell
pwsh -NoProfile -File tests/002-C/Testar-Observacao.ps1
pwsh -NoProfile -File tests/002-C/Testar-PosseTemporaria.ps1
pwsh -NoProfile -File tests/002-C/Testar-AmostraVisualizacao.ps1
```

| Teste | Esperado e observado | Resultado |
| --- | --- | --- |
| [O01 a O07](../tests/002-C/Testar-Observacao.ps1) | Pasta exclusiva inicialmente sem eventos. Detectadas criação, alteração, renomeação, exclusão e atividade nos dois canais artificiais. Saída sem nomes da massa. Pasta inexistente sinalizou falha. | 7/7 no Windows |
| O08 a O11 | Tabelas simuladas associaram TCP ao descendente e UDP à raiz, ignoraram outro PID, sinalizaram ausência da raiz e falha de consulta. | 4/4 simulados, sem envio |
| [F01 a F07](../tests/002-C/Testar-PosseTemporaria.ps1) | Arquivo vazio em TEMP exclusivo. Conferidos volume, índice, tamanho e vínculo único. Segunda criação, escrita e exclusão concorrentes recusadas. Retirada pelo handle original e ausência confirmadas. Fechar sem retirar preservou o arquivo. Handle encerrado recusado. | 7/7 no Windows |
| [V01 a V19](#verificação-do-instrumento-de-c05) | Regressão da análise de nomes e bytes sintéticos. | 19/19 em memória |

Na preparação de F01 a F07, uma constante ocultou o tipo Directory e impediu a compilação do ensaio. Renomeada para BackupSemantics antes da rodada aprovada. Nenhuma pasta residual dos ensaios detectada em TEMP. O teste F não aceita caminho operacional. Não demonstra compatibilidade do compartilhamento com o SGL ou posse em sessão real. Os resultados acima não aprovam C04 a C08 e não alteram a contagem da 002-B.

## Coleta técnica do ensaio mínimo

**Antes do acionamento.** Repetir as sondagens e validar a reserva com o operador. Registrar o conjunto inicial de arquivos apenas por metadados locais, sem abrir XMLs preexistentes. Preparar observação da pasta, dos processos, das filas de envio e da rede antes de visualizar. Usar exclusivamente MAS-01. Confirmar que BETA não consta na massa antes da alteração. Não mudar identificadores, valores ou tributos.

**Controle.** Confirmar TEMPOR local sem redirecionamento. Criar vazio por criação exclusiva, sem truncar ou substituir. Se já existir, se houver corrida ou consulta inconclusiva, parar. Registrar identidade de volume e arquivo, conservar o vínculo com o objeto criado e verificar que o emissor pode consultá-lo. Não depender apenas de nome, tamanho, horário ou proprietário Windows. Se a posse não puder ser garantida até a remoção, não criar o controle. A aplicação da 002-B permanece somente para consulta.

**Primeiro alerta.** Correlacionar um único arquivo novo com a ação, a loja, a janela e a massa. Nenhuma escolha pelo arquivo mais recente. Divergência, mais de um candidato, evento perdido ou origem desconhecida impedem abrir ou alterar. Conferir a identidade do objeto, conclusão da escrita, leituras estáveis com mesmo hash, XML íntegro até o fim e conteúdo compatível com os itens e totais esperados da massa sintética. Confirmar que o alerta permanece aberto. Instabilidade, XML parcial, assinatura, protocolo, autorização ou estado inconclusivo impedem editar. Ausência de assinatura no arquivo observado precisa ser relacionada à sequência do emissor para sustentar C04.

**Nome.** Em evidência local restrita, registrar a extensão, os comprimentos dos grupos contíguos de algarismos ASCII e a presença de prefixo ou sufixo. Distinguir um grupo de 35 de um nome composto só de 35 dígitos. Uma sequência de 44 não contém um grupo independente de 35 e o comprimento por si só não comprova chave fiscal. Registrar divergência sem renomear. Um nome compatível não comprova origem.

**Alteração e retomada.** Preservar original e hash em pasta temporária exclusiva fora do diretório monitorado. Comparar a edição em memória com o original e revisar exatamente uma descrição sintética. Revalidar a sessão, o arquivo e o estado sem proteção antes da gravação. Exigir substituição segura, releitura integral e confirmação de que só o campo previsto mudou. Não liberar se falhar. Revalidar o vínculo do controle e retirar pelo próprio objeto da sessão, sem janela de troca entre conferência e exclusão. Se o nome voltar a existir, não remover novamente. Registrar separadamente a retirada, a situação do alerta, o OK **manual** e a retomada. Retomada antecipada ou alerta inesperado invalida a sequência proposta.

**Resultado.** Correlacionar o consumo da nova versão com a prévia da mesma sessão exibindo o marcador exclusivo, ausente na entrada e sem outra fonte de alteração. A releitura do técnico não demonstra consumo pelo emissor. Verificar modo, comandos e retornos pertinentes, filas e atividade dos processos envolvidos, inclusive filhos e monitor, até o fim da visualização. Não provocar envio para testar. Se houver lacunas de observação, manter ausência de transmissão inconclusiva. Não extrapolar resultados da auditoria do editor R03 para o emissor.

**Registro por sessão.** Usar identificador sintético, data e hora local, operador, emissor e versões, associação conferida, evidência de exclusividade, ID, esperado, observado, resultado, limitações e referência local de evidência. Ordenar criação, visualização, alerta, leitura, edição, verificação, retirada, OK e prévia. Manter nome real, hashes de documentos, dados operacionais, capturas e logs fora do GitHub. Não registrar execução em AFM e SGL a partir de um ensaio de apenas um deles.

## Verificação do instrumento de C05

Para metadados, usar `-SomenteNome` com o nome local sem caminho, sem passar bytes. O indicador `Formato44NFe` exige exatamente 44 dígitos ASCII e sufixo `-nfe.xml`, sem distinguir maiúsculas. É descritivo e não seleciona o arquivo. Nessa modalidade, a leitura consta como não solicitada e os campos de tamanho, estrutura e proteção ficam nulos. Reservar `-Amostra` exclusivamente a bytes sintéticos já autorizados e vinculados.

O [instrumento de observação](../tests/002-C/Medir-AmostraVisualizacao.ps1) recebe nome sem caminho e bytes de uma amostra sintética já identificada, somente em memória. Não procura arquivos, edita, grava, remove controle ou interage com janelas. Usa System.Xml com DTD proibida, resolução externa desativada e limite local de 16 MiB. Relata indicadores mínimos de estrutura e proteção. Não comprova origem, validade fiscal, esquema completo, ausência de assinatura externa ou completude do processamento.

Comando executado em PowerShell 7.7.1 na raiz da árvore de continuação.

```powershell
pwsh -NoProfile -File tests/002-C/Testar-AmostraVisualizacao.ps1
```

Em 23/12/2026 o Codex executou os [15 controles artificiais](../tests/002-C/Testar-AmostraVisualizacao.ps1), todos aprovados. V01 a V05 e V14 distinguiram nome simples, prefixo, extensão, grupos de 35, 36 e 44 dígitos. V06, V07 e V15 recusaram truncamento, DTD e raiz adicional. V08 e V09 detectaram sinais de assinatura ou protocolo. V10 a V12 distinguiram estrutura incompleta, modelo diferente e amostra vazia. V13 conferiu que a saída não reproduz o nome ou o conteúdo do exemplo. Nenhum resultado conta como execução de C04 a C08 ou como regressão da 002-B.

Na rodada complementar de 23/12, Codex executou o mesmo comando no PowerShell 7.7.1 com **19/19 aprovados**. V16 a V19 verificaram o novo formato sintético, ausência de leitura e de reprodução dos dígitos, sufixos e variantes recusadas. V01 a V15 passaram novamente. A aplicação de `-SomenteNome` à entrada indicada registrou grupo 44 e sufixo correspondente. Não somar rodadas nem registrar esse resultado como aprovação integral de C05.

## Histórico anterior ao esclarecimento

O registro abaixo corresponde ao levantamento inicial em 23/12. O roteiro e a matriz acima substituem as condições de retomada anteriores.

A estação atual é o único ambiente autorizado. Windows Professional 26H2 x64 26300.10251, usuário sem elevação. Branch `feature/002-c-homologacao-acbr`, base interna `acb8333068875e2d0657f39cabd0a9a5a863357a`. A [configuração da 002-B](VALIDACAO_002_B_ESTACAO.md) foi validada para consulta e simulação. O inventário compara as instalações sem depender da seleção automática da loja, sem executar o editor para emitir e sem usar os diretórios fiscais para teste.

### Resultado histórico por critério

| ID | Esperado | Observado em 23/12 | Resultado |
| --- | --- | --- | --- |
| C01 | Identificar programas, versões, modos configurados e processos | Quatro instalações com EXE e INI. Duas de versão 1.4.0.531 e duas de 1.4.0.259. As quatro configuradas para TXT e sem modo TCP. Um processo na verificação da 002-B e nenhum nas novas consultas da 002-C. | Aprovado para inventário |
| C02 | Comprovar separação do contexto e dos destinos | Três configurações apontam PathNFe para a mesma base, usada pelo monitor anteriormente ativo. A quarta aponta para fora das quatro bases. Os nomes de entrada e saída são relativos. O controle é compartilhado. | Parcial. Segregação não comprovada |
| C03 | Comprovar fluxo de teste isolado com emissor, monitor, controle e nota sintética, sem transmissão | Nenhum modo assim foi confirmado. A ausência momentânea de processos ou arquivos de controle não garante exclusividade. | Bloqueado por risco operacional e fiscal |
| C04 | Pausa efetiva antes da assinatura | Sem acionamento do emissor ou controle. | Não executado, depende de C03 |
| C05 | XML sintético completo, atribuível à sessão | Sem geração ou leitura de XML fiscal. | Não executado, depende de C04 |
| C06 | Releitura efetiva da mudança pelo fluxo | Sem gravação ou substituição de XML. | Não executado, depende de C05 |
| C07 | Retomada da mesma operação sem transmissão | Sem liberação de controle. | Não executado, depende de C06 |
| C08 | Confirmação do conteúdo no emissor | Sem resultado de emissor. | Não executado, depende de C07 |

### Método e limites do inventário inicial

1. Consultas locais por Get-Process, Get-Service, Get-Item e Get-ChildItem. Inspeção dos metadados de versão dos executáveis e de presença de INI nos diretórios de instalação. Nenhum serviço com o nome do monitor foi identificado. A diferença entre as leituras de processos ocorreu sem comando nosso de início ou encerramento. Revalidar sempre antes de outro ensaio.
2. Leitura compartilhada dos INIs, sem bloquear gravação ou remoção, filtrando indicadores de modo, ambiente, entrada, saída e pastas. Comparação de caminhos por normalização textual com System.IO.Path, sem seguir destinos configurados ou ler arquivos de canal. A indicação de ambiente usa código numérico. Não se inferiu autorização para teste ou garantia de ausência de envio a partir desse código.
3. ENT.TXT e SAI.TXT são nomes relativos comuns às instalações. A base efetiva de resolução do processo não foi comprovada. Não houve leitura de conteúdo, criação de comando, sondagem de porta ou chamada ao monitor. Não se pode concluir que dois processos usam o mesmo arquivo somente pelo nome relativo.
4. Os valores absolutos de PathNFe têm dois destinos distintos. Dois monitores adicionais referenciam a árvore de outra instalação. Nenhum PathNFe ou PathSalvar configurado coincide textualmente com o XML padrão do editor para a própria loja. Isso exige confirmar a pasta de depuração efetiva do emissor. Pastas de salvamento podem ter finalidade diferente da pasta de depuração. Não alterar o padrão da 002-B por inferência.
5. A estrutura AFM foi inspecionada por nomes e metadados de primeiro nível, sem executar programas. Não foi identificado um emissor de ensaio de NF-e comprovadamente sem transmissão. As duas cópias encontradas de ECFTeste não demonstram essa capacidade. Não se conclui que o recurso inexista dentro do sistema. Os INIs consultados não demonstraram que o monitor implemente por si só a pausa e a releitura.
6. O controle esteve ausente nas consultas. Conferidos destino da Junction, integridade do INI de identificação, metadados dos INIs dos monitores e descritores consultados antes e depois. Não foram modificados INIs, XMLs, Junctions, arquivos de controle, serviços, ACLs, rede ou políticas. Nenhum conteúdo fiscal, caminho de cliente, configuração bruta ou credencial integra o relatório.

**Decisão.** Não iniciar uma instalação inativa para experimentar. O compartilhamento de destinos, a falta de vínculo do controle com uma sessão e a ausência de uma barreira comprovada antes da transmissão tornam inseguro acionar o fluxo. Clonar uma configuração operacional em TEMP pode preservar referências absolutas a diretórios em uso. Não fazer essa cópia. Os testes do editor em memória não exercitam a releitura do emissor.

Consultar o [roteiro único atualizado](#roteiro-único-para-o-operador). Manter 002-D a 002-H bloqueadas até a demonstração real completa.
