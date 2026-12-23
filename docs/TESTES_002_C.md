# 002-C · Avaliação do fluxo de depuração do ACBr

**23/12/2026 · Codex · [Issue #16](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/16) · Avaliação passiva executada. Prova real bloqueada.**

A estação atual é o único ambiente autorizado. Windows Professional 26H2 x64 26300.10251, usuário sem elevação. Branch `feature/002-c-homologacao-acbr`, base interna `acb8333068875e2d0657f39cabd0a9a5a863357a`. A [configuração da 002-B](VALIDACAO_002_B_ESTACAO.md) foi validada para consulta e simulação. O inventário compara as instalações sem depender da seleção automática da loja, sem executar o editor para emitir e sem usar os diretórios fiscais para teste.

## Resultado por critério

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

## Método e limites

1. Consultas locais por Get-Process, Get-Service, Get-Item e Get-ChildItem. Inspeção dos metadados de versão dos executáveis e de presença de INI nos diretórios de instalação. Nenhum serviço com o nome do monitor foi identificado. A diferença entre as leituras de processos ocorreu sem comando nosso de início ou encerramento. Revalidar sempre antes de outro ensaio.
2. Leitura compartilhada dos INIs, sem bloquear gravação ou remoção, filtrando indicadores de modo, ambiente, entrada, saída e pastas. Comparação de caminhos por normalização textual com System.IO.Path, sem seguir destinos configurados ou ler arquivos de canal. A indicação de ambiente usa código numérico. Não se inferiu autorização para teste ou garantia de ausência de envio a partir desse código.
3. ENT.TXT e SAI.TXT são nomes relativos comuns às instalações. A base efetiva de resolução do processo não foi comprovada. Não houve leitura de conteúdo, criação de comando, sondagem de porta ou chamada ao monitor. Não se pode concluir que dois processos usam o mesmo arquivo somente pelo nome relativo.
4. Os valores absolutos de PathNFe têm dois destinos distintos. Dois monitores adicionais referenciam a árvore de outra instalação. Nenhum PathNFe ou PathSalvar configurado coincide textualmente com o XML padrão do editor para a própria loja. Isso exige confirmar a pasta de depuração efetiva do emissor. Pastas de salvamento podem ter finalidade diferente da pasta de depuração. Não alterar o padrão da 002-B por inferência.
5. A estrutura AFM foi inspecionada por nomes e metadados de primeiro nível, sem executar programas. Não foi identificado um emissor de ensaio de NF-e comprovadamente sem transmissão. As duas cópias encontradas de ECFTeste não demonstram essa capacidade. Não se conclui que o recurso inexista dentro do sistema. Os INIs consultados não demonstraram que o monitor implemente por si só a pausa e a releitura.
6. O controle esteve ausente nas consultas. Conferidos destino da Junction, integridade do INI de identificação, metadados dos INIs dos monitores e descritores consultados antes e depois. Não foram modificados INIs, XMLs, Junctions, arquivos de controle, serviços, ACLs, rede ou políticas. Nenhum conteúdo fiscal, caminho de cliente, configuração bruta ou credencial integra o relatório.

**Decisão.** Não iniciar uma instalação inativa para experimentar. O compartilhamento de destinos, a falta de vínculo do controle com uma sessão e a ausência de uma barreira comprovada antes da transmissão tornam inseguro acionar o fluxo. Clonar uma configuração operacional em TEMP pode preservar referências absolutas a diretórios em uso. Não fazer essa cópia. Os testes do editor em memória não exercitam a releitura do emissor.

## Roteiro mínimo para retomar na própria estação

O responsável técnico deve identificar, se existir, o modo ou procedimento do emissor local que aceita somente massa sintética, interrompe antes de qualquer assinatura ou envio e permite concluir a verificação sem transmissão. Indicar como a instância separa os canais, a pasta de depuração e o controle das operações normais. Não enviar INI, XML real, certificados ou senhas.

- **Antes de C04**, comprovar em leitura a associação da instância, loja e diretórios. Confirmar que somente a sessão sintética pode consumir comandos ou reagir ao controle. Repetir o inventário e verificar a proibição de transmissão. Se depender de troca de configuração operacional, escrita fora do escopo, risco para outro processo ou identificação automática ainda inconclusiva, manter a atividade bloqueada.
- **C04 e C05** exigem evidência de sequência temporal, identidade da sessão, documento sintético completo e estado ainda sem assinatura. Não considerar presença ou tamanho estável prova suficiente.
- **C06 a C08** exigem original sintético preservado, diferença conhecida, prova de que o fluxo real consumiu a versão alterada e retomou a mesma sessão, com confirmação no emissor e sem envio. Não presumir sucesso por um retorno genérico ou por alteração do arquivo.
- Para cada ID registrar data, operador, programa e versão, origem da evidência, estado do controle, resultado, ressalvas e integridade antes e depois. Registrar apenas informações sanitizadas. Manter 002-D a 002-H bloqueadas até a demonstração real completa. Não gerar novo candidato do editor nesta avaliação documental.
