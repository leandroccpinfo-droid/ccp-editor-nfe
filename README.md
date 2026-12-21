# CCP Editor NF-e

Projeto de um editor portátil de XML de NF-e modelo 55 para uso excepcional e exclusivo do suporte técnico da CCP, **antes da assinatura e da transmissão**. A integração pretendida é com o fluxo de depuração do ACBrMonitorPLUS; o editor não será o emissor da nota.

## Estado atual

**CKP-001 — Fundação do projeto: CONCLUÍDO em 14/12/2026.**

- Solução C#/WPF aprovada na etapa 001-E (PR #3, Issue #2).
- Interface inicial aprovada em 12/12 testes humanos na etapa 001-F (PR #5, Issue #4).
- Portabilidade aprovada em 8/8 testes independentes na etapa 001-G (PR #7, Issue #6).
- Baseline de encerramento: `f9a59b58b929b5c4cebe62825a52e9e15a178cf7`.

**CKP-002 — Desenvolvimento funcional: EM ANDAMENTO.**

A etapa 002-A ([Issue #8](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/8)) incorporou o ícone oficial da CCP ao executável e à janela WPF. O versionamento público do ícone original foi autorizado pelo responsável técnico em 14/12/2026.

**Estado da etapa 002-A: CONCLUÍDA em 18/12/2026.**

- Implementação e revisão técnica aprovadas.
- Integridade do arquivo ICO original confirmada por SHA-256.
- Compilação Release concluída com sucesso.
- Testes manuais aprovados pelo responsável técnico.
- Homologação independente aprovada em 15/12/2026, com 10/10 testes concluídos com sucesso.
- Identidade visual aprovada, sem regressões funcionais identificadas.
- Perfil de publicação WinX64 preservado.

A etapa 002-A foi encerrada após aprovação técnica, consolidação documental, revisão final, integração autorizada do [Pull Request #9](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/9) à branch main e encerramento da [Issue #8](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/8).

- Baseline oficial de integração: `909646d67ef4d347032425df90d52011ee2bf1c4`.
- Sincronização da branch main local e remota confirmada.
- Encerramento formal sem necessidade de nova compilação, publicação ou repetição dos testes.

As evidências técnicas e o registro de encerramento estão disponíveis em [CHECKPOINTS.md](docs/CHECKPOINTS.md) e [PORTABILIDADE.md](docs/PORTABILIDADE.md).

O protótipo continua simulando depuração, edição de descrições e revisão em memória, sem ler ou gravar XML fiscal nem acionar o ACBr.

Não há release público nem cobertura integral dos campos. A homologação do ACBr e as validações fiscais e estruturais permanecem pendentes.

**002-B — Configuração operacional: implementada, em revisão e aguardando homologação independente.** [Issue #11](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/11) · [Testes e pendências](docs/TESTES_002_B.md).

Ao abrir, confira a loja identificada e o diagnóstico. Em **Configurações**, selecione uma das lojas encontradas, ajuste a pasta XML local se necessário e clique em **Aplicar**. Cancelar ou fechar a janela descarta a alteração. Trocar de loja restaura a pasta padrão. Nada é salvo para a próxima execução.

**Revalidar ambiente** pesquisa as lojas e confere a seleção vigente sem reler o INI. Não remova um controle preexistente para contornar o bloqueio. Mesmo com o ambiente aprovado, o início e a repetição apenas simulam uma sessão com dados sintéticos. A aplicação não cria o controle nem monitora a pasta XML.

As etapas 002-C a 002-I permanecem planejadas e dependem de autorização individual, Issue própria e branch correspondente.

Nenhuma etapa posterior será iniciada automaticamente.

## Ambiente corporativo de homologação

A publicação da etapa 002-A foi homologada em ambiente independente, utilizando a ISO padrão da CCP.

| Propriedade | Ambiente homologado |
| --- | --- |
| Sistema operacional | Windows 10 Enterprise LTSC 2021 |
| Versão | 21H2 |
| Build | 19044.7943 |
| Arquitetura | x64 |
| Distribuição | Executável único, self-contained |
| Execução offline | Aprovada |
| Execução como usuário comum | Aprovada |
| Execução sem Desktop Runtime .NET 10 previamente instalado | Aprovada |
| Testes independentes | 10/10 aprovados |

Em 16/12/2026, foi definido que as homologações futuras serão realizadas exclusivamente em ambientes Windows que utilizem o padrão corporativo da CCP.

Os resultados de portabilidade são específicos das publicações e dos ambientes efetivamente testados, não constituindo garantia de compatibilidade com outras versões ou configurações do Windows.

Consultar o [registro de portabilidade](docs/PORTABILIDADE.md) para identificação das publicações, evidências, resultados e limitações das validações.

## Documentação

- [Requisitos e fluxo de atendimento](docs/REQUIREMENTS.md)
- [Arquitetura e distribuição](docs/ARCHITECTURE.md)
- [Interface e revisão das alterações](docs/UI_UX.md)
- [Segurança operacional](docs/SECURITY.md)
- [Planejamento e homologação](docs/ROADMAP.md)
- [Estado dos checkpoints](docs/CHECKPOINTS.md)
- [Publicação e portabilidade](docs/PORTABILIDADE.md)

Para contribuir, consulte as [instruções do projeto](AGENTS.md) e o [histórico de mudanças](CHANGELOG.md). Não inclua dados reais de clientes.
