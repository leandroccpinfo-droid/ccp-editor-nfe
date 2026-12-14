# Segurança operacional

Requisitos para a implementação futura, não controles já implementados.

| Momento | Condição para prosseguir | Em caso de falha |
| --- | --- | --- |
| Início | Criar o controle vazio exclusivamente para a sessão da loja. | Se já existir, não sobrescrever, excluir nem assumir sessão externa. |
| Leitura | Confirmar origem e completude do XML. Desabilitar DTD e resolução de entidades externas. Verificar modelo, assinatura e autorização. | Não abrir arquivo incompleto ou de outra sessão; bloquear edição de documento assinado ou autorizado. |
| Edição | Preservar namespaces, atributos, grupos e campos não modificados. Distinguir tag ausente de valor vazio ou zero. | Não preencher lacunas por suposição. Manter o original somente leitura. |
| Preparação da gravação | Exigir revisão e confirmação; verificar estrutura, consistência e alterações concorrentes em relação ao original carregado. | Não substituir o arquivo nem liberar o controle se houver divergência. |
| Substituição | Criar e conferir backup do original fora da pasta monitorada antes de substituir. Evitar gravação parcial e proteger o intervalo entre a checagem de concorrência e a substituição. | Manter o controle e indicar a situação do original, do backup e do arquivo de destino. |
| Liberação | Reler e verificar o XML efetivamente gravado; confirmar que o controle ainda pertence à sessão. | Não remover o controle se falhar gravação ou validação. Se falhar a remoção, não anunciar liberação. |

## Encerramento e recuperação

Fechar a aplicação não deve remover silenciosamente o controle. Em sessão interrompida, apresentar ao suporte a loja, os caminhos e o estado verificável do XML, do backup e do controle. Não retomar por mera presença do arquivo nem repetir automaticamente a substituição. Quando a posse ou o estado não puder ser comprovado, preservar os arquivos e solicitar conferência do operador.

## Dados e repositório

Não transmitir dados pela internet nem armazenar dados fiscais ou pessoais desnecessários. O backup operacional não é massa de teste. Não publicar XML real, certificados, credenciais, chaves privadas ou logs sensíveis. Usar somente dados sintéticos nos testes públicos. O versionamento de uma fixture XML exige revisão explícita e exceção individual no diretório de testes indicado no [.gitignore](../.gitignore).
