# Instruções para agentes

**Vigência.** A preparação e a aprovação humana do texto precedem a integração autorizada à `main`. O [protocolo](docs/PROTOCOLO_DESENVOLVIMENTO_AUTONOMO.md#vigência) entra em vigor com essa integração. Para iniciar o primeiro ciclo, confira o SHA integrado e a autorização efetiva do responsável. Até lá, respeite as regras integradas e o escopo específico concedido.

Antes de modificar o projeto, leia o [README](README.md), o [checkpoint atual](docs/CHECKPOINTS.md), o [planejamento](docs/ROADMAP.md) e os documentos de requisitos, arquitetura, interface e segurança indicados no README. Consulte também o [histórico](CHANGELOG.md), a [portabilidade](docs/PORTABILIDADE.md), o protocolo, o roteiro de testes e o último relatório da etapa. Confira branch, baseline, árvore, índice, artefatos, Issue, PR e comentários aplicáveis. Informe divergências antes de alterar.

- Trabalhe somente nas etapas expressamente autorizadas. Preserve alterações existentes e decisões aprovadas. Apresente divergências para revisão antes de mudar essas decisões.
- Diferencie requisito, proposta, premissa informada e resultado comprovado. Não declare uma etapa concluída, uma versão publicada ou uma integração validada sem evidência correspondente.
- Priorize as bibliotecas nativas do .NET. Não introduza dependências sem justificar a necessidade, as alternativas consideradas e o impacto na distribuição offline.
- Preserve o original e as proteções de sessão descritas em [Segurança](docs/SECURITY.md). Não transforme validação técnica em orientação fiscal nem faça recálculos silenciosos.
- Use somente dados sintéticos em testes públicos. Revise conteúdo e metadados antes de liberar qualquer fixture. As regras de exclusão não substituem essa revisão.
- Ao entregar uma etapa, informe mudanças, verificações realizadas e pendências. Não antecipe implementação, publicação ou operações no ambiente do cliente.

## Execução após a entrada em vigor do protocolo

- Execute análise, planejamento, implementação, testes, correções, regressão e documentação dentro do ciclo aprovado, sem pedir nova aprovação para cada tarefa rotineira. Gere candidatos locais apenas quando autorizados, em destinos exclusivos.
- Para avançar entre etapas autorizadas, comprove a aprovação dos testes técnicos obrigatórios e o atendimento das dependências. Registre o [estado da etapa](docs/PROTOCOLO_DESENVOLVIMENTO_AUTONOMO.md#estados-e-progressão-técnica). Aceite prova técnica equivalente quando o critério permitir. Leve verificações humanas não impeditivas, ainda pendentes, à homologação independente final. Preserve os IDs e as evidências.
- Não adie a homologação técnica real do ACBr na 002-C para depois das implementações que dependem dela. Em caso de conflito, suspenda a ação afetada e registre o motivo.
- Obtenha decisão humana específica para mudar escopo, requisitos, arquitetura ou dependências com impacto operacional, acessar clientes ou dados reais, instalar, elevar privilégios ou alterar ACLs ou rede.
- Registre o checkpoint antes de interromper ou trocar de contexto. Preserve alterações locais, índice e artefatos. Não descarte trabalho para resolver divergências.

## Fluxo no GitHub

Cada etapa de implementação exige Issue e branch próprias. Uma autorização única do ciclo pode abranger todas as repetições previstas de commit, push, criação e atualização de Issues e PRs Draft e publicação local de candidatos. Confira os tipos de ação e destinos incluídos. Não solicite nova aprovação para repetições cobertas. Sem permissão, mantenha minutas e diff locais. Se faltar a Issue obrigatória, limite-se à preparação permitida.

Siga a [estratégia Git](docs/PROTOCOLO_DESENVOLVIMENTO_AUTONOMO.md#branches-dependentes). É possível trabalhar a partir da predecessora validada sem merge intermediário na `main`. Integre entre branches internas somente quando a autorização do ciclo indicar origens e destinos. Registre bases, commits, arquivos, comandos, resultados, limitações, pendências e SHA por etapa.

Use PR Draft com referência à Issue sem fechamento automático. Publique somente conteúdo não confidencial e exemplos sintéticos. Não versione executáveis. Exija revisão e aprovação humana específica para merge na `main`, encerramento definitivo de Issue e release oficial. Nunca habilite merge automático na `main`.
