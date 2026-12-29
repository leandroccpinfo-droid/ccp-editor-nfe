# Requisitos operacionais

**Escopo aprovado para o MVP:** edição assistida de NF-e modelo 55 antes da assinatura e transmissão. O suporte copiará o executável para a máquina emissora, acompanhará uma intervenção e, após conferir a operação, removerá o executável manualmente. Não haverá serviço permanente, monitoramento contínuo ou inicialização com o Windows.

## Ambiente da loja

| Recurso | Padrão previsto |
| --- | --- |
| Arquivo de controle | `C:\TEMPOR\DEBUG.txt` |
| Pasta XML da loja 01 | `C:\ACBrMonitorPLUS01\XML\` |

**Decisão substituída na 002-B:** anteriormente os dois caminhos seriam configuráveis. Agora apenas a pasta XML aceita personalização. O controle é fixo em `C:\TEMPOR\DEBUG.txt` e compartilhado por todas as lojas. O sufixo de loja varia de 01 a 99.

A 002-B lê somente para identificação inicial a chave Loja de [Empresa] em `C:\AFM-3000\ARQ\CCPinfo.ini`. Aceita um ou dois dígitos de 1 a 99. Identificação ausente, inválida, ambígua ou sem diretório exige escolha manual, sem presumir 01. Somente diretórios confirmados em `C:\ACBrMonitorPLUSNN` entram na lista; isso não comprova instalação ou execução de serviço.

**Revisão R02 — HI-04-OC01:** para a identificação inicial, aceitar ARQ convencional ou uma única Junction local validada em `C:\AFM-3000\ARQ`. O INI continua fixo, somente leitura. Rejeitar qualquer outro redirecionamento na cadeia e exigir seleção manual quando a origem não puder ser confirmada. Não estender a exceção a XML, ACBr, TEMPOR ou DEBUG. Ver [segurança](SECURITY.md).

A configuração é volátil. Cada troca de loja restaura o XML padrão, inclusive na volta. Inicialização, aplicação, revalidação manual e início ou repetição da simulação verificam o ambiente. Fora da inicialização, preservar a seleção e a pasta aplicada, sem reler o INI ou escolher outra loja. A seleção manual válida regulariza a identificação. Falhas e consultas obrigatórias inconclusivas impedem o avanço, não a abertura.

**Limite da 002-B:** nenhuma das operações reais de controle, leitura, edição ou gravação do fluxo futuro abaixo foi autorizada nesta etapa.

**Premissa informada pelo responsável técnico:** cada loja tem seu ambiente de depuração e existe somente o XML da nota em emissão na pasta correspondente. Isso não comprova que um arquivo encontrado pertence à sessão: se a identificação for ambígua, não prosseguir.

## Depuração no emissor e ensaio da 002-C

**Atualização de 28/12/2026.** As [regras RO-11 a RO-18](RETOMADA_002_C_LOJA_01.md#ro-11-a-ro-18) registram o relato sobre a geração por solicitação, a pasta temporária e o primeiro alerta do SGL0502B. Uma nova visualização da mesma nota pode gerar conteúdo diferente. Exigir pasta inicialmente vazia, criação nova e integridade restrita à mesma sessão. A presença na pasta não prova origem. A revisão da DT-C05-01 está limitada ao ensaio sintético da loja 01. Não alterar a regra do aplicativo ou extrapolar o resultado para emissão.

**Informação do responsável em 23/12/2026, ainda sem comprovação no ensaio.** AFM-3000 e SGL-3000 consultam o controle vazio antes de iniciar a operação. O emissor apresenta alertas de depuração. A primeira janela permitiria editar o XML temporário já gerado na pasta da loja. O relato inicial mencionou 35 dígitos. A [conferência de um arquivo preexistente](TESTES_002_C.md#conferência-posterior-do-nome-informado) encontrou 44 dígitos seguidos de `-nfe.xml`. Confirmar o formato no primeiro alerta. Não inferir validade da chave, origem ou posse pelo nome.

Para a 002-C usar exclusivamente **Visualização da NF-e** com massa sintética autorizada e sem transmissão. O responsável informa que a visualização utiliza a mesma pasta da emissão. Esse modo é distinto da configuração de ambiente fiscal. Não emitir, assinar para teste ou transmitir à SEFAZ. O [roteiro de comprovação](TESTES_002_C.md) separa as hipóteses da evidência observada.

## Recuperação e massa do ensaio

**28/12/2026 · Decisões operacionais do responsável técnico.** Aplicam-se à visualização acompanhada no SGL-3000 da loja reservada. A prova do comportamento real continua na [matriz da 002-C](TESTES_002_C.md#critérios-revisados-e-evidências-exigidas).

| ID | Conduta informada |
| --- | --- |
| REC-01 | Se a edição não puder ser feita, o processamento já iniciado deve chegar ao estado terminal sem a alteração pretendida. Nem o emissor nem o monitor oferecem cancelamento intermediário. |
| REC-02 | Após editar, o processamento também segue até o fim. Um erro pode aparecer só no término. Não encerrar processos, parar serviços ou forçar o fechamento de janelas. A restauração do original após falha de gravação permanece sem comprovação. |
| MAS-01 | Na loja 01, trocar uma única descrição sintética de `PRODUTO 1` para `PRODUTO TESTE BETA`. Preservar integralmente os demais campos. Conferir BETA na prévia da mesma operação. |

**Alteração de cenário de 28/12/2026.** O responsável substituiu a loja 04 pela 01 para este ensaio. A entrada anterior `PRODUTO TESTE ALFA` permanece na regressão histórica da loja 04. Não alterar a seleção de loja, os caminhos padrão ou as regras de negócio da 002-B. Na loja 01 usar somente **Visualizar NF** no SGL0525 em HML, sem emissão ou envio. A configuração de homologação não bloqueia transmissões por si. Resultado em [C05](TESTES_002_C.md#visualização-acompanhada-na-loja-01).

Descartar uma mudança em memória não interrompe o emissor. A conclusão operacional não autoriza envio, remoção automática do controle nem restauração. Aplicar a [conduta por estado](SECURITY.md#encerramento-e-recuperação). Um erro final não demonstra ausência de transmissão.

## Fluxo pretendido (não homologado)

1. Abrir a ferramenta na máquina responsável pela emissão.
2. Identificar ou selecionar a loja e conferir os caminhos.
3. Acionar **Iniciar depuração**.
4. Criar o arquivo de controle vazio, sem sobrescrever um existente.
5. Na 002-C, o operador solicita a visualização no emissor e mantém o primeiro alerta aberto.
6. Identificar o XML temporário da sessão e carregá-lo somente quando completo e sem proteção. Verificar o estado anterior à assinatura.
7. Editar em memória, sem alterar o arquivo monitorado.
8. Revisar as diferenças e confirmar as alterações.
9. Preservar uma cópia do original fora da pasta monitorada.
10. Gravar o XML corrigido e verificar o arquivo gravado.
11. Remover o controle da própria sessão apenas após confirmação e sucesso das verificações.
12. Conferir o estado da janela após a remoção. Aguardar o **OK manual** do operador no primeiro alerta. Nunca automatizar o clique.
13. Comprovar retomada, releitura da mudança e reflexo na visualização da mesma nota, sem transmissão. A retirada do controle isoladamente não comprova retomada.
14. Encerrar e remover manualmente a cópia de teste identificada, respeitando a política de recuperação.

## Política de edição

O MVP deverá exibir todos os campos presentes, sem lista inicial de bloqueios por campo fiscal. Prever restrições futuras sem eliminar as verificações documentais. Revisão, consistência, validação estrutural, preservação do original e tratamento seguro de erros são obrigatórios. Documentos assinados ou autorizados não poderão ser alterados.

Antes de uso em produção, analisar dependências de mudanças na chave de acesso, tributos, valores e totais. Não recalcular tributos silenciosamente. Validação técnica não constitui orientação fiscal ou contábil. A [interface](UI_UX.md) especifica como editar e revisar; a [política de segurança](SECURITY.md) define quando interromper.
