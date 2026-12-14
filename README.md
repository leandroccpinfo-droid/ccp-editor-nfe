# CCP Editor NF-e

Projeto de um editor portátil de XML de NF-e modelo 55 para uso excepcional e exclusivo do suporte técnico da CCP, **antes da assinatura e da transmissão**. A integração pretendida é com o fluxo de depuração do ACBrMonitorPLUS; o editor não será o emissor da nota.

## Estado atual

CKP-001 · documentação inicial (001-D) concluída em 14/12/2026. A solução C#/WPF (001-E) foi aprovada após teste humano ([PR #3](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/3), [Issue #2](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/2)). A **001-F — Interface inicial** está em revisão. O [protótipo](CCP.EditorNFe.slnx) permite simular a depuração, editar descrições de produtos sintéticos e revisar as diferenças em memória. Não lê nem grava arquivos fiscais, não cobre todos os campos da NF-e e não aciona o ACBr. Não há executável publicado nem integração validada. O projeto prevê C# e .NET 10 com WPF/XAML para Windows 10/11 x64, nas versões compatíveis com o runtime. O funcionamento será offline, sem instalação obrigatória. A distribuição portátil ainda depende de testes em máquinas de destino.

## Documentação

- [Requisitos e fluxo de atendimento](docs/REQUIREMENTS.md)
- [Arquitetura e distribuição](docs/ARCHITECTURE.md)
- [Interface e revisão das alterações](docs/UI_UX.md)
- [Segurança operacional](docs/SECURITY.md)
- [Planejamento e homologação](docs/ROADMAP.md)
- [Estado dos checkpoints](docs/CHECKPOINTS.md)

Para contribuir, consulte as [instruções do projeto](AGENTS.md) e o [histórico de mudanças](CHANGELOG.md). Não inclua dados reais de clientes.
