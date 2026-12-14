# Requisitos operacionais

**Escopo aprovado para o MVP:** edição assistida de NF-e modelo 55 antes da assinatura e transmissão. O suporte copiará o executável para a máquina emissora, acompanhará uma intervenção e, após conferir a operação, removerá o executável manualmente. Não haverá serviço permanente, monitoramento contínuo ou inicialização com o Windows.

## Ambiente da loja

| Recurso | Padrão previsto |
| --- | --- |
| Arquivo de controle | `C:\TEMPOR\DEBUG.txt` |
| Pasta XML da loja 01 | `C:\ACBrMonitorPLUS01\XML\` |

Os dois caminhos deverão ser configuráveis. O sufixo de loja varia de 01 a 99. **Premissa informada pelo responsável técnico:** cada loja tem seu ambiente de depuração e existe somente o XML da nota em emissão na pasta correspondente. Isso não comprova que um arquivo encontrado pertence à sessão: se a identificação for ambígua, não prosseguir.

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
