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

## Fluxo pretendido (não homologado)

1. Abrir a ferramenta na máquina responsável pela emissão.
2. Identificar ou selecionar a loja e conferir os caminhos.
3. Acionar **Iniciar depuração**.
4. Criar o arquivo de controle vazio, sem sobrescrever um existente.
5. Aguardar o ACBr gerar o XML da nota.
6. Identificar o arquivo da sessão e carregá-lo somente quando completo.
7. Editar em memória, sem alterar o arquivo monitorado.
8. Revisar as diferenças e confirmar as alterações.
9. Preservar uma cópia do original fora da pasta monitorada.
10. Gravar o XML corrigido e verificar o arquivo gravado.
11. Remover o controle da própria sessão apenas após confirmação e sucesso das verificações.
12. Conferir no sistema emissor a continuidade da emissão.
13. Encerrar e remover manualmente o executável.

## Política de edição

O MVP deverá exibir todos os campos presentes, sem lista inicial de bloqueios por campo fiscal. Prever restrições futuras sem eliminar as verificações documentais. Revisão, consistência, validação estrutural, preservação do original e tratamento seguro de erros são obrigatórios. Documentos assinados ou autorizados não poderão ser alterados.

Antes de uso em produção, analisar dependências de mudanças na chave de acesso, tributos, valores e totais. Não recalcular tributos silenciosamente. Validação técnica não constitui orientação fiscal ou contábil. A [interface](UI_UX.md) especifica como editar e revisar; a [política de segurança](SECURITY.md) define quando interromper.
