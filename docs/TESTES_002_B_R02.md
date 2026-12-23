# 002-B · R02 — identificação pelo INI e regressão

**Histórico da R02.** A revisão do diff, a correção do executor e as evidências de 23/12/2026 estão na [continuação R03](TESTES_002_B_R03.md). As classificações abaixo correspondem ao momento da R02.

**22/12/2026 · Em homologação.** [Issue #11](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/11) aberta · [PR #12](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/12) Draft. Execução técnica local: Codex. Revisão desta entrega e homologação independente pendentes. Ver [histórico, TE-12 e R01](TESTES_002_B.md), [DT-R02-01 a 06](ARCHITECTURE.md) e [identificação dos artefatos](PORTABILIDADE.md#publicação-r02).

A HI-04-OC01 impedia a identificação automática com ARQ em Junction. A correção funcionou em fixture nativa; não se declarou resolvida no ambiente TROCA-ARQ do responsável. Não houve leitura de dados de clientes nos ensaios.

## Execução e alcance

Windows x64, EditionID Professional, versão 26H2, build 26300.10251, token não elevado, SDK 10.0.405. Não é o laboratório corporativo. Solução sem adaptador de dotnet test. Dependências de desenvolvimento já restauradas. Comandos principais a partir da raiz:

```powershell
dotnet --version
dotnet run --project tests/CCP.EditorNFe.Tests -c Release --no-restore -- --junction
dotnet build CCP.EditorNFe.slnx -c Release --no-restore
dotnet run --project tests/CCP.EditorNFe.Tests -c Release --no-build
git diff --check
```

- Ensaio direcionado: 20/20. Depois, reforço de J08/J09 e das verificações operacionais. Build Release final: 0 avisos, 0 erros. Execução integral final: **103 identificadores distintos, 0 falhas**, saída 0. Não somar o ensaio direcionado.
- 63 principais automatizados + **20 históricos** (S01–S15, N01–N04, W01, todos aprovados no escopo original ou ampliado) + **20 novos** (J01–J20). TF-05 e TF-09 foram verificados à parte, após publicar. Não houve renumeração ou substituição dos 20 requisitos.
- **65/72** casos com resultado local e **48/56** critérios com evidência local. Sete casos e oito critérios pendentes. Resultados locais desta rodada, independentemente dos totais iguais da rodada original.
- [Executor](../tests/CCP.EditorNFe.Tests/Program.cs), [Junctions](../tests/CCP.EditorNFe.Tests/JunctionTests.cs), [Windows](../tests/CCP.EditorNFe.Tests/WindowsTests.cs), [regras](../tests/CCP.EditorNFe.Tests/OperationalTests.cs) e [interface](../tests/CCP.EditorNFe.Tests/WindowTests.cs). A raiz temporária é exclusiva, com TEMP previamente consultado pela política estrita. A limpeza não recorre em pontos de nova análise; remove as entradas sem excluir seus destinos por elas. Não há alteração de ACL. PowerShell é usado apenas pelo executor para preparar Junctions locais.
- Os 20 J são complementares, não aumentam os 72. A origem sintética e os pontos de sincronização são compilados só pelo executor, que vincula a mesma [fonte do leitor](../src/CCP.EditorNFe/InitialIni.cs). O caminho distribuído não foi substituído por variável, argumento ou preferência. Verificação do assembly em [portabilidade](PORTABILIDADE.md).

## HI-04-OC01 — resultados individuais

Todos os casos abaixo passaram **na modalidade indicada**. S = entradas ou respostas simuladas; R = validador com dependências sintéticas; N = chamadas reais do Windows em área temporária isolada. Os casos mistos não representam uma instalação ACBr real.

| Caso | Situação | Meio | Resultado observado | Vínculo |
| --- | --- | --- | --- | --- |
| J01 | APROVADO local | N | Diretório convencional: 04. | TA-02 |
| J02 | APROVADO local | N | Junction local real: 04; hash do INI preservado; leitor genérico não aceitou a mesma origem. | TA-02, TE-01, N04 |
| J03 | APROVADO local | N | Loja 1 normalizada para 01. | TA-01 |
| J04 | APROVADO local | N+R | Loja 32 sem instalação confirmada: aviso, sem seleção; escolha manual 04 regularizou. | TA-11, S13 |
| J05 | APROVADO local | N | Duas lojas divergentes: identificação ambígua, sem seleção. | TA-08, S01 |
| J06 | APROVADO local | N | Destino removido: sem leitura de conteúdo. | TA-04 |
| J07 | APROVADO local | N | Diretório presente sem INI: sem leitura. | TA-04 |
| J08 | APROVADO local | N | INI no destino aberto em exclusividade: NTSTATUS C0000043; não verificado, zero leituras. Não é negativa de ACL. | TA-05 |
| J09 | APROVADO local | N | Junction anterior a ARQ convencional recusada. | TA-05, N04 |
| J10 | APROVADO local | N | Segunda Junction local no destino recusada. | TA-05, N04 |
| J11 | APROVADO local | N | Ciclo sintético real recusado ao encontrar novo redirecionamento, sem seguir a cadeia. | TA-05, N04 |
| J12 | APROVADO local | S | Buffers com tag de symlink, desconhecida e nula recusados. Não foi instalado um symlink. | TA-05, S07 |
| J13 | APROVADO local | S | UNC, redirecionador, dispositivo, namespace e sintaxes inválidas: 0 consultas de unidade e 0 chamadas de abertura do destino. | TE-11, S07, S14 |
| J14 | APROVADO local | S | Cinco consultas simuladas (rede, substituição, subcaminho e desconhecido), 0 chamadas de abertura. Controle positivo local invocou a abertura uma vez antes de zerar contadores. | TE-11, S08 |
| J15 | APROVADO local | S | Truncamentos e alterações de comprimento, deslocamento e terminador recusados. | TA-05 |
| J16 | APROVADO local | N | Troca real de ARQ entre passagens: divergência detectada antes do consumo, 0 leituras e nenhuma loja. | TE-01, TA-05 |
| J17 | APROVADO local | N | Windows recusou a renomeação do INI já aberto por compartilhamento (32); 1 leitura do original validado, loja 04. Não houve substituição bem-sucedida. | TE-01 |
| J18 | APROVADO local | N | Diretório e Junction no nome final do INI recusados. | TA-05 |
| J19 | APROVADO local | N | Consultas genéricas de diretório e permissões em XML, ACBr e TEMPOR recusadas; DEBUG final e com pai redirecionado não passaram. | TB-04, TC-01 a TC-08, N04 |
| J20 | APROVADO local | N+R | INI alterado de 04 para 01: duas pesquisas, uma identificação, XML personalizado e 04 preservados; nova inicialização identificou 01. | TC-13, TC-14, TD-10 |

A contagem de leituras em J16/J17 observa a entrada no consumo do conteúdo, não aberturas de metadados. J13/J14 contam o delegado que inicia o percurso do destino; não usam servidores nem são uma captura de pacotes. A prova não cobre toda interlevação possível nem autentica que um diretório local pertence à loja esperada.

## Segurança, regressão e auditoria

- **DEBUG e alterações externas:** arquivo vazio bloqueou; após sua remoção exclusiva pelo executor a revalidação liberou. O controle sintético com conteúdo conservou hash e proprietário; diretório homônimo bloqueou. A remoção de XML, ACBr e TEMPOR bloqueou sem recriação e a regularização recuperou o ambiente. TC-08 inclui acesso negado simulado; não se alterou ACL para criar DEBUG inacessível.
- **Permissões:** N01 concedeu 0x80 e 0x83 no diretório real isolado. N02 negou via AccessCheck real e descritor em memória. TC-05/06 e S05 simularam negativas ou incerteza em diretórios e testaram a recuperação. O resultado é preliminar. Negativas por ACL instalada e testes que exijam privilégios: bloqueados nesta autorização.
- **N04 e TE-12:** o Windows bloqueou a Junction genérica final e intermediária. TE-12 manteve a sequência corrigida em 21/12: inventário inicial, consulta, novo inventário e hashes iguais. Não houve leitura de XML fiscal.
- **Persistência:** inspeção do código consultivo, hashes e inventários, personalização seguida de novo processo WPF com configuração inicial (TD-10/11, TE-10). Não se observou recuperação da preferência. Snapshots não detectam toda escrita transitória ou no Registro.
- **Comunicação:** 0 eventos gerenciados de DNS, sockets e HTTP no processo principal do executor e 0 no observador das recusas S14. Não inclui processos filhos, tráfego nativo, atividade do Windows ou toda a execução do EXE. Procmon não localizado na inspeção da Fase 1; sem instalação, captura de pacotes, ETW elevado, ativação de logs ou alteração de rede. Auditorias integrais de comunicação, persistência e resíduos continuam pendentes; meios que exigem nova autorização estão bloqueados. Operação offline e ausência de tentativas externas são verificações distintas.
- **TF-10, parcial:** de 001-F, automação de sete estados, cinco abas, rascunho, escape, comparação, original, revisão, conclusão, erro, acesso à modal e dimensões mínimas (TF-01/02, S09–S12, W01). De 001-G, EXE único, cópia íntegra, extração controlada e remoção (TF-05/09). De 002-A, ICO preservado e carregamento WPF verificado. De 002-B, todos os 63 casos automatizados e complementares acima. Faltam inspeção visual, execução completa da cópia e ambiente independente. Não se alega reprodução literal dos antigos checklists humanos. O antigo controle configurável e o painel substituído não se aplicam; nenhum dos 72 IDs foi dispensado.

## Matriz R02 — 72 casos principais

Mesmo escopo e numeração do [roteiro oficial](TESTES_002_B.md#casos-principais). A coluna de resultado descreve apenas esta rodada, sem reaproveitar aprovações. R = regra automatizada em ambiente sintético; W = WPF automatizado com consultas sintéticas; N = Windows real com massa isolada; P = conferência local de publicação; H = homologação independente ainda necessária. N em TC-08 cobre pai ausente, não negativa de ACL. A execução WPF não equivale à inspeção humana.

| ID | Situação | Meio | Evidência ou lacuna |
| --- | --- | --- | --- |
| TA-01 | APROVADO local | R | 1 → 01; J03 |
| TA-02 | APROVADO local | R | 04; J01/J02 |
| TA-03 | APROVADO local | R | 99 |
| TA-04 | APROVADO local | R | Ausente: seleção exigida; J06/J07 |
| TA-05 | APROVADO local | R | Acesso negado simulado; J08 é conflito de compartilhamento |
| TA-06 | APROVADO local | R | Sem Empresa |
| TA-07 | APROVADO local | R | Sem Loja |
| TA-08 | APROVADO local | R | Valores inválidos e S01; J05 |
| TA-09 | APROVADO local | R | Lista múltipla |
| TA-10 | APROVADO local | R | Nomes não reconhecidos ignorados |
| TA-11 | APROVADO local | R | Loja sem diretório; também J04 |
| TA-12 | APROVADO local | W | Janela aberta e bloqueada sem lojas |
| TA-13 | APROVADO local | W | Troca manual para 04 |
| TB-01 | APROVADO local | R | XML padrão 01 |
| TB-02 | APROVADO local | R | XML padrão 32 |
| TB-03 | APROVADO local | R | XML personalizado válido |
| TB-04 | APROVADO local | R | Inexistente bloqueado; S07/S08/N04/J19 |
| TB-05 | APROVADO local | W | Troca restaura padrão; S02 |
| TB-06 | APROVADO local | W | Restaurar manualmente |
| TB-07 | APROVADO local | W | Controle fixo |
| TB-08 | APROVADO local | W | Controle não editável |
| TB-09 | APROVADO local | W | Controle não muda com a loja |
| TC-01 | APROVADO local | R | Pré-requisitos válidos; N01 |
| TC-02 | APROVADO local | R+N | Remoção da loja; seleção preservada |
| TC-03 | APROVADO local | R+N | XML ausente; sem criação |
| TC-04 | APROVADO local | R+N | TEMPOR ausente; controle inconclusivo |
| TC-05 | APROVADO local | R | Negativa XML simulada; S05, N02 em memória |
| TC-06 | APROVADO local | R | Negativa TEMPOR simulada; S05 |
| TC-07 | APROVADO local | R+N | Controle preexistente, inclusive vazio; S06 |
| TC-08 | APROVADO local | R+N | Inconclusivo bloqueia; negativa simulada e N03 nativo |
| TC-09 | APROVADO local | R | Falhas simultâneas |
| TC-10 | APROVADO local | R | Verificação dependente não verificada |
| TC-11 | APROVADO local | R+N | Recuperação depois da regularização |
| TC-12 | APROVADO local | R | Nova loja sem troca indevida; S04/S15 |
| TC-13 | APROVADO local | R | XML personalizado preservado |
| TC-14 | APROVADO local | R | Sem releitura; J20 |
| TC-15 | APROVADO local | W+N | Mudança bloqueia início; S09/S10; revalidação nativa adicional |
| TC-16 | APROVADO local | W | Aplicar pesquisa novamente |
| TD-01 | APROVADO local | W | Resumo e loja |
| TD-02 | APROVADO local | W | Modal com configuração vigente |
| TD-03 | APROVADO local | W | Aplicar loja |
| TD-04 | APROVADO local | W | Aplicar XML |
| TD-05 | APROVADO local | W | Cancelar loja |
| TD-06 | APROVADO local | W | Cancelar pasta |
| TD-07 | APROVADO local | W | X descarta via comando WPF |
| TD-08 | APROVADO local | W | Guarda visual e lógica; S11 |
| TD-09 | APROVADO local | W | Acesso volta no início |
| TD-10 | APROVADO local | W | Outro processo identifica novamente |
| TD-11 | APROVADO local | W | Personalização não recuperada |
| TD-12 | APROVADO local | W | Estados e motivo no diagnóstico |
| TE-01 | APROVADO local | N | INI sintético íntegro; também J02 |
| TE-02 | APROVADO local | N | Controle ausente não criado |
| TE-03 | APROVADO local | N | Controle preexistente preservado |
| TE-04 | APROVADO local | N | Hashes preservados |
| TE-05 | APROVADO local | N | Proprietário inalterado |
| TE-06 | APROVADO local | N | Diretório ausente não criado |
| TE-07 | APROVADO local | N | Inventário e inspeção; sem prova de transitórios |
| TE-08 | APROVADO local | N | Descritor antes/depois idêntico |
| TE-09 | APROVADO local | N | Token do executor não elevado; não substitui TF-04 |
| TE-10 | APROVADO local | W | Reinício e inspeção estática; sem auditoria global |
| TE-11 | PENDENTE | H | Sem ensaio independente offline nem captura completa |
| TE-12 | APROVADO local | N | Inventário → consulta → inventário; hash preservado |
| TF-01 | APROVADO local | W | Sete estados |
| TF-02 | APROVADO local | W | Cinco abas |
| TF-03 | PENDENTE | H | Falta inspeção visual do EXE |
| TF-04 | PENDENTE | H | Falta execução independente como usuário comum |
| TF-05 | APROVADO local | P | Perfil e saída exclusiva R02 |
| TF-06 | PENDENTE | H | Falta execução na ISO CCP x64 |
| TF-07 | PENDENTE | H | Falta execução offline |
| TF-08 | PENDENTE | H | Falta máquina sem runtime prévio |
| TF-09 | APROVADO local | P | Cópia removida por comando após ensaio de extração |
| TF-10 | PENDENTE | H | Parcial: regressão técnica acima; falta validação humana |

## Matriz R02 — 56 critérios

O texto normativo permanece na [matriz original](TESTES_002_B.md#critérios-e-rastreabilidade-individual). A tabela mantém as relações anteriores e acrescenta evidências da correção. Evidência local significa atendimento no alcance dos ensaios identificados, não aceite humano. Em especial, CS-10 não tem auditoria integral do Registro e CA-19/20 não comprovam escrita futura.

| Critério | Casos vinculados | Situação R02 |
| --- | --- | --- |
| CA-01 | TA-01 TA-02 TA-03 TE-01 J01 J02 | Evidência local |
| CA-02 | TA-01 TA-02 TA-03 TA-08 J03 | Evidência local |
| CA-03 | TA-09 TA-10 TA-12 | Evidência local |
| CA-04 | TA-01 TA-02 TA-03 TA-11 J02 J04 | Evidência local |
| CA-05 | TA-09 TA-10 TA-13 TD-03 | Evidência local |
| CA-06 | TA-04 TA-05 TA-06 TA-07 TA-08 J05–J18 | Evidência local |
| CA-07 | TA-11 TA-12 J04 | Evidência local |
| CA-08 | TA-12 | Evidência local |
| CA-09 | TB-01 TB-02 | Evidência local |
| CA-10 | TB-03 TB-04 TD-04 | Evidência local |
| CA-11 | TB-05 | Evidência local |
| CA-12 | TB-06 | Evidência local |
| CA-13 | TB-07 TB-09 | Evidência local |
| CA-14 | TB-08 | Evidência local |
| CA-15 | TC-01 TC-02 J19 | Evidência local |
| CA-16 | TB-04 TC-01 TC-03 J19 | Evidência local |
| CA-17 | TC-01 TC-04 J19 | Evidência local |
| CA-18 | TE-06 TA-12 | Evidência local |
| CA-19 | TC-05 TC-06 TE-07 TE-08 N01 N02 | Evidência local |
| CA-20 | TC-05 TC-06 | Evidência local |
| CA-21 | TC-07 TC-08 J19 | Evidência local |
| CA-22 | TD-01 TC-15 TC-16 | Evidência local |
| CA-23 | TC-11 TC-12 | Evidência local |
| CA-24 | TC-02 TC-13 TC-14 J20 | Evidência local |
| CA-25 | TC-08 TC-09 TC-10 TD-12 | Evidência local |
| CA-26 | TD-01 TD-12 | Evidência local |
| CA-27 | TD-02 | Evidência local |
| CA-28 | TD-01 TD-02 TD-03 TD-04 | Evidência local |
| CA-29 | TD-03 TD-04 TD-05 TD-06 TD-07 | Evidência local |
| CA-30 | TD-05 TD-06 TD-07 | Evidência local |
| CA-31 | TC-16 TD-03 TD-04 | Evidência local |
| CA-32 | TD-08 TD-09 | Evidência local |
| CA-33 | TD-11 TE-10 | Evidência local |
| CA-34 | TD-10 TD-11 J20 | Evidência local |
| CS-01 | TE-01 J02 | Evidência local |
| CS-02 | TE-02 | Evidência local |
| CS-03 | TE-03 | Evidência local |
| CS-04 | TE-03 TE-04 | Evidência local |
| CS-05 | TE-05 | Evidência local |
| CS-06 | TE-06 | Evidência local |
| CS-07 | TE-07 | Evidência local |
| CS-08 | TE-08 | Evidência local |
| CS-09 | TE-09 TF-04 | PENDENTE |
| CS-10 | TE-10 TD-11 | Evidência local |
| CS-11 | TE-11 S07 S08 S14 J13 J14 | PENDENTE |
| CS-12 | TE-12 | Evidência local |
| CR-01 | TF-01 | Evidência local |
| CR-02 | TF-02 | Evidência local |
| CR-03 | TF-03 TF-10 W01 | PENDENTE |
| CR-04 | TF-04 TE-09 | PENDENTE |
| CR-05 | TF-05 | Evidência local |
| CR-06 | TF-06 | PENDENTE |
| CR-07 | TF-07 TE-11 | PENDENTE |
| CR-08 | TF-05 TF-08 | PENDENTE |
| CR-09 | TF-09 | Evidência local |
| CR-10 | TF-10 S12 W01 | PENDENTE |

## Homologação independente — HR02

**Todos os 15 casos PENDENTES.** A redução é proposta pela regressão automatizada aprovada sem alteração de XAML, ícone, perfil ou lógica de edição. A revisão humana decide a suficiência. Usar apenas ambiente independente com ISO CCP, dados sintéticos e identificação da cópia por hash. Não alterar a Junction ou os controles operacionais. Registrar por ID resultado, evidência, data, responsável e ressalvas; incluir TD-07, TF-01/02/05/09. Nenhuma aprovação da R01 é transferida.

| ID | Situação | Ação e critério de aceite | Vínculo |
| --- | --- | --- | --- |
| HR02-01 | PENDENTE | Conferir EXE único, tamanho e SHA-256 da cópia R02. | TF-05 |
| HR02-02 | PENDENTE | Registrar ISO, edição, versão, build, x64, inventário de runtime e usuário comum. Confirmar ambiente já offline; não desinstalar runtime nem mudar a rede da estação. | TE-09/11, TF-04/06/07/08 |
| HR02-03 | PENDENTE | Abrir o EXE em ambiente TROCA-ARQ de homologação com Junction local equivalente e INI sintético conhecido; identificar automaticamente. | J02/03 |
| HR02-04 | PENDENTE | Conferir loja, pasta XML padrão e diagnóstico. | TA-01/02, TD-01 |
| HR02-05 | PENDENTE | Conferir falha de identificação, ausência de seleção presumida, escolha manual e bloqueio sem lojas. | TA-04/05/12/13 |
| HR02-06 | PENDENTE | Personalizar XML, trocar, voltar e restaurar o padrão. | TB-03/05/06 |
| HR02-07 | PENDENTE | Revalidar após mudança sintética; manter seleção e XML, recuperar após regularização. | TC-02/11/13/14, J20 |
| HR02-08 | PENDENTE | Em massa com DEBUG preexistente, bloquear e preservar o controle. | TC-07, TE-03/04/05 |
| HR02-09 | PENDENTE | Indicar XML com Junction não autorizada e confirmar bloqueio. | J19, N04 |
| HR02-10 | PENDENTE | Conferir Aplicar, Cancelar e X e o controle não editável. | TD-03 a 07, TB-08 |
| HR02-11 | PENDENTE | Percorrer sete estados e cinco abas, erro, repetição e retorno; bloquear configurações por mouse e teclado durante sessão. | TF-01/02, TD-08/09 |
| HR02-12 | PENDENTE | Editar descrição sintética, salvar na sessão e revisar diferenças com original preservado. | S12, W01, TF-10 |
| HR02-13 | PENDENTE | Conferir Explorer, janela, barra de tarefas, Alt+Tab, modal e redimensionamento. | TF-03 |
| HR02-14 | PENDENTE | Fechar e reabrir após personalização: nova identificação, sem recuperar a preferência. | TD-10/11, TE-10 |
| HR02-15 | PENDENTE | Conferir extração, resíduos, saída normal e código do processo; remover só a cópia identificada, sem limpar cache compartilhado. | TF-09/10 |

Parecer independente, auditorias adicionais e decisão de encerramento: pendentes.
