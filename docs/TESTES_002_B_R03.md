# 002-B · R03 — revisão técnica e auditoria local

**Continuidade na própria estação.** A [validação posterior](VALIDACAO_002_B_ESTACAO.md) registra os ensaios do EXE e substitui a condição anterior de retomada. Preservam-se os resultados deste relatório.

**23/12/2026 · Codex · Etapa em desenvolvimento. Progressão bloqueada.** [Issue #11](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/11) e [PR #15 Draft](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/15) contra `integration/ckp-002-continuo`. Base `328196c6fe925c48faa3cf8fe683526e6560b40e`. Código da R02 em `6bb319444f587c60a14dea4b2f3453b4f07f59d3`. Testes e [candidato R03](PORTABILIDADE.md#publicação-r03) em `d9d971394de1f0de589696825d37381a117c6e94`. Windows Professional 26H2 x64 26300.10251, token não elevado, SDK 10.0.405. Ambiente de desenvolvimento.

## Revisão do diff

Revisados o delta `3064112..6bb3194` (18 arquivos) e os controles herdados da [implementação inicial](TESTES_002_B.md). O commit `d9d9713` afeta sete arquivos do executor. O diff de `src` contra `6bb3194` está vazio. O manifesto das 17 fontes coincide com a publicação R02. Revisão do código concluída para esses SHAs. A validação operacional ainda exige as provas indicadas abaixo.

| Requisitos da #11 | Decisão examinada e resultado |
| --- | --- |
| 01 a 07 | [Leitor](../src/CCP.EditorNFe/InitialIni.cs), [INI](../src/CCP.EditorNFe/StoreIdentifier.cs) e [validador](../src/CCP.EditorNFe/EnvironmentValidator.cs). O aplicativo fixa a origem. O leitor percorre componentes pelo handle do pai, restringe o ponto de montagem a ARQ, valida o nome substituto e verifica volume, identidade e bytes em três passagens. Abre o arquivo para leitura e recusa cadeia inconclusiva. O leitor sintético é compilado separadamente. J01 a J20, TA e A03/A08/A09 cobrem seleção e recusas. A verificação não autentica o vínculo comercial da loja nem toda mudança transitória. |
| 08 a 14 | [Adaptador](../src/CCP.EditorNFe/WindowsOperationalEnvironment.cs), [permissões](../src/CCP.EditorNFe/WindowsPermissionEvaluator.cs) e [caminhos](../src/CCP.EditorNFe/OperationalConfiguration.cs). A consulta geral mantém a recusa de redirecionamento. O controle compartilhado é consultado sem ler conteúdo. Consultas obrigatórias inconclusivas impedem o início. AccessCheck avalia direitos aparentes, sem garantir gravação futura. TB, TC, TE, N01 a N04 e A04 a A07 sustentam o alcance local. |
| 15 a 20 | [Janela](../src/CCP.EditorNFe/MainWindow.xaml.cs) e [modal](../src/CCP.EditorNFe/SettingsWindow.xaml.cs). Aplicar revalida, Cancelar e fechamento descartam a cópia. O início e a repetição revalidam. A guarda impede acesso às configurações durante a simulação. TD, TF-01/02, S09 a S12 e W01 cobrem os comandos, estados e revisão em memória. A automação não exercitou entrada física. |

**Falha corrigida.** O [executor](../tests/CCP.EditorNFe.Tests/Program.cs) anterior apenas imprimia o total geral e desviava a reabertura antes de observar eventos. O [observador](../tests/CCP.EditorNFe.Tests/NetworkObserver.cs) agora cobre a execução principal, o modo de Junction e a janela em processo separado. Qualquer evento observado de System.Net.Http, NameResolution, Sockets, Security ou Quic leva à saída 20 nos modos normais. O pai exige saída zero da reabertura normal. O observador conta eventos sem gravar o conteúdo.

Os controles isolados exigem exatamente um RequestStart de HTTP e resposta em memória. Falha da janela ou evento anterior ao estímulo dá código 3, ausência da prova HTTP dá 4. O pai só aceita 20 nesses dois controles deliberados. Nenhum transporte ou resolução de nomes foi necessário. A prova positiva exercitou o provedor HTTP. Não foi induzido tráfego nos outros provedores.

## Execução reproduzível

Na raiz da árvore de continuação, com TEMP local e massa sintética exclusiva, executar em PowerShell e conferir a saída de cada comando. O projeto tem executor próprio.

```powershell
dotnet restore CCP.EditorNFe.slnx
dotnet build CCP.EditorNFe.slnx -c Release --no-restore
dotnet run --project tests/CCP.EditorNFe.Tests -c Release --no-build
git diff --check
git diff --cached --check
```

O ensaio inicial de `--junction` passou em 20/20. O processo `--nova-janela` saiu com 0. Os modos `--controle-http` e `--nova-janela --controle-http` saíram com 20. A primeira suíte ampliada passou em 113/113. Acentos na saída redirecionada do filho estavam incorretos. Após padronizar UTF-8, reutilizar a preparação verificada de Junction em N04 e acrescentar A11, restore concluído e build Release com 0 avisos e 0 erros. **Execução final com 114 IDs distintos, 0 falhas, saída 0.** Diferença vazia entre IDs executados e esperados. Não somar rodadas.

### Matriz de execução local

Os critérios e resultados detalhados da [matriz R02](TESTES_002_B_R02.md) permanecem históricos. A tabela registra uma nova execução. Todos os IDs de cada intervalo aprovado abaixo passaram individualmente em 23/12. Os resultados se limitam à modalidade indicada.

| IDs | Resultado R03 e evidência |
| --- | --- |
| TA-01 a 13, TB-01 a 09 | 22 aprovados. Identificação, lojas, configuração e troca de pasta por regras e WPF. |
| TC-01 a 16, TD-01 a 12 | 28 aprovados. Diagnóstico, permissões, revalidação, modal, bloqueios e reabertura. TD-07 via SystemCommands.CloseWindow. |
| TE-01 a 10, TE-12 | 11 aprovados no alcance local. Integridade de INI, controle, descritor e XML sintéticos, inventário e reinício. |
| TF-01, TF-02 | 2 aprovados em WPF. Sete estados e cinco abas. |
| TF-05, TF-09 | 2 aprovados no alcance local da publicação. Inventário, conferência, cópia e remoção sem execução do EXE. |
| S01 a S15, N01 a N04, W01 | 20 aprovados. S14 com zero eventos gerenciados. N01 com máscaras 0x80 e 0x83, N02 com descritor em memória. W01 preservou original, escape, revisão, ícone e dimensões mínimas. |
| J01 a J20 | 20 aprovados nas modalidades [já descritas](TESTES_002_B_R02.md#hi-04-oc01--resultados-individuais). J13 sem consulta ou abertura, J14 com cinco consultas simuladas e zero aberturas. J16 trocou ARQ e bloqueou antes da leitura. J17 teve troca recusada por compartilhamento e uma leitura do original. |

**A01 a A11** são complementares. Os cenários A03 a A11 usam [WPF e consultas locais](../tests/CCP.EditorNFe.Tests/LocalScenario.cs) em TEMP, com mapeamento restrito do executor. A lista de lojas é delimitada pela massa. A aplicação publicada permanece sem substituição de caminhos.

| ID | Resultado aprovado e observado | Vínculo |
| --- | --- | --- |
| A01 | Controle HTTP em memória no processo de prova principal, quatro eventos, um início, saída 20. | TE-11 |
| A02 | Mesmo resultado após abrir e fechar a janela no processo de prova de reabertura. Em ambos os modos normais houve zero eventos e saída 0. | TE-11, TD-10 |
| A03 | Junction real em ARQ, INI sintético íntegro, loja 4 normalizada para 04, pasta padrão e diagnóstico corretos. | HR02-03/04 |
| A04 | Após alterar o INI e remover a pasta personalizada, bloqueou sem recriar. Recuperou após restauração mantendo loja, pasta e uma identificação. | HR02-07 |
| A05 | DEBUG preexistente após aprovação bloqueou no início. Conteúdo e descritor de segurança permaneceram idênticos. | HR02-08, TE-03 a 05 |
| A06 | Junction na pasta XML personalizada bloqueou com falha no diagnóstico. Destino preservado. | HR02-09 |
| A07 | Diretório regular restaurado e controle ausente liberaram a simulação sem outra identificação. | HR02-07 |
| A08 | Nova janela releu o INI. Loja 01 indisponível, sem seleção presumida ou pasta anterior. | HR02-05/14 |
| A09 | Seleção manual de 04 restabeleceu a pasta padrão e liberou o início. | HR02-05 |
| A10 | Ao fechar, só o INI previsto no destino de dados, com valor sintético definido pelo executor. TEMPOR e as duas pastas XML vazias. | TE-07/10 |
| A11 | FileSystemWatcher durante revalidação, início, cancelamento e fechamento. Quatro notificações de remoção de marcadores de controle confirmadas, sem notificação inesperada. | TE-07/10, HR02-15 |

A11 observa quatro diretórios sem recursão. Após fechar a janela, o próprio executor cria e remove um marcador exclusivo por diretório para verificar a entrega. Nenhum marcador é usado pela aplicação ou para aferir permissões. Observação sujeita aos limites de entrega do Windows, sem atribuição global por processo.

**Totais principais.** 63 casos automatizados e 2 verificações de publicação dão 65/72. Os 51 complementares ficam fora dos 72. Critérios com evidência local no alcance da [matriz de aceite](TESTES_002_B_R02.md#matriz-r02--56-critérios) são CA-01 a 34, CS-01 a 08, CS-10, CS-12, CR-01, CR-02, CR-05 e CR-09, total 48/56.

## Pendências e roteiro para o laboratório

Preservar todos os [15 casos originais](TESTES_002_B_R02.md#homologação-independente--hr02) como pendentes de execução independente na R02. Manter candidato, hash, ID, data, ambiente, operador, esperado, observado, evidência e ressalvas por ensaio. Uma prova da R03 ou da entrega final não atesta execução retroativa da R02.

| IDs | Cobertura local e próxima verificação |
| --- | --- |
| HR02-01, HR02-02 | Pertinente a cada cópia. Conferir hash, tamanho, EXE único e registrar ISO CCP, build, x64, usuário comum, condição já offline e inventário do runtime. |
| HI-04-OC01, HR02-03, HR02-04 | J02/J03 e A03 passaram em massa isolada. Comprovar no EXE em laboratório TROCA-ARQ com INI sintético conhecido, Junction local validada, loja, pasta e diagnóstico esperados antes de depender dessa origem. |
| HR02-05, HR02-06, HR02-07 | TA, TB, S02, A04 e A07 a A09 sustentam falha, seleção manual, troca, restauração e revalidação. Reconciliar com o EXE incluindo ausência de lojas. |
| HR02-08, HR02-09 | A05/A06, J19, N04 e TE-03 a 05 sustentam bloqueios em Windows. Na cópia identificada conferir controle preexistente intacto e recusa de redirecionamento operacional. |
| HR02-10, HR02-11, HR02-12, HR02-13 | Exercitar Aplicar, Cancelar e X, bloqueio por mouse e teclado, sete estados, cinco abas, erro, repetição, diferenças, original e ícone nas superfícies do Windows. Completar TF-10 com 001-F, 001-G, 002-A e 002-B. |
| HR02-14, HR02-15 | Reiniciar após personalização e conferir ausência de preferência, extração, resíduos, saída normal e código. Remover apenas a cópia conferida. Correlacionar operações de arquivos e Registro com o processo. |

**Sete casos e oito critérios em aberto.** TE-11 e CS-11 exigem visibilidade de tentativas gerenciadas e nativas do EXE e filhos. TF-03, TF-04, TF-06, TF-07, TF-08 e TF-10 dependem das verificações visuais, de portabilidade e regressão completa. Permanecem pendentes CS-09, CR-03, CR-04, CR-06, CR-07, CR-08 e CR-10. Preservar as parcelas humanas diferíveis até a 002-I conforme a [classificação individual](CHECKPOINTS.md#pendências-da-r02).

**Limites técnicos.** O observador não abrange processos externos de preparação em PowerShell, código nativo, chamadas sem eventos ou o EXE distribuído. Não houve auditoria completa de comunicação, Registro, arquivos transitórios ou resíduos. Na consulta local não se encontrou Procmon no PATH nem serviço ou log operacional Sysmon acessível. Negativas com ACL instalada continuam sem prova. Não houve alteração de permissões, instalação, elevação ou mudança de rede.

**Condição de retomada.** Identificar laboratório CCP autorizado, massa TROCA-ARQ sintética e meios autorizados de auditoria de rede, arquivos e Registro por processo e filhos. Executar as provas técnicas impeditivas, registrar resultados por ID e rever o diff se houver mudança. Só após validação e integração interna da 002-B cabe abrir a etapa 002-C e comprovar o fluxo real do ACBr. Nenhum ensaio fiscal foi executado.
