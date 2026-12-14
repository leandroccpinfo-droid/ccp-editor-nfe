# CCP Editor NF-e

Projeto de um editor portátil de XML de NF-e modelo 55 para uso excepcional e exclusivo do suporte técnico da CCP, **antes da assinatura e da transmissão**. A integração pretendida é com o fluxo de depuração do ACBrMonitorPLUS; o editor não será o emissor da nota.

## Estado atual

**CKP-001 — Fundação do projeto: CONCLUÍDO em 14/12/2026.**

- Solução C#/WPF aprovada na etapa 001-E (PR #3, Issue #2).
- Interface inicial aprovada em 12/12 testes humanos na etapa 001-F (PR #5, Issue #4).
- Portabilidade aprovada em 8/8 testes independentes na etapa 001-G (PR #7, Issue #6).
- Baseline de encerramento: `f9a59b58b929b5c4cebe62825a52e9e15a178cf7`.

**CKP-002 — Desenvolvimento funcional: EM ANDAMENTO.**

A etapa 002-A (Issue #8) incorpora o ícone oficial da CCP ao executável e à janela WPF. O versionamento público do ícone original foi autorizado pelo responsável técnico em 14/12/2026.

A implementação, a compilação Release e os testes manuais foram aprovados. O encerramento formal da etapa depende da revisão final e da integração do Pull Request, observadas as verificações de portabilidade.

O protótipo continua simulando depuração, edição de descrições e revisão em memória, sem ler ou gravar XML fiscal nem acionar o ACBr.

Não há release público nem cobertura integral dos campos. A homologação do ACBr e as validações fiscais e estruturais permanecem pendentes.

## Documentação

- [Requisitos e fluxo de atendimento](docs/REQUIREMENTS.md)
- [Arquitetura e distribuição](docs/ARCHITECTURE.md)
- [Interface e revisão das alterações](docs/UI_UX.md)
- [Segurança operacional](docs/SECURITY.md)
- [Planejamento e homologação](docs/ROADMAP.md)
- [Estado dos checkpoints](docs/CHECKPOINTS.md)

Para contribuir, consulte as [instruções do projeto](AGENTS.md) e o [histórico de mudanças](CHANGELOG.md). Não inclua dados reais de clientes.
