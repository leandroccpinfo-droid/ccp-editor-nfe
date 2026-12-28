# Interface prevista

Janela clara, compacta, redimensionável e orientada à tarefa, inspirada no Windows 11. Priorizar a área útil de edição, sem menu lateral ou dashboard. Evitar excesso de cartões, ícones decorativos, sombras, indicadores repetidos e etapas desnecessárias.

## Estados e ações

| Estado ou tela | O que o suporte deve ver ou fazer |
| --- | --- |
| Início da depuração | Conferir loja e caminhos; acionar **Iniciar depuração**. |
| Aguardando XML | Ver a loja e a pasta em espera; distinguir espera de erro de leitura. |
| Editor da NF-e | Consultar o original e trabalhar nas cinco abas abaixo. |
| Revisão final | Comparar cada alteração antes da gravação definitiva. |
| Configurações | Janela modal: selecionar loja disponível, ajustar ou restaurar XML e consultar o controle fixo. |
| Conclusão | Distinguir gravação e liberação locais de sucesso da emissão; orientar conferência no emissor. |
| Erro ou sessão interrompida | Identificar a operação que falhou, o que foi preservado e o que precisa ser conferido antes de continuar. |

### Configuração operacional — 002-B

A janela principal exibe a loja, os caminhos e o resumo somente para consulta. **Revalidar ambiente** não altera a configuração. O diagnóstico expansível apresenta Aprovado, Falha ou Não verificado, com motivos e indicação de itens informativos. Uma ausência de loja mantém a aplicação aberta, sem liberar o início.

A janela modal substitui o painel anterior, preservando o estado funcional Configurações. A possibilidade anterior de editar o controle foi substituída pela consulta ao caminho fixo `C:\TEMPOR\DEBUG.txt`. Aplicar confirma em memória e revalida; Cancelar ou X descarta. A troca de loja restaura a pasta padrão mesmo antes de aplicar. A configuração só fica acessível no início, nunca na espera, edição, revisão, conclusão ou erro. Tentar novamente passa pela mesma validação de início. As operações fiscais continuam simuladas.

## Abas do editor

| Aba | Comportamento |
| --- | --- |
| Cabeçalho | Organizar os dados existentes no XML em grupos funcionais. |
| Tributações | Exibir os grupos presentes, inclusive os da reforma tributária quando existirem. Usar agrupamentos recolhíveis quando necessário. |
| Produtos | Lista de produtos à esquerda e detalhes à direita, com todos os campos existentes no item selecionado. **Salvar edição do produto** aplica a alteração somente ao estado interno da sessão. |
| Informações adicionais | Apresentar apenas grupos e campos existentes; não inventar tags ou campos fiscais. |
| XML bruto | Visualização técnica comparativa do original (somente leitura) e do XML em edição. |

## Revisão final

Exibir campo, item quando aplicável, valor original e novo valor. Diferenciar ausência, vazio e zero na comparação. A ação principal **Salvar XML e liberar ACBr** dependerá da revisão confirmada e das [verificações de segurança](SECURITY.md); falha na gravação ou validação não poderá liberar a emissão.

O rótulo histórico acima e os botões de simulação da 002-B não demonstram liberação do emissor. Na 002-C distinguir o controle removido, o alerta aguardando **OK manual** e a retomada efetivamente observada. Não exibir a retirada do controle como sucesso da visualização. Nenhuma alteração na interface do R03.

**REC-01 e REC-02 nas etapas 002-D e 002-H.** Ao descartar a edição, informar que o processamento no emissor continuará. Em falha, mostrar o último estado comprovado do XML, do backup e do controle e orientar o operador conforme a [recuperação](SECURITY.md#encerramento-e-recuperação). Não oferecer cancelamento do emissor, restauração presumida ou OK automático. Exibir o término observado separadamente da verificação de ausência de envio.

## Identidade visual proposta

Fonte preferencial: Segoe UI. Azul principal `#2563EB` para ações, azul escuro `#0F172A` para títulos, cinza de texto `#64748B`, borda `#E2E8F0`, fundo `#F3F6FA`, vermelho crítico `#DC2626` e branco `#FFFFFF`. Erros devem ser identificáveis por texto, não apenas por cor.
