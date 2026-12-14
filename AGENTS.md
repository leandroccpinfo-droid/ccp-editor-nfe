# Instruções para agentes

Antes de modificar o projeto, leia o [README](README.md), o [checkpoint atual](docs/CHECKPOINTS.md), o [planejamento](docs/ROADMAP.md) e os documentos de requisitos, arquitetura, interface e segurança indicados no README. Confira a branch, o estado da árvore e o escopo autorizado.

- Trabalhe somente na etapa autorizada. Preserve alterações existentes e decisões aprovadas; apresente divergências para revisão antes de mudar essas decisões.
- Diferencie requisito, proposta, premissa informada e resultado comprovado. Não declare uma etapa concluída, uma versão publicada ou uma integração validada sem evidência correspondente.
- Priorize as bibliotecas nativas do .NET. Não introduza dependências sem justificar a necessidade, as alternativas consideradas e o impacto na distribuição offline.
- Preserve o original e as proteções de sessão descritas em [Segurança](docs/SECURITY.md). Não transforme validação técnica em orientação fiscal nem faça recálculos silenciosos.
- Use somente dados sintéticos em testes públicos. Revise conteúdo e metadados antes de liberar qualquer fixture; as regras de exclusão não substituem essa revisão.
- Ao entregar uma etapa, informe mudanças, verificações realizadas e pendências. Não antecipe implementação, publicação ou operações no ambiente do cliente.
