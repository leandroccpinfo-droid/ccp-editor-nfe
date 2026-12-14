# Planejamento e critérios de comprovação

Consultar [Checkpoints](CHECKPOINTS.md) para o estado das etapas. Este roteiro não autoriza execução antecipada.

| Etapa | Entrega pretendida |
| --- | --- |
| 001-D | Documentação e governança para revisão humana. |
| 001-E | Criação da solução C#/WPF com o alvo aprovado. |
| 001-F | Desenvolvimento da interface inicial conforme a especificação. |
| 001-G | Compilação e verificação da portabilidade do pacote. |

## Pendências e riscos

- **ACBr:** comprovar em homologação, com nota sintética, se o controle pausa a emissão antes da assinatura, quando o XML fica completo, se o ACBr relê o arquivo modificado e se a remoção do controle permite retomada e assinatura do conteúdo corrigido. Conferir o resultado no emissor; gravar um arquivo não comprova retomada.
- **Lojas e sessões:** verificar isolamento dos caminhos e vínculo entre controle, XML e sessão. O padrão do arquivo de controle não contém número de loja; não presumir que lojas na mesma máquina estejam isoladas. Definir evidência de posse e procedimento de recuperação.
- **Integridade:** definir e testar critérios de completude, detecção de concorrência, preservação de conteúdo não editado, backup e substituição segura, inclusive sob falha de acesso ou interrupção.
- **Regras fiscais:** delimitar validações estruturais e de consistência, identificação de documentos protegidos e dependências de chave, tributos e totais antes de produção.
- **Portabilidade:** conferir a matriz vigente do .NET 10 e registrar versões de Windows x64 efetivamente testadas, condições de permissão, execução offline sem runtime pré-instalado, arquivos auxiliares ou temporários e remoção manual. Não generalizar resultados para todas as versões do Windows 10/11.
