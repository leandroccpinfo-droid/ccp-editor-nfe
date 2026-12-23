# 002-B · Validação do R03 na estação disponível

**23/12/2026 · Codex · [Issue #11](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/11) · [PR #15](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/15)**

O responsável determinou o uso exclusivo da estação atual, sem VM, instalação, elevação ou mudança de rede, permissões, políticas ou configuração operacional. A determinação substitui a exigência de laboratório separado para a progressão técnica deste ciclo. A homologação humana final continua pendente. Preservar as condições de portabilidade ainda sem prova.

**Decisão de progressão.** Validação técnica da configuração consultiva para a integração interna, com seleção manual conferida e simulação. A próxima atividade é a avaliação passiva da 002-C na própria estação. Essa avaliação não depende de identificação automática bem-sucedida, de isolamento da rede ou de execução fiscal. Ela compara configurações sem iniciar o editor ou o monitor e sem usar a pasta sugerida para gravar. A seleção manual regulariza a identificação conforme o requisito 002-B.03. A validação preliminar não autoriza concluir que o contexto de emissão esteja isolado.

A aprovação técnica local abrange os controles de leitura, diagnóstico, seleção, revalidação, proteção do controle preexistente, recusa de redirecionamento operacional e simulação. Os resultados parciais abaixo continuam abertos com seu alcance original. Impedir qualquer operação que dependa do que falta provar. Não encerrar a #11, liberar para uso fiscal ou atribuir aceite independente.

## Identificação e integridade

- Windows Professional 26H2 x64 26300.10251, usuário não elevado, SDK 10.0.405. A estação tinha conectividade e runtime. Não houve intervenção na rede, ACL, políticas ou instalação.
- Código e publicação `d9d971394de1f0de589696825d37381a117c6e94`. Partida `a10a24196cd1de83d4b40e7d63a646de7e76db1c`, sem diferença em src ou tests contra a publicação. Base `328196c6fe925c48faa3cf8fe683526e6560b40e`.
- [Candidato R03](PORTABILIDADE.md#publicação-r03) único, 140.633.124 bytes, SHA-256 `016B97338EB757C07FFE4D92535856913F2A250AB0E4DD99248443DD6266C8E9`. Conferidos tamanho e hash do original e das cópias antes e depois. Cinco raízes exclusivas em TEMP, seis aberturas. Em cada raiz foram observadas cinco DLLs, 8.215.912 bytes, em extração dedicada ao processo. Bytes conferidos por SHA-256 contra as bibliotecas locais de publicação. Removidas só as cópias e artefatos identificados pelo ensaio. Ausência das raízes confirmada. Nenhum cache compartilhado foi removido.
- A Junction em ARQ é local, com destino sob a estrutura AFM e INI regular. A leitura independente da chave de identificação encontrou valor fora de 01 a 99. O EXE diagnosticou valor inválido nas seis aberturas e exigiu seleção manual. O diagnóstico distingue falha de conteúdo de falha de travessia. A prova positiva de loja identificada via Junction permanece sintética em A03 e J02/J03. O valor, o destino e o conteúdo da estação não são publicados.
- Antes e depois de cada rodada, o destino da Junction, hash, tamanho e data do INI, descritores consultados, ausência do controle e metadados de tamanho e data dos INIs dos monitores se mantiveram. A comparação por descritor abrangeu o destino, INI, diretório da loja selecionada, XML padrão e TEMPOR. Preservado o processo do monitor em uso. Nenhum conteúdo de XML operacional foi consultado.

## Ensaios e reprodução

Conferir a publicação com Get-FileHash, a cadeia com Get-Item e os processos com Get-Process. Usar cópia exclusiva pelo nome original e definir DOTNET_BUNDLE_EXTRACT_BASE_DIR apenas no processo filho. Não executar cópia divergente. As interações usaram UI Automation do Windows pelo PID e janela do candidato, sem entrada global. Identificadores principais no [XAML](../src/CCP.EditorNFe/MainWindow.xaml). Só selecionar para simulação uma instalação disponível sem processo ativo correspondente. Nunca alterar o INI para forçar o caso positivo.

| Rodada | Aberturas | Resultado efetivamente observado | Amostras de rede por rodada |
| --- | ---: | --- | ---: |
| E01 | 1 | Início bloqueado sem loja, quatro opções, seleção manual, pasta padrão, controle fixo somente leitura e aprovação preliminar. | 90 |
| E02 | 2 | Personalização em TEMP, revalidação, restauração e descarte por Cancelar e fechamento da modal. Espera, erro, repetição, cinco abas, edição e escape de texto sintético, original intacto, uma diferença, retorno ao editor, conclusão simulada e nova sessão. Segunda abertura sem pasta ou loja recuperada. | 346 |
| E03 | 1 | Repetição do fluxo de edição sob EventPipe no próprio EXE. | 311 |
| E04 | 1 | Junction XML recusada. Pasta ausente bloqueou sem criação. Regularização pelo executor seguida de revalidação preservou loja e caminho. Remoção apenas da pasta sintética antes de iniciar bloqueou a simulação. | 158 |
| E05 | 1 | Repetição de E04 e do fluxo de edição. Contabilização de processos confirmada. | 374 |

**Todas as seis saídas foram normais, código 0.** A aplicação não criou controle. Não se ensaiou criar DEBUG no ambiente operacional. A05, TE-03 a 05 e TC-07 verificaram a preservação do controle em massa temporária. A edição e a liberação foram exclusivamente as ações de demonstração existentes na 002-B.

Reexecutados `dotnet restore CCP.EditorNFe.slnx`, `dotnet build CCP.EditorNFe.slnx -c Release --no-restore` e `dotnet run --project tests/CCP.EditorNFe.Tests -c Release --no-build`. Build sem erros ou avisos. Saída 0, 114 IDs distintos, sem diferença para a [matriz da R03](TESTES_002_B_R03.md#matriz-de-execução-local). J16 rejeitou a troca antes da leitura, J17 teve alteração impedida por compartilhamento. A11 recebeu os quatro marcadores, sem notificação inesperada. A01 e A02 retornaram 20 nos controles HTTP, os caminhos normais retornaram 0. Não somar reexecuções ou subcenários aos 72 casos.

## Auditoria complementar

- **Rede gerenciada.** EventPipe habilitado apenas no filho, com System.Net.Http, Sockets, NameResolution, Security e Quic, nível 5. A busca de marcadores ASCII e UTF-16 em Nettrace detectou System.Net.Http e RequestStart no controle em memória de 365.570 bytes. Não encontrou os marcadores pesquisados no rastreamento do EXE de 5.809.334 bytes. A busca não decodifica todos os eventos. O executor com EventListener também reprovou os dois controles e não detectou eventos nos caminhos normais. Traços locais removidos.
- **Rede nativa.** GetExtendedTcpTable e GetExtendedUdpTable consultaram IPv4 e IPv6 por PID em intervalos com espera de 20 ms. Em 1.279 ciclos completos, zero entradas TCP ou UDP do candidato e zero erros reportados. Sem ocorrência pelo nome do EXE nos canais de firewall consultados. Nos canais operacionais WFP e WS2HELP não havia eventos no intervalo pesquisado. Canais AFD, TCPIP e DNS Client desabilitados, Security indisponível. Não houve ativação de logs. A amostragem cobre estados observáveis e pode perder tentativas breves, recusadas ou anteriores à primeira coleta.
- **Processos.** Consultas CIM de filhos no início e fim de cada fluxo não encontraram filhos. Assinatura de eventos de criação via CIM indisponível. Em E04 a consulta contábil com tamanho de buffer incorreto foi inconclusiva. Em E05, Job Object sem restrições, associado após iniciar a cópia, contabilizou um processo total e zero ativos ao final. A janela anterior à associação não foi contabilizada.
- **Persistência e resíduos.** FileSystemWatcher no INI, no nome de controle e na pasta sintética personalizada, sem alterações inesperadas. Antes e depois, as sondagens de existência em duas chaves de usuário e dois diretórios de preferências específicos do aplicativo ficaram estáveis. A reabertura descartou a seleção e a personalização. Inventário dedicado com EXE único e extração identificada. Não há atribuição de toda escrita transitória nem inventário global de Registro e caches. A limpeza inicial interrompeu-se por diferença entre nome curto e longo de TEMP. Após conferir a raiz canônica e cada arquivo, a limpeza foi concluída sem recursão por Junction.
- **Inspeção estática.** Confirmados novamente os 601.600 bytes do assembly incorporado no deslocamento 10.260.480 pelo método da [publicação](PORTABILIDADE.md#publicação-r03). PEReader confirmou os imports de consulta, sem referência direta a API gerenciada de rede, Registry ou Process. Em src, os endereços HTTP encontrados são namespaces de XAML e XML. O código da aplicação não chama emissão, gravação de preferências ou escrita do controle. A inspeção direta não cobre todo o framework.

## Classificação individual

A indica comprovação possível na estação e obtida no alcance descrito. B indica cobertura complementar parcial. C indica parcela diferida para a homologação final pelo responsável. D identifica a ação efetivamente impedida. Os vínculos HR02 são reconciliações com o candidato R03. Não alteram os resultados históricos da R02.

| Item | Classe | Resultado, limite ou condição |
| --- | --- | --- |
| Revisão do diff R02 | A | Concluída em d9d9713 e reconferida contra o código executado. |
| HI-04-OC01 | D | Origem legível, valor inválido. Impede depender da identificação automática positiva nessa origem. Preservar seleção manual e a ocorrência aberta. |
| Comunicação | B | EventListener, EventPipe, IP Helper, CIM, Job Object, logs disponíveis e inspeção do assembly. Não atesta isolamento. |
| Persistência | B | Descarte confirmado no EXE. Escritas transitórias globais não determinadas. |
| Resíduos | B | Cópias, extração e remoção comprovadas. Caches externos sem atribuição integral. |
| Negativas por ACL instalada | B | N02 real em memória, TC-05/06 e S05 sintéticos. Não alterar ACL nem classificar a negativa instalada como executada. |
| HR02-01 | A | Original e cinco cópias R03 conferidos. |
| HR02-02 | C | Ambiente efetivo registrado. Preservar condições de portabilidade sem runtime prévio e offline no aceite final. |
| HR02-03 | D | A03 e J02 positivos em massa sintética. Falta INI válido na origem para o positivo do EXE. |
| HR02-04 | A | Loja manual, pasta e diagnóstico conferidos em E01 a E05. A via automática permanece presa a HR02-03. |
| HR02-05 | A | Recusa observada, sem seleção presumida. TA-12 sem lojas em ambiente sintético. |
| HR02-06 | A | Personalização e restauração no EXE, troca e volta por S02 e TB-05. |
| HR02-07 | A | E04/E05, A04/A07 e J20 confirmam bloqueio, recuperação e preservação do contexto. |
| HR02-08 | A | Controle preexistente preservado em A05, TE-03 a TE-05. Ausência operacional antes e depois. |
| HR02-09 | A | E04/E05 recusaram Junction XML. J19 confirma restrição nos demais caminhos. |
| HR02-10 | A | Aplicar, Cancelar, fechamento pelo padrão de janela e controle somente leitura. Sem clique físico no X. |
| HR02-11 | B | Sete estados, cinco abas, falha, repetição e bloqueio por automação. Conferência física por mouse e teclado no aceite final. |
| HR02-12 | A | E02/E03/E05 confirmaram alteração, escape, diferença e preservação do original. |
| HR02-13 | C | Conferência visual das superfícies do Windows e redimensionamento pelo responsável. |
| HR02-14 | A | E02 reabriu o EXE sem recuperar preferência. Evidência funcional limitada à sessão observada. |
| HR02-15 | B | Extração, encerramento normal e remoção comprovados. Preservar ressalva sobre resíduos externos. |
| TE-11 | B | Auditoria técnica realizada com os métodos acima. Sem execução offline, captura exaustiva ou aprovação integral. |
| TF-03 | C | Fluxos funcionais exercitados. Inspeção visual final pendente. |
| TF-04 | B | Execução normal sem elevação na estação. Falta a parcela de aceite independente. |
| TF-06 | B | EXE x64 nesta versão do Windows. Não extrapolar para outra configuração. |
| TF-07 | C | Estação conectada. Não mudar rede para forçar aprovação. |
| TF-08 | C | Runtime presente. Não desinstalar para testar. |
| TF-10 | B | Parcela técnica de 001-F, 001-G, 002-A e 002-B exercitada por suíte, cópia, extração, fluxos e encerramento. Parcela visual e humana preservada. |
| CS-09 | B | TE-09 e execução sem elevação. Vincular ao aceite de TF-04. |
| CS-11 | B | Sem indício de comunicação nas verificações efetuadas. Preservar limites de TE-11. |
| CR-03 | C | Inspeção visual de TF-03 e parte humana de TF-10. |
| CR-04 | B | Mesmo alcance de TF-04. |
| CR-06 | B | Mesmo alcance de TF-06. |
| CR-07 | C | Aceite offline de TF-07 e reconciliação com TE-11. |
| CR-08 | C | TF-05 conferido, falta TF-08. |
| CR-10 | B | Regressão técnica local aprovada. Não encerrar antes da parcela humana de TF-10. |

Manter **65/72 casos e 48/56 critérios com evidência local suficiente** no alcance da matriz anterior. Não converter parcelas adicionais em aceite integral. Para a 002-I, o responsável deve reconciliar os 30 itens com a publicação final, registrar data, ambiente, hash, versão, operador, ação, resultado observado e evidência. Ausência de condição obrigatória mantém o item pendente.

**D para a operação real da 002-C.** A inspeção preliminar identificou monitor ativo e caminhos configurados compartilhados entre instalações. O controle é comum a todas as lojas. Não iniciar outro monitor, comandar emissão ou criar controle até comprovar isolamento e origem da nota sintética. Não transmitir à SEFAZ. Impedir 002-D a 002-H sem a prova técnica real prevista no protocolo.
