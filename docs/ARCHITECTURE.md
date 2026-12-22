# Arquitetura

| Aspecto | Decisão aprovada |
| --- | --- |
| Desenvolvimento | C#, .NET 10, VS Code; SDK 10.0.405 validado no checkpoint 001-A |
| Interface | Aplicativo desktop WPF/XAML, sem WebView |
| Plataforma inicial | Windows 10/11 x64, observando edição e versão na matriz de compatibilidade do .NET 10 |
| Operação | Local e offline, sem banco de dados, servidor ou instalação obrigatória |
| XML | Priorizar bibliotecas nativas: System.Xml para leitura segura e LINQ to XML para manipulação |

## Separação de responsabilidades prevista

A configuração resolve os caminhos da loja. O controle de sessão acompanha a origem do XML e a posse do arquivo de depuração. O editor mantém o original somente leitura separado do documento de trabalho: salvar um produto atualiza a sessão, não o disco. As abas representam o mesmo documento em edição, sem reconstruí-lo a partir de uma lista fixa de campos.

A revisão compara os dois estados. A validação do documento deve ser independente dos controles WPF, para admitir futuras regras por campo. A gravação coordena backup, substituição, verificação e só então liberação do controle, conforme [Segurança](SECURITY.md).

## Distribuição pretendida

Publicação self-contained e single-file para Windows x64, para que a máquina cliente não precise de SDK nem de instalação prévia do runtime da aplicação. A etapa 001-G gerou o primeiro EXE local e observou a extração de DLLs nativas. Consulte o [perfil, as evidências e o roteiro de validação independente](PORTABILIDADE.md). O empacotamento não comprova por si só a portabilidade.

## Configuração operacional — decisões aprovadas na 002-B

O responsável técnico aprovou DT-01 a DT-09 após a Fase 1 da [Issue #11](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/11).

| Decisão | Aplicação |
| --- | --- |
| DT-01 | AccessCheck com token efetivo duplicado para representação. Nenhum teste de escrita. |
| DT-02 | ACBr: atributos e acesso ao caminho; XML e TEMPOR: atributos, listagem e adição aparente de arquivo. Controle: existência, sem conteúdo. |
| DT-03 | Caminhos absolutos em disco local confirmado, sem seguir redirecionamentos inseguros, inclusive em caminhos fixos. |
| DT-04 | Janela modal de configurações, um dos sete estados. |
| DT-05 | Loja alterável somente na janela modal. Aplicar confirma a cópia, Cancelar/X descarta. A troca restaura a pasta padrão. |
| DT-06 | Acesso a configurações somente no início; início e repetição passam pela mesma validação. |
| DT-07 | INI ambíguo ou com valores divergentes exige escolha manual. |
| DT-08 | Executor separado, sem pacotes externos. Ambiente sintético somente nos testes. |
| DT-09 | [Registro permanente dos critérios, resultados e homologação](TESTES_002_B.md). |

A janela principal mantém uma única configuração imutável em memória. O validador coordena a leitura inicial, as 99 consultas determinísticas e o diagnóstico sem depender dos controles WPF. O contrato de ambiente oferece somente consultas; o adaptador Windows não implementa escrita. A leitura da chave não usa APIs de perfil do Windows nem persiste configurações. Não há cache de caminhos por loja.

Consultas rodam fora da thread visual, com comandos bloqueados durante a validação. Atualizar a lista não muda a configuração aplicada. A janela modal não escreve no estado da sessão demonstrativa. O projeto de testes referencia a aplicação, nunca o contrário; o executável operacional não possui opção para ignorar validações.
