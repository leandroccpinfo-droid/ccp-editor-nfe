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
| 002-B | Configuração operacional de loja, caminhos e parâmetros | AGUARDANDO HOMOLOGAÇÃO FINAL · [validação consultiva](VALIDACAO_002_B_ESTACAO.md) |
| 002-C | Comprovação do fluxo de depuração do emissor com ACBrMonitorPLUS | BLOQUEADA · [Autorização recebida, condições iniciais de C02 e C03 pendentes](TESTES_002_C.md#conferência-prévia-da-loja-01-em-29122026) |
| 002-D | Controle, identificação e isolamento de sessão | PLANEJADA |
| 002-E | Leitura segura do XML e preservação do original | PLANEJADA |
| 002-F | Editor funcional baseado no conteúdo real do XML | PLANEJADA |
| 002-G | Revisão das alterações e validação documental | PLANEJADA |
| 002-H | Gravação segura, backup, revalidação e liberação do ACBr | PLANEJADA |
| 002-I | Homologação funcional, segurança e portabilidade | PLANEJADA |

### Regras de execução do CKP-002

- Cada etapa exige escopo autorizado e Issue própria antes da implementação. Sem autorização para criar uma Issue ausente, limitar o trabalho à preparação documental permitida.
- Seguir a [regra de vigência](PROTOCOLO_DESENVOLVIMENTO_AUTONOMO.md#vigência). A preparação e a aprovação humana precedem a integração autorizada à `main`. Após integrá-lo, confirmar a autorização efetiva do primeiro ciclo.
- Trabalhar em branch por etapa, a partir da predecessora validada ou de uma branch de integração exclusiva do ciclo. [Integrações internas](PROTOCOLO_DESENVOLVIMENTO_AUTONOMO.md#branches-dependentes) exigem autorização expressa do ciclo. Não exigir merge intermediário na `main`.
- Aplicar os [estados de progressão](PROTOCOLO_DESENVOLVIMENTO_AUTONOMO.md#estados-e-progressão-técnica). Avançar para a etapa autorizada quando a revisão, os testes técnicos obrigatórios e as dependências estiverem comprovados. Registrar provas equivalentes e diferir verificações humanas não impeditivas, mantendo-as pendentes até a homologação final.
- A homologação técnica do ACBr deverá comprovar as premissas operacionais antes da implementação definitiva dos mecanismos de sessão, leitura e gravação.
- O planejamento poderá ser refinado conforme as evidências obtidas durante a homologação, mediante aprovação do responsável técnico.
- Os requisitos de segurança, preservação do XML original e revisão das alterações permanecem obrigatórios.
- Não utilizar dados reais de clientes em testes públicos.
- Uma autorização única pode cobrir as repetições previstas de commit, push, criação e atualização de Issues e PRs Draft e publicação local de candidatos. Respeitar os destinos e limites sem repetir pedidos já atendidos. Preservar artefatos anteriores. Não versionar executáveis.
- Manter a revisão técnica. Exigir aprovação humana específica para ações de maior risco, merge na `main`, encerramento definitivo de Issue e release oficial. Nunca habilitar merge automático na `main`.

A etapa 002-A foi concluída em 18/12/2026, com a integração do [Pull Request #9](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/9) à branch main e o encerramento da [Issue #8](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/8).

Baseline oficial de integração da etapa 002-A: `909646d67ef4d347032425df90d52011ee2bf1c4`.

A incorporação do ícone não altera os requisitos funcionais, a arquitetura operacional ou as regras de segurança do projeto.

A validação técnica e a homologação independente foram aprovadas, com 10/10 testes independentes concluídos com sucesso. A revisão final, a integração autorizada à branch main e o encerramento da Issue #8 foram concluídos.

O registro definitivo de encerramento e as evidências da etapa 002-A estão documentados em [CHECKPOINTS.md](CHECKPOINTS.md) e [PORTABILIDADE.md](PORTABILIDADE.md).

### Dependências para avançar

| Etapa | Condição a verificar |
| --- | --- |
| 002-B | Revisar o diff da R02, comprovar os controles necessários ao próximo cenário e registrar a cobertura por ID na [matriz de pendências](CHECKPOINTS.md#pendências-da-r02). Não encerrar a Issue #11 antes da homologação independente. |
| 002-C | Exigir autorização e base tecnicamente validada da 002-B. Levar adiante apenas pendências sem impacto impeditivo. Comprovar em ambiente autorizado o fluxo real do ACBr descrito em [pendências e riscos](#pendências-e-riscos). |
| 002-D | Comprovar a 002-C e validar posse, isolamento e concorrência. Conforme [REC-01 e REC-02](REQUIREMENTS.md#recuperação-e-massa-do-ensaio), acompanhar o emissor até o estado terminal, inclusive sem edição. Não liberar automaticamente falhas ou estados incertos. |
| 002-E a 002-H | Respeitar a sequência de leitura segura, edição, revisão e gravação. Comprovar vínculo com a sessão, completude, preservação do original e proteção contra concorrência antes das operações dependentes. Exigir backup, verificação da gravação e confirmação de posse antes de liberar o controle. |
| 002-H | Em falha de substituição, distinguir original intacto, mudança verificada e destino inconclusivo. Preservar backup e controle. Avaliar a restauração em separado antes de depender dela. Não presumir reversão nem cancelamento. |
| 002-I | Concentrar a homologação humana independente do produto final no padrão CCP. Reconciliar por ID todas as verificações diferidas e exigir aceite antes da conclusão. |

A implementação original da 002-B segue a [Issue #11](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/11) e a [matriz de testes](TESTES_002_B.md). Ver a [R02 em homologação](TESTES_002_B_R02.md) e o [ciclo autorizado](CHECKPOINTS.md#ciclo-funcional-ckp-002--002-b-a-002-i).

O CKP-002 permanece EM ANDAMENTO.

### Padrão corporativo de homologação

**Atualização de 23/12/2026.** O responsável determinou desenvolvimento e validações exclusivamente na estação atual. O padrão anterior fica como referência histórica e de critérios pendentes. Não exigir infraestrutura separada para progressão técnica. Registrar o ambiente efetivo, conservar a homologação humana final e deixar pendente cada condição sem evidência, inclusive operação offline ou ausência prévia de runtime. Ver [decisão e limites](CHECKPOINTS.md#validação-na-estação-atual).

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

- **Depuração no emissor.** No ensaio atual da 002-C, usar apenas a visualização da MAS-01 no SGL-3000. Observar XML temporário, primeiro alerta, estado sem assinatura, alteração controlada, remoção do controle próprio e OK manual. Comprovar releitura, retomada, reflexo na prévia e ausência de transmissão. Não inferir assinatura, autorização fiscal ou comportamento de emissão a partir da prévia.
- **Lojas e sessões:** verificar isolamento dos caminhos e vínculo entre controle, XML e sessão. O padrão do arquivo de controle não contém número de loja; não presumir que lojas na mesma máquina estejam isoladas. Definir evidência de posse e procedimento de recuperação.
- **Integridade:** definir e testar critérios de completude, detecção de concorrência, preservação de conteúdo não editado, backup e substituição segura, inclusive sob falha de acesso ou interrupção.
- **Regras fiscais:** delimitar validações estruturais e de consistência, identificação de documentos protegidos e dependências de chave, tributos e totais antes de produção.
- **Portabilidade.** Manter a conferência da matriz vigente do .NET 10 e realizar as homologações conforme o padrão corporativo da CCP. Registrar o ambiente efetivamente testado, as condições de permissão, a execução offline sem runtime previamente instalado, o comportamento dos arquivos auxiliares ou temporários e a remoção manual. A publicação 002-A possui homologação independente aprovada, com 10/10 testes concluídos. Cada candidato requer evidência técnica própria. Concentrar o aceite humano independente na publicação final. Não generalizar resultados para versões, builds ou configurações que não tenham sido efetivamente testadas.
