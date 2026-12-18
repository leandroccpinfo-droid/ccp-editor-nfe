# Histórico de mudanças

## Unreleased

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
- Etapa 002-A tecnicamente validada, aguardando encerramento documental, revisão final e integração autorizada do Pull Request #9.
- Nenhum executável versionado ou disponibilizado em release público.

### Documentação

- Regularização documental do encerramento do CKP-001.
- Abertura do CKP-002 — Desenvolvimento funcional.
- Registro da implementação, das evidências de compilação, da publicação local e da homologação independente da etapa 002-A.
- Definição do padrão corporativo de homologação da CCP, confirmada pelo responsável técnico em 16/12/2026.
- Homologações futuras restritas aos ambientes Windows que utilizem o padrão corporativo da CCP, sem exigência de testes em outras versões do sistema operacional.
- Preservação dos registros históricos de portabilidade do CKP-001, vinculados à publicação e ao ambiente efetivamente testados.
- Atualização dos checkpoints, do planejamento e dos critérios de homologação, sem autorização antecipada das etapas 002-B a 002-I.
- Registro inicial dos requisitos, da arquitetura, da interface prevista, da segurança operacional e do planejamento do CKP-001. Nenhuma versão publicada.
