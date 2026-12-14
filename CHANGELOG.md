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
- Nova publicação local do executável com identidade visual da CCP. Validação independente de portabilidade ainda não confirmada para este novo executável.
- Encerramento formal da etapa 002-A pendente de revisão final, validação de portabilidade e integração do Pull Request.

### Documentação

- Regularização documental do encerramento do CKP-001.
- Abertura do CKP-002 — Desenvolvimento funcional.
- Registro inicial dos requisitos, da arquitetura, da interface prevista, da segurança operacional e do planejamento do CKP-001. Nenhuma versão publicada.
