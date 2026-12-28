# 002-C · Depuração na visualização do AFM-3000 ou SGL-3000

**28/12/2026 · Codex · [Issue #16](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/16) · [PR #18 Draft](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/18).** Procedimento e massa definidos. SGL e monitor ausentes na nova conferência. Criar o controle somente após confirmar C02 e C03 na sessão ativa.

## Roteiro único para o operador

1. **Preparar o SGL-3000 na loja reservada** com a massa `PRODUTO TESTE ALFA`, sem iniciar a operação. Manter a estação e o controle comuns às lojas em uso exclusivo. Avisar quando estiver pronto. Não criar o DEBUG manualmente.
2. **Só após a confirmação do técnico de que o controle próprio foi criado**, escolher exclusivamente **Visualização da NF-e** da massa combinada. Se a tela oferecer emissão ou envio, não prosseguir.
3. **No primeiro alerta, parar.** Avisar o técnico e manter a janela aberta, sem clicar em OK. Aguardar a identificação do XML, a revisão da mudança sintética e a conferência da retirada do controle próprio.
4. **Somente após a confirmação explícita do técnico no fluxo normal**, clicar pessoalmente uma vez em **OK** no primeiro alerta. Conferir `PRODUTO TESTE BETA` na prévia da mesma nota. Informar o resultado terminal, inclusive eventual erro, aviso ou indicação de envio. Não confirmar outras ações automaticamente.

**Se surgir uma divergência**, manter a pausa se ainda existir e informar o estado ao técnico. Aplicar [REC-01 ou REC-02](SECURITY.md#encerramento-e-recuperação) conforme o arquivo e o controle verificados. A operação iniciada deve chegar ao término mesmo sem a edição. Não há cancelamento intermediário. Não fechar à força, parar serviços ou apagar arquivos por iniciativa própria.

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
| C01 | Conferir versões, instâncias, processos e canais novamente antes de iniciar. Identificar o emissor efetivo. | Inventário anterior preservado. AFM e SGL presentes. Inicialmente sem processos candidatos. Depois, dois associados ao SGL e um monitor. Controle e canais consultados ausentes nos dois momentos. |
| C02 | Vincular a loja indicada pelo operador ao emissor e ao diretório convencional da instalação. Conferir ausência de redirecionamento, pasta de depuração e possíveis consumidores simultâneos. | Parcial em 28/12. Associação confirmada pelo responsável e caminhos conferidos. Aguardar processos ativos na sessão reservada e confirmar a instalação efetiva. |
| C03 | Confirmar uso exclusivo entre lojas e emissores, massa sintética autorizada, modo de visualização, observação de eventual envio, operador e recuperação segura. Criar o controle somente após essas verificações. | REC-01, REC-02 e MAS-01 definidos. Pendente a prontidão atual do SGL para concluir em visualização, reserva efetiva e observação ativa de processos, canais, filas e rede. |
| C04 | Registrar instante da solicitação, geração do XML e primeiro alerta no emissor. Observar o alerta parado e confirmar que o XML da sessão já existe, sem assinatura, antes de qualquer edição. | Não executado. |
| C05 | Comprovar origem e completude, caracterizar nome e extensão reais, verificar modelo 55 e ausência de assinatura e autorização. | Apenas o nome preexistente foi conferido. Prova no primeiro alerta pendente. |
| C06 | Revisar uma única mudança autorizada, verificar persistência em disco e demonstrar que o fluxo consumiu a nova versão. Concluir a prova de releitura somente após C07 e C08. | Não executado. |
| C07 | Verificar posse, remover apenas o controle próprio e confirmar ausência. Observar estado da janela antes do OK manual e registrar a retomada depois dele. | Não executado. A retirada sozinha não demonstra retomada. |
| C08 | Confirmar visualização da mesma nota com o marcador novo e verificar ausência de transmissão em toda a operação. | Não executado. A confirmação verbal do modo não comprova o resultado. |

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
