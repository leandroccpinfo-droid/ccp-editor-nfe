# 002-C — Preparação da nova visualização na loja 01

**28/12/2026 · Windows x64 · PowerShell 7.7.1 · Codex**

[Issue #16](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/16) · [PR #18 Draft](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/18) · [Roteiro e matriz C01 a C08](TESTES_002_C.md) · [Investigação anterior](INVESTIGACAO_002_C_NFEPROC.md)

**Preparação de 28/12.** A autorização específica foi recebida em 29/12. A [conferência prévia](TESTES_002_C.md#conferência-prévia-da-loja-01-em-29122026) constatou duas entradas preexistentes. Não apagar ou mover arquivos para satisfazer o requisito. Aguardar o encerramento normal dos processamentos e revalidar. A 002-C continua bloqueada. Não integrar ou iniciar 002-D.

## RO-11 a RO-18

Relato do responsável técnico. A identificação da janela na captura foi informada como **SGL0502B — Prepara arquivos da NFe — Ver. 19.07.23**. Não houve nova inspeção da janela pelo agente ou rastreamento do processo gravador. Não confundir a versão exibida com a versão de arquivo da DLL.

| Regra | Informação operacional | Consequência para a próxima sessão |
| --- | --- | --- |
| RO-11 | Cada visualização gera novo XML, inclusive para a mesma nota. | Pode repetir a nota sintética. Exigir nova criação observada, destino livre e vínculo próprio. |
| RO-12 | O conteúdo pode variar entre visualizações. | Comparar identidades, bytes e proposta exclusivamente dentro da operação corrente. |
| RO-13 | Em repouso, a pasta XML normalmente fica vazia. | Conferir ausência de qualquer entrada, inclusive oculta, antes do controle e antes da ação do operador. |
| RO-14 | Um XML na pasta está associado a visualização ou emissão. | Não presumir origem, término ou possibilidade de descarte. Suspender se houver arquivo anterior. |
| RO-15 | A pasta XML é temporária. | Não usá-la para histórico, backup ou arquivos de apoio. |
| RO-16 | O primeiro alerta de depuração seria o mesmo em Visualizar NF e Emitir NF. | O texto do alerta não prova a operação escolhida. Somente Visualizar NF. Nenhuma conclusão sobre emissão. |
| RO-17 | Título ATIVO, mensagem RENOMEANDO ARQUIVO, botão OK. | Operador identifica o primeiro alerta na janela esperada, mantém a pausa e só usa OK manualmente após orientação. |
| RO-18 | O XML já estaria disponível para edição na pausa. | Conferir o objeto efetivo e provar o consumo de uma alteração. A declaração não aprova C05 ou C06. |

## DT-C05-01 revisada

O responsável autorizou preparar uma exceção exclusivamente no instrumento do ensaio sintético. A [proposta anterior](INVESTIGACAO_002_C_NFEPROC.md#dt-c05-01--proposta-para-decisão-técnica) permanece como histórico. A nova regra admite investigar o arquivo de trabalho do SGL nesta prévia sem classificar o documento como fiscalmente válido ou estabelecer a ordem da assinatura no fluxo de emissão.

| Dimensão | Verificação independente |
| --- | --- |
| Reconhecimento | [Perfil01](../tests/002-C/Perfil01.cs) exige um nfeProc 4.00 sem namespace, uma única NFe filha no namespace fiscal, uma infNFe 4.00, Id coerente com 44 dígitos e sufixo `-nfe.xml`. UTF-8 estrito. Proibir DTD, resolução externa, estruturas concorrentes e marcadores protegidos. |
| Validade estrutural fiscal | O envoltório não corresponde à declaração global de documento processado e não contém o protocolo exigido. O [diagnóstico](../tests/002-C/Esquema01.cs) valida separadamente a NFe interna com seis XSD locais fixados por SHA-256, sem alterar os esquemas. Mantém todos os erros. |
| Procedência operacional | [Sessao01](../tests/002-C/Sessao01.cs) acompanha uma única criação nova, confere pasta, pausa, controle próprio por função de verificação do condutor, duas leituras estáveis por identidade e bytes e confere novamente antes de separar a proposta. O operador e o condutor comprovam a operação, a exclusividade, os itens e a sonda. O arquivo isolado não prova procedência. |
| Elegibilidade no ensaio | Exige as três avaliações, confirmação da massa e revisão das lacunas. Recusar dados desconhecidos, assinatura, protocolo, autorização, processamento prévio ou indício contraditório, mesmo com XML aparentemente compatível. Não usar o perfil para importação, outra loja, AFM ou emissão. Ambos os XMLs preexistentes são inelegíveis. |

O analisador geral e o comparador anterior continuam recusando o envoltório. O aplicativo não referencia os instrumentos de teste. A divergência de estrutura continua sendo um risco, pois um documento alterado para retirar assinatura e protocolo pode imitar o formato. Não decidir pela ausência desses elementos. Caso exista dúvida sobre a origem sintética ou a situação de processamento, aplicar [REC-01 ou REC-02](SECURITY.md#encerramento-e-recuperação).

## Diagnóstico dirigido dos XSD

A amostra das 12h38 não estava disponível. O responsável autorizou somente leitura dos dois arquivos sintéticos preexistentes. Não se atribuem retroativamente as causas abaixo aos nove erros medidos às 12h38. Não houve comparação de um XML com outro, produção de proposta para esses arquivos, gravação, backup operacional, controle ou nova visualização.

| Amostra de 28/12 | Constatação individual |
| --- | --- |
| 18h00min04s | 5122 bytes. Identidade, datas e bytes estáveis na respectiva releitura. Perfil reconhecido, nove ocorrências na NFe interna. Sem vínculo com nova sessão. |
| 18h01min40s | 5122 bytes. Identidade, datas e bytes estáveis na respectiva releitura. Perfil reconhecido, nove ocorrências na NFe interna. Sem vínculo com nova sessão. |

Cada leitura identificou modelo 55, tpAmb 2, dois itens com quantidades positivas, alvo único, BETA ausente e totais compatíveis com o cenário simples. A grade não foi confrontada com esses arquivos. A tabela discrimina as ocorrências por amostra, segundo o leiaute local 4.00. As divergências de raiz e de protocolo foram examinadas separadamente.

| Campo ou grupo | Ocorrências | Diagnóstico e limites do perfil |
| --- | ---: | --- |
| emit/xFant | 1 | Elemento opcional presente vazio. Mínimo de um caractere quando informado, linhas 548–555. |
| PIS/PISOutr | 2 | Somente CST. Ausente a alternativa de base e alíquota ou quantidade e valor unitário, seguida de vPIS, linhas 4757–4825. |
| COFINS/COFINSOutr | 2 | Somente CST. Ausente o conjunto equivalente e vCOFINS, linhas 5006–5120. |
| ICMS60/vICMSSTRet | 1 | Após vBCSTRet o esquema espera pST antes de vICMSSTRet, linhas 3096–3115. Exigir a sequência observada e valor decimal simples. O validador pode omitir verificações depois do erro de sequência. |
| vol/esp | 1 | Elemento opcional presente vazio. Mínimo de um caractere, linhas 5895–5901. |
| pag/detPag | 1 | Somente tPag. Ausência de vPag, linhas 6041–6081. |
| NFe | 1 | Ausência da Signature exigida na linha 6768. Qualquer assinatura impede a edição. |

Os erros continuam registrados como erros. O perfil confronta a sequência de locais reportada pelo validador com as lacunas reconhecidas na estrutura efetiva. Não aceita simplesmente nove erros ou ignora uma classe de exceções. A regra depende das versões fixadas e dos nós apontados pelo validador. Não reconhece todas as causas possíveis de um erro no mesmo nó. Por isso a revisão de cada ocorrência continua obrigatória, inclusive se a lista mudar. Não completar, recalcular, normalizar ou corrigir campos tributários. Completude operacional da massa para esse teste significa poder identificar e conferir integralmente os itens, quantidades e totais necessários à troca de descrição. A conformidade fiscal segue reprovada.

## Sequência técnica futura

1. **Antes de armar**, obter a confirmação específica, revalidar SGL-3000, loja 01, ACBrMonitorPLUS01, HML, permissões, caminhos locais convencionais, pasta `C:\ACBrMonitorPLUS01\XML\` vazia, `C:\TEMPOR\DEBUG.txt` ausente, ausência de fila, reserva entre lojas, modo Visualizar NF, massa exclusivamente sintética e disponibilidade para acompanhar até o fim. Registrar versão, instante e posição de leitura do log para não confundir eventos antigos. Repetir a inspeção de canais e processos. Não consultar nem transmitir à SEFAZ.
2. **Sonda e posse.** Iniciar [Observar-Visualizacao](../tests/002-C/Observar-Visualizacao.ps1) em ThreadJob com pasta, bases, processos, tabela sincronizada nova com `AteRespostaFinal=$true`, `Parar=$false` e quinto argumento igual ao diretório absoluto dos scripts. Conferir o repouso por [Avaliar-Sonda](../tests/002-C/Avaliar-Sonda.ps1). Somente depois, em sessão autorizada, o condutor cria e mantém o controle vazio por handle exclusivo. Carregar os três arquivos C# juntos com Add-Type. Construir Sessao01 em modo operacional com a função que reconfere o mesmo handle, arquivo vazio e identidade. Não usar o substituto de posse dos testes. A classe não cria nem remove o controle.
3. **Antes de editar.** Confirmar uma única Visualizar NF, a janela e a pausa RO-17, nova criação sem concorrência e a atividade de eventuais filhos e canais. Em Revisar, os sinais de visualização exclusiva em HML, massa e grade e sonda exigem comprovação externa ao XML. Confirmar os dois itens, produtos, quantidades e totais contra a grade da sessão. Perfil restrito a itens 1 e 2 com indTot 1, valores comerciais e tributáveis positivos coerentes sem arredondamento, soma dos produtos igual ao total da nota e sem ajustes nos campos conferidos. Somente um xProd simples literal PRODUTO 1 e BETA ausente. Rejeitar diferenças não explicadas. A revisão não substitui a identificação do estágio de assinatura.
4. **Backup e persistência.** Revisar a única troca para PRODUTO TESTE BETA e as ocorrências de esquema. Separar grava backup e proposta com criação exclusiva em TEMP fora da pasta monitorada. Confere bytes integrais inclusive BOM e quebras. Revalidar posse, vigia, diretório e os três objetos. AntesDaSubstituicao encerra somente o vigia local da entrada. A sonda geral deve continuar. A classe não escreve no destino operacional. O condutor precisa garantir a proteção do intervalo entre a última leitura e a substituição. File.Replace por caminho sozinho não exclui troca concorrente. Sem garantia, suspender antes da gravação. ConferirPersistencia exige a identidade do objeto preparado, bytes integrais em releitura estável, backup intacto e posse. Não restaurar, tentar novamente ou liberar automaticamente.
5. **Retomada normal.** Registrar contadores antes do OK. Reconfirmar persistência e controle próprio, retirar apenas por handle de criação, conferir ausência e pausa. O operador confirma uma vez em OK e verifica BETA na prévia da mesma operação. Em falha preservar o último estado e aplicar a recuperação assistida. Não há cancelamento intermediário.
6. **Fim efetivo.** Manter a sonda até o encerramento normal da prévia e a resposta final correspondente no monitor. Conferir o trecho novo do log, comando de impressão por caminho da sessão, argumento de prévia, resposta, comandos subsequentes, canais, filas, processos, filhos e indícios de emissão, assinatura ou envio. Não confundir resposta de atividade com conclusão da impressão. Se houver indício ou lacuna, preservar a evidência, manter observação até o término possível e registrar C08 inconclusivo.

O [avaliador de encerramento](../tests/002-C/Avaliar-Encerramento.ps1) usa um registro Termino preenchido pelo condutor após a conferência do retorno. Copiar os contadores do resumo atual e informar AmostraAntesDaPrevia, AntesEntradas, AntesSaidas e AntesEventosLog do registro anterior ao OK. Atestar separadamente PreviaEncerrada, MesmaOperacao, RespostaFinalConferida, CanaisEmRepouso, SemFila, FilhosConferidos e SemIndicioDeEnvio. O instrumento exige incrementos de entrada, saída e log e três coletas posteriores sem mudança. Nova atividade exige nova revisão. Parar antecipadamente, perda de processo, falha ou endpoint TCP/UDP observado impedem FimCoberto. Se faltar evidência ao término, encerrar a sonda como inconclusiva. O caminho de recuperação sem prévia comprovada não aprova C08.

Esses registros dependem do condutor. O instrumento não lê sozinho o conteúdo dos comandos ou da tela. Eventos em ENT/SAI TXT ou TMP e LOG.TXT são contagens agregadas. TCP/UDP são amostrados, com registro do maior intervalo. Eventos muito curtos, outros processos e canais podem escapar. FimCoberto não aprova ausência absoluta de transmissão. Não presumir que HML, erro terminal ou ausência de endpoint isolada impeçam envio.

## Regressão da preparação

Execução em 28/12 na árvore de continuação. Comandos relativos à raiz. Os testes de substituição usam somente massa artificial em diretórios novos de TEMP. A prova de posse usa nome fictício nesta rodada. Não executar o teste de posse sem essa opção durante a suspensão.

```powershell
pwsh -NoProfile -File tests/002-C/Testar-Retomada01.ps1
pwsh -NoProfile -File tests/002-C/Testar-Encerramento.ps1
pwsh -NoProfile -File tests/002-C/Testar-Observacao.ps1
pwsh -NoProfile -File tests/002-C/Testar-PosseTemporaria.ps1 -NomeFicticio
pwsh -NoProfile -File tests/002-C/Testar-Mas01.ps1 -Loja 01
pwsh -NoProfile -File tests/002-C/Testar-Mas01.ps1 -Loja 04
pwsh -NoProfile -File tests/002-C/Testar-EncapsulamentoC05.ps1
pwsh -NoProfile -File tests/002-C/Testar-AmostraVisualizacao.ps1
```

| Conjunto | Resultado final | Alcance |
| --- | ---: | --- |
| [R01 a R60](../tests/002-C/Testar-Retomada01.ps1) | 60/60 | Perfil, lacunas conhecidas e inesperadas, proteções, concorrência, backup, diferença de bytes, substituição sintética, alertas e nova sessão independente. |
| [T01 a T22](../tests/002-C/Testar-Encerramento.ps1) | 22/22 | Atestados ausentes, eventos anteriores, resposta tardia, atividade adicional, falha, rede e encerramento com canais artificiais. |
| Observação e posse | 13/13 e 16/16 | Sonda local, falhas e descendentes simulados, exclusividade e identidade nativas em TEMP com nome fictício. |
| MAS-01 lojas 01 e 04 | 45/45 e 20/20 | Preservação do comportamento anterior. |
| Envoltórios e analisador geral | 20/20 e 25/25 | Recusa preservada fora do instrumento restrito. |
| Total | **221/221** | Oito execuções com saída zero. Nenhum diretório recente dos testes identificado na conferência final de TEMP. |

**Falhas registradas.** O primeiro diagnóstico encontrou quebra de linha externa sem pai, corrigida sem aceitar texto externo arbitrário. A montagem inicial da massa artificial omitiu CEP e foi corrigida apenas na fixture. T19 falhou e uma repetição ficou sem coleta. O caminho do avaliador passou a ser explícito no ThreadJob, com carregamento inicial e diagnóstico de linha e tipo. Uma repetição de R falhou após R48 na preparação da próxima sessão. A fixture passou a separar o início da criação e aguardar o evento em vez de confiar em atraso fixo. Não foi possível isolar a causa original com certeza. Três repetições de 57 casos e a execução final de 60 passaram. O resultado sintético não substitui nova observação na estação.
