# Arquitetura

| Aspecto | Decisão aprovada |
| --- | --- |
| Desenvolvimento | C#, .NET 10, VS Code; SDK 10.0.405 validado no checkpoint 001-A |
| Interface | Aplicativo desktop WPF/XAML, sem WebView |
| Plataforma inicial | Windows 10/11 x64, observando edição e versão na matriz de compatibilidade do .NET 10 |
| Operação | Local e offline, sem banco de dados, servidor ou instalação obrigatória |
| XML | Priorizar bibliotecas nativas: System.Xml para leitura segura e LINQ to XML para manipulação |

## Separação de responsabilidades prevista

A configuração resolve os caminhos da loja. O controle de sessão acompanha a origem do XML e a posse do arquivo de depuração. O editor mantém o original somente leitura separado do documento de trabalho: salvar um produto atualiza a sessão, não o disco. As abas representam o mesmo documento em edição, sem reconstruí-lo a partir de uma lista fixa de campos.

A revisão compara os dois estados. A validação do documento deve ser independente dos controles WPF, para admitir futuras regras por campo. A gravação coordena backup, substituição, verificação e só então liberação do controle, conforme [Segurança](SECURITY.md).

**Implicações de [REC-01 e REC-02](REQUIREMENTS.md#recuperação-e-massa-do-ensaio) para as etapas futuras.** Na 002-D, acompanhar separadamente a posse do controle e a situação do emissor até o término, mesmo que o editor descarte a alteração. Na 002-H, distinguir edição em memória, original preservado, substituição verificada e resultado incerto. Comunicar separadamente o estado do backup, da gravação, do controle e da visualização. Uma exceção não determina qual versão ficou no destino. Não repetir nem restaurar automaticamente.

**Fluxo externo em investigação na 002-C.** O responsável atribui a pausa e os alertas ao emissor AFM-3000 ou SGL-3000. A pasta temporária segue a instalação ACBrMonitorPLUS da loja. Não deduzir o processo que relê o XML pela localização do arquivo. Os caminhos de salvamento dos INIs não substituem o padrão da 002-B. Separar geração, pausa, gravação verificada, retirada do controle próprio, confirmação manual do operador e retomada observada. Ver [critérios revisados](TESTES_002_C.md#critérios-revisados-e-evidências-exigidas).

## Distribuição pretendida

Publicação self-contained e single-file para Windows x64, para que a máquina cliente não precise de SDK nem de instalação prévia do runtime da aplicação. A etapa 001-G gerou o primeiro EXE local e observou a extração de DLLs nativas. Consulte o [perfil, as evidências e o roteiro de validação independente](PORTABILIDADE.md). O empacotamento não comprova por si só a portabilidade.

## Configuração operacional — decisões aprovadas na 002-B

O responsável técnico aprovou DT-01 a DT-09 após a Fase 1 da [Issue #11](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/11).

| Decisão | Aplicação |
| --- | --- |
| DT-01 | AccessCheck com token efetivo duplicado para representação. Nenhum teste de escrita. |
| DT-02 | ACBr: atributos e acesso ao caminho; XML e TEMPOR: atributos, listagem e adição aparente de arquivo. Controle: existência, sem conteúdo. |
| DT-03 | Caminhos absolutos em disco local confirmado. A recusa original de toda Junction foi revista exclusivamente para o INI inicial em ARQ (DT-R02-01/02). |
| DT-04 | Janela modal de configurações, um dos sete estados. |
| DT-05 | Loja alterável somente na janela modal. Aplicar confirma a cópia, Cancelar/X descarta. A troca restaura a pasta padrão. |
| DT-06 | Acesso a configurações somente no início; início e repetição passam pela mesma validação. |
| DT-07 | INI ambíguo ou com valores divergentes exige escolha manual. |
| DT-08 | Executor separado, sem pacotes externos. Ambiente sintético somente nos testes. |
| DT-09 | [Registro permanente dos critérios, resultados e homologação](TESTES_002_B.md). |

A janela principal mantém uma única configuração imutável em memória. O validador coordena a leitura inicial, as 99 consultas determinísticas e o diagnóstico sem depender dos controles WPF. O contrato de ambiente oferece somente consultas; o adaptador Windows não implementa escrita. A leitura da chave não usa APIs de perfil do Windows nem persiste configurações. Não há cache de caminhos por loja.

Consultas rodam fora da thread visual, com comandos bloqueados durante a validação. Atualizar a lista não muda a configuração aplicada. A janela modal não escreve no estado da sessão demonstrativa. O projeto de testes referencia a aplicação, nunca o contrário; o executável operacional não possui opção para ignorar validações.

## Decisões aprovadas para a R02 — 22/12/2026

| Decisão | Limite e aplicação |
| --- | --- |
| DT-R02-01 | Permitir uma única Junction local em ARQ exclusivamente para ler o INI fixo na inicialização. Bloquear redirecionamentos anteriores, adicionais e finais; preservar a via manual. |
| DT-R02-02 | Inspecionar sem seguir, classificar antes de abrir, ancorar por handles e verificar a identidade do objeto lido. Manter OBJ_DONT_REPARSE. Ver [política e limites](SECURITY.md#exceção-do-ini-na-r02). |
| DT-R02-03 | Manter 20 requisitos, 56 critérios, 72 casos, 83 IDs automatizados anteriores (incluindo os 20 complementares) e acrescentar J01–J20. |
| DT-R02-04 | Auditoria limitada a meios autorizados sem elevação: inspeção, inventário, integridade, testes isolados, observação gerenciada e extração dedicada. |
| DT-R02-05 | Perfil WinX64 preservado. [Saída R02 separada e procedência](PORTABILIDADE.md#publicação-r02), sem substituir R01. |
| DT-R02-06 | [Roteiro independente HR02-01 a HR02-15](TESTES_002_B_R02.md#homologação-independente--hr02) proposto após regressão automatizada e análise de impacto. Não substitui o aceite do responsável. |

[Identify](../src/CCP.EditorNFe/WindowsOperationalEnvironment.cs) chama o [leitor inicial](../src/CCP.EditorNFe/InitialIni.cs) sem parâmetros. O adaptador define a constante de origem. A configuração manual não fornece um caminho a esse leitor. Somente o projeto de testes compila a fonte vinculada em outro namespace, com raiz sintética e sincronização das trocas. A aplicação não referencia o executor. Não foram acrescentados pacotes de instalação ou serviços.
