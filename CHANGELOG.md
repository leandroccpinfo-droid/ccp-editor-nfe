# Histórico de mudanças

## Unreleased

### 002-C — Conferência operacional da loja 01 (29/12/2026)

- [C01 a C08 e prova dirigida de concorrência](docs/TESTES_002_C.md#conferência-prévia-da-loja-01-em-29122026). Autorização recebida. Pasta ocupada e sessão não iniciada. Cinco casos adicionais aprovados somente em TEMP.

### 002-C — Preparação da retomada na loja 01 (28/12/2026)

- Registrados [RO-11 a RO-18, DT-C05-01 revisada e diagnóstico de esquema](docs/RETOMADA_002_C_LOJA_01.md).
- Instrumento restrito à massa sintética, backup externo, revalidação e acompanhamento da resposta final. Regressão de 221 casos aprovada. Aplicativo e proteções gerais preservados. Ensaio operacional suspenso até confirmação específica.

### 002-C — Investigação do envoltório nfeProc (28/12/2026)

- [Relatório técnico e proposta DT-C05-01](docs/INVESTIGACAO_002_C_NFEPROC.md) com cronologia do monitor, evidências dos componentes, código de referência e XSD locais. Mantida a recusa de edição.
- Adicionados E01 a E20 e corrigida a montagem da entrada com DTD em M11. Sem mudança no analisador ou aplicativo.

### 002-C — Conferência da quantidade após nova visualização (28/12/2026)

- [Amostra sintética posterior](docs/TESTES_002_C.md#conferência-após-a-correção-da-quantidade) conferida somente em leitura. Diagnóstico de quantidade do produto-alvo incluído nos testes, com bloqueio de edição preservado.

### 002-C — Visualização acompanhada na loja 01 (28/12/2026)

- [C05 reprovado por falta do item](docs/TESTES_002_C.md#visualização-acompanhada-na-loja-01). REC-01 concluída com o XML intacto e retomada manual. Sem comprovação de edição, releitura ou ausência de transmissão.
- Instrumentos MAS-01 parametrizados para a loja 01 e regressão histórica da 04. A mudança de cenário não altera o aplicativo.

### 002-C — Recuperação e massa de visualização (28/12/2026)

- Registrados [REC-01, REC-02 e MAS-01](docs/REQUIREMENTS.md#recuperação-e-massa-do-ensaio) e seus efeitos na 002-D e na 002-H. Restauração após falha de gravação permanece pendente.
- Adicionada comparação da alteração sintética em memória e exercitada a substituição em diretório temporário exclusivo. Sem mudança no aplicativo.

### 002-C — Preparação do ensaio acompanhado no SGL-3000 (23/12/2026)

- [Observação passiva e testes de posse](docs/TESTES_002_C.md#preparação-do-ensaio-acompanhado). Testes da instrumentação em separado do ensaio real. Sem ativação do controle operacional ou mudança no editor.

### 002-C — Preparação da visualização sem transmissão (23/12/2026)

- [Critérios C01 a C08 e roteiro do operador](docs/TESTES_002_C.md). O procedimento informado distingue a pausa no emissor, a retirada do controle próprio e o OK manual. Ensaio real pendente.
- Adicionados dois scripts de observação e teste com amostras sintéticas em memória. Sem alteração no aplicativo, na publicação ou nos caminhos da 002-B.

### 002-C — Avaliação inicial na estação (23/12/2026)

- [Inventário passivo e condições para homologação](docs/TESTES_002_C.md). Há destinos compartilhados e o isolamento do emissor permanece sem comprovação. Nenhuma mudança funcional ou emissão.

### 002-B — Validação do candidato na estação (23/12/2026)

- Seis execuções do R03 com saída normal, seleção manual, revalidação, bloqueios e edição simulada. [Cobertura e limitações](docs/VALIDACAO_002_B_ESTACAO.md). Identificação automática positiva e aceite final pendentes.

### 002-B — Validação local R03 (23/12/2026)

- O executor reprova eventos de rede gerenciados na execução principal e na reabertura. Dois controles HTTP em memória confirmam a saída de erro.
- Regressão WPF com Junction, INI, controle e diretórios sintéticos no Windows. [Relatório R03](docs/TESTES_002_B_R03.md) com 114/114 verificações locais, 65/72 casos e 48/56 critérios com evidência local. Fontes da aplicação preservadas. Sem homologação ou release.

### 002-B — R02 local em homologação (22/12/2026)

- HI-04-OC01: identificação inicial pelo INI fixo com uma única Junction local validada em ARQ. Demais caminhos continuam estritos. Sem mudanças de interface ou de distribuição.
- [Regressão e pendências R02](docs/TESTES_002_B_R02.md): 103 verificações automatizadas sem falhas, incluindo 20 novos casos J. Publicação local separada da R01. Sem homologação independente nem release.

### 002-B — Implementação inicial em revisão, sem homologação independente

- Identificação inicial da loja, seleção manual e personalização da pasta XML em memória, com configuração modal e descarte ao cancelar.
- Diagnóstico preliminar com permissões passivas, proteção contra redirecionamentos e revalidação obrigatória antes do início e da repetição simulados.
- A regra anterior de controle configurável foi substituída pelo caminho fixo `C:\TEMPOR\DEBUG.txt`, compartilhado e somente para consulta.
- [Matriz de testes da Issue #11](docs/TESTES_002_B.md). Sem integração com o ACBr, sem XML fiscal real e sem release.

### Histórico anterior à 002-B

### Adicionado

- Etapa 002-A (Issue #8): incorporação do ícone oficial da CCP (`logo-ccp2.ico`) ao executável e à janela WPF, com versionamento público autorizado pelo responsável técnico em 14/12/2026.
- Configuração das propriedades `ApplicationIcon` e `Window.Icon`, utilizando recursos nativos do WPF, sem novas dependências ou alterações funcionais.
- Perfil de publicação local win-x64 (001-G aprovada): o responsável técnico confirmou 8/8 testes independentes no ambiente informado. CKP-001 concluído em 14/12/2026, após integração do PR #7 e encerramento da Issue #6. Sem release público.
- Protótipo navegável da etapa 001-F aprovado após 12/12 testes humanos (PR #5, Issue #4): sete estados, cinco abas, edição de descrições e comparação com o original, somente em memória.
- Solução C#/WPF em .NET 10 com janela de protótipo, sem edição fiscal ou integração com o ACBr.

### Validação

- Etapa 002-A: integridade do ICO original confirmada por SHA-256, compilação Release bem-sucedida e testes manuais aprovados pelo responsável técnico.
- Nova publicação local do executável com identidade visual da CCP, mantendo o perfil de publicação WinX64.
- Homologação independente da publicação 002-A aprovada em 15/12/2026, com 10/10 testes concluídos com sucesso.
- Validação realizada em ambiente independente, utilizando a ISO padrão da CCP: Windows 10 Enterprise LTSC 2021, versão 21H2, build 19044.7943, arquitetura x64.
- Execução offline como usuário comum, sem Desktop Runtime .NET 10 previamente instalado, com integridade SHA-256 da cópia confirmada.
- Exibição do ícone no Windows Explorer, janela WPF, barra de tarefas e Alt+Tab aprovada, sem regressões funcionais identificadas.
- Identificação do ambiente e conferência complementar dos diretórios padrão do runtime registradas em 16/12/2026.
- Etapa 002-A concluída em 18/12/2026, após aprovação técnica, revisão final, integração do Pull Request #9 à branch main e encerramento da Issue #8.
- Baseline oficial de integração da etapa 002-A: `909646d67ef4d347032425df90d52011ee2bf1c4`.
- Sincronização da branch main local e remota confirmada, com preservação dos commits de implementação e consolidação documental.
- Encerramento formal sem necessidade de nova compilação, publicação ou repetição dos testes de portabilidade.
- Nenhum executável versionado ou disponibilizado em release público.

### Documentação

- Regularização documental do encerramento do CKP-001.
- Abertura do CKP-002 — Desenvolvimento funcional.
- Registro da implementação, das evidências de compilação, da publicação local e da homologação independente da etapa 002-A.
- Definição do padrão corporativo de homologação da CCP, confirmada pelo responsável técnico em 16/12/2026.
- Homologações futuras restritas aos ambientes Windows que utilizem o padrão corporativo da CCP, sem exigência de testes em outras versões do sistema operacional.
- Preservação dos registros históricos de portabilidade do CKP-001, vinculados à publicação e ao ambiente efetivamente testados.
- Atualização dos checkpoints, do planejamento e dos critérios de homologação, sem autorização antecipada das etapas 002-B a 002-I.
- Registro documental pós-merge do encerramento definitivo da etapa 002-A, incluindo a baseline de integração, a conclusão do Pull Request #9 e o encerramento da Issue #8.
- Preservação das evidências técnicas, dos resultados de homologação e das limitações das publicações 001-G e 002-A.
- CKP-002 permanece EM ANDAMENTO. A etapa 002-B — Configuração operacional de loja, caminhos e parâmetros — permanece PLANEJADA e depende de autorização específica do responsável técnico.
- Registro inicial dos requisitos, da arquitetura, da interface prevista, da segurança operacional e do planejamento do CKP-001. Nenhuma versão publicada.
