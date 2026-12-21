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
| 002-A | Incorporação do ícone oficial da CCP | CONCLUÍDA |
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

A etapa 002-A foi concluída em 18/12/2026, com a integração do [Pull Request #9](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/9) à branch main e o encerramento da [Issue #8](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/8).

Baseline oficial de integração da etapa 002-A: `909646d67ef4d347032425df90d52011ee2bf1c4`.

A incorporação do ícone não altera os requisitos funcionais, a arquitetura operacional ou as regras de segurança do projeto.

A validação técnica e a homologação independente foram aprovadas, com 10/10 testes independentes concluídos com sucesso. A revisão final, a integração autorizada à branch main e o encerramento da Issue #8 foram concluídos.

O registro definitivo de encerramento e as evidências da etapa 002-A estão documentados em [CHECKPOINTS.md](CHECKPOINTS.md) e [PORTABILIDADE.md](PORTABILIDADE.md).

A próxima etapa prevista é a 002-B — Configuração operacional de loja, caminhos e parâmetros.

As etapas 002-B a 002-I constituem planejamento preliminar e não representam autorização de implementação. A etapa 002-B depende de autorização específica do responsável técnico, definição de escopo, Issue própria e branch correspondente.

O CKP-002 permanece EM ANDAMENTO.

### Padrão corporativo de homologação

Decisão confirmada pelo responsável técnico em 16/12/2026.

As homologações futuras do CCP Editor NF-e deverão ser realizadas exclusivamente em ambientes Windows que utilizem o padrão corporativo da CCP.

O ambiente de referência atualmente identificado é:

- Sistema operacional: Windows 10 Enterprise LTSC 2021.
- Versão: 21H2.
- Build: 19044.7943.
- Arquitetura: x64.
- Instalação a partir da ISO padrão da CCP.
- Conjunto habitual de programas corporativos instalados.

#### Critérios de homologação

- Utilizar ambiente independente da máquina de desenvolvimento.
- Registrar edição, versão, build e arquitetura do Windows efetivamente testado.
- Conferir a integridade do executável distribuído pelo SHA-256.
- Validar a execução como usuário comum.
- Validar a execução offline.
- Validar a independência do Desktop Runtime .NET 10 previamente instalado.
- Conferir o comportamento dos arquivos auxiliares, temporários e da extração do runtime.
- Executar os testes de regressão funcional aplicáveis à etapa.
- Registrar os resultados e as limitações das evidências obtidas.

Não será exigida homologação em versões do Windows fora do padrão corporativo da CCP.

Eventuais atualizações do ambiente corporativo deverão ser registradas nas homologações correspondentes.

A matriz oficial de sistemas operacionais suportados pelo .NET 10 permanece como referência técnica de compatibilidade, não como exigência de homologação de todos os sistemas nela relacionados.

A decisão não altera o framework de destino, a arquitetura da aplicação ou o perfil de publicação WinX64.

Os registros históricos de portabilidade permanecem vinculados às respectivas publicações e aos ambientes efetivamente testados.

Consultar [PORTABILIDADE.md](PORTABILIDADE.md) para as evidências e os resultados das homologações realizadas.

## Pendências e riscos

- **ACBr:** comprovar em homologação, com nota sintética, se o controle pausa a emissão antes da assinatura, quando o XML fica completo, se o ACBr relê o arquivo modificado e se a remoção do controle permite retomada e assinatura do conteúdo corrigido. Conferir o resultado no emissor; gravar um arquivo não comprova retomada.
- **Lojas e sessões:** verificar isolamento dos caminhos e vínculo entre controle, XML e sessão. O padrão do arquivo de controle não contém número de loja; não presumir que lojas na mesma máquina estejam isoladas. Definir evidência de posse e procedimento de recuperação.
- **Integridade:** definir e testar critérios de completude, detecção de concorrência, preservação de conteúdo não editado, backup e substituição segura, inclusive sob falha de acesso ou interrupção.
- **Regras fiscais:** delimitar validações estruturais e de consistência, identificação de documentos protegidos e dependências de chave, tributos e totais antes de produção.
- **Portabilidade:** manter a conferência da matriz vigente do .NET 10 e realizar as homologações conforme o padrão corporativo da CCP. Registrar o ambiente efetivamente testado, as condições de permissão, a execução offline sem runtime previamente instalado, o comportamento dos arquivos auxiliares ou temporários e a remoção manual. A publicação 002-A possui homologação independente aprovada, com 10/10 testes concluídos. As publicações futuras deverão ser validadas individualmente. Não generalizar os resultados para versões, builds ou configurações do Windows que não tenham sido efetivamente testadas.
