# CCP Editor NF-e

Projeto de um editor portátil de XML de NF-e modelo 55 para uso excepcional e exclusivo do suporte técnico da CCP, **antes da assinatura e da transmissão**. A integração pretendida é com o fluxo de depuração do ACBrMonitorPLUS; o editor não será o emissor da nota.

## Estado atual

CKP-001 · documentação inicial (001-D) concluída em 14/12/2026. A solução C#/WPF (001-E) foi aprovada após teste humano ([PR #3](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/3), [Issue #2](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/2)). A interface inicial (001-F) foi aprovada em 12/12 testes humanos ([PR #5](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/5), [Issue #4](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/4)).

**CKP-001 validado; encerramento condicionado ao merge do [PR #7](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/7).** Na etapa 001-G, o responsável técnico confirmou 8/8 testes independentes do mesmo EXE, incluindo execução offline como usuário comum sem Desktop Runtime .NET 10 pré-instalado. O resultado se limita ao [ambiente Windows 11 Pro informado](docs/PORTABILIDADE.md).

O [protótipo](CCP.EditorNFe.slnx) simula depuração, edição de descrições e revisão em memória, sem ler ou gravar XML fiscal nem acionar o ACBr. Não há release público nem cobertura integral dos campos. A homologação do ACBr e as validações fiscais e estruturais permanecem pendentes.

## Documentação

- [Requisitos e fluxo de atendimento](docs/REQUIREMENTS.md)
- [Arquitetura e distribuição](docs/ARCHITECTURE.md)
- [Interface e revisão das alterações](docs/UI_UX.md)
- [Segurança operacional](docs/SECURITY.md)
- [Planejamento e homologação](docs/ROADMAP.md)
- [Estado dos checkpoints](docs/CHECKPOINTS.md)

Para contribuir, consulte as [instruções do projeto](AGENTS.md) e o [histórico de mudanças](CHANGELOG.md). Não inclua dados reais de clientes.
