# CCP Editor NF-e

Projeto de um editor portátil de XML de NF-e modelo 55 para uso excepcional e exclusivo do suporte técnico da CCP, **antes da assinatura e da transmissão**. A integração pretendida é com o fluxo de depuração do ACBrMonitorPLUS; o editor não será o emissor da nota.

## Estado atual

CKP-001 · documentação inicial (001-D) concluída em 14/12/2026. A solução C#/WPF (001-E) foi aprovada após teste humano ([PR #3](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/3), [Issue #2](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/2)). A interface inicial (001-F) foi aprovada em 12/12 testes humanos ([PR #5](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/5), [Issue #4](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/4)).

A **001-G — Publicação local e portabilidade** está em revisão. O EXE único do [protótipo](CCP.EditorNFe.slnx) foi testado na máquina de desenvolvimento: simula depuração, edição de descrições e revisão em memória, sem ler ou gravar XML fiscal nem acionar o ACBr. Não há release público, cobertura integral dos campos ou integração validada. A portabilidade e a execução offline ainda dependem do [teste independente em Windows x64 sem runtime Desktop pré-instalado](docs/PORTABILIDADE.md).

## Documentação

- [Requisitos e fluxo de atendimento](docs/REQUIREMENTS.md)
- [Arquitetura e distribuição](docs/ARCHITECTURE.md)
- [Interface e revisão das alterações](docs/UI_UX.md)
- [Segurança operacional](docs/SECURITY.md)
- [Planejamento e homologação](docs/ROADMAP.md)
- [Estado dos checkpoints](docs/CHECKPOINTS.md)

Para contribuir, consulte as [instruções do projeto](AGENTS.md) e o [histórico de mudanças](CHANGELOG.md). Não inclua dados reais de clientes.
