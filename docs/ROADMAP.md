# Planejamento e critérios de comprovação

Consultar [Checkpoints](CHECKPOINTS.md) para o estado das etapas. Este roteiro não autoriza execução antecipada.

| Etapa | Entrega pretendida |
| --- | --- |
| 001-D | Documentação e governança para revisão humana. |
| 001-E | Criação da solução C#/WPF com o alvo aprovado. |
| 001-F | Desenvolvimento da interface inicial conforme a especificação. |
| 001-G | Compilação e verificação da portabilidade do pacote. |

## CKP-002 — Desenvolvimento funcional

Iniciado em 14/12/2026, após a conclusão do CKP-001.

| Etapa | Entrega pretendida | Estado |
| --- | --- | --- |
| 002-A | Incorporação do ícone oficial da CCP | EM VALIDAÇÃO FINAL |
| 002-B | Configuração operacional de loja, caminhos e parâmetros | PLANEJADA |
| 002-C | Homologação técnica do fluxo de depuração do ACBr | PLANEJADA |
| 002-D | Controle, identificação e isolamento de sessão | PLANEJADA |
| 002-E | Leitura segura do XML e preservação do original | PLANEJADA |
| 002-F | Editor funcional baseado no conteúdo real do XML | PLANEJADA |
| 002-G | Revisão das alterações e validação documental | PLANEJADA |
| 002-H | Gravação segura, backup, revalidação e liberação do ACBr | PLANEJADA |
| 002-I | Homologação funcional, segurança e portabilidade | PLANEJADA |

### Regras de execução do CKP-002

- Cada etapa deverá possuir escopo autorizado e Issue própria.
- A implementação deverá ocorrer em branch específica, preservando a main.
- Nenhuma etapa posterior poderá ser iniciada automaticamente.
- A homologação técnica do ACBr deverá comprovar as premissas operacionais antes da implementação definitiva dos mecanismos de sessão, leitura e gravação.
- O planejamento poderá ser refinado conforme as evidências obtidas durante a homologação, mediante aprovação do responsável técnico.
- Os requisitos de segurança, preservação do XML original e revisão das alterações permanecem obrigatórios.
- Não utilizar dados reais de clientes em testes públicos.
- Não publicar executáveis ou criar releases sem autorização específica.
- Todo Pull Request deverá passar por revisão técnica e aprovação humana antes do merge.

A etapa 002-A está registrada na Issue #8. A incorporação do ícone não altera os requisitos funcionais, a arquitetura operacional ou as regras de segurança do projeto.

As etapas 002-B a 002-I constituem planejamento preliminar e não representam autorização de implementação.

## Pendências e riscos

- **ACBr:** comprovar em homologação, com nota sintética, se o controle pausa a emissão antes da assinatura, quando o XML fica completo, se o ACBr relê o arquivo modificado e se a remoção do controle permite retomada e assinatura do conteúdo corrigido. Conferir o resultado no emissor; gravar um arquivo não comprova retomada.
- **Lojas e sessões:** verificar isolamento dos caminhos e vínculo entre controle, XML e sessão. O padrão do arquivo de controle não contém número de loja; não presumir que lojas na mesma máquina estejam isoladas. Definir evidência de posse e procedimento de recuperação.
- **Integridade:** definir e testar critérios de completude, detecção de concorrência, preservação de conteúdo não editado, backup e substituição segura, inclusive sob falha de acesso ou interrupção.
- **Regras fiscais:** delimitar validações estruturais e de consistência, identificação de documentos protegidos e dependências de chave, tributos e totais antes de produção.
- **Portabilidade:** conferir a matriz vigente do .NET 10 e registrar versões de Windows x64 efetivamente testadas, condições de permissão, execução offline sem runtime pré-instalado, arquivos auxiliares ou temporários e remoção manual. Não generalizar resultados para todas as versões do Windows 10/11.
