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

## Validação preliminar da 002-B

A regra anterior de caminho configurável foi substituída: `C:\TEMPOR\DEBUG.txt` é fixo, comum às lojas e somente para consulta. A 002-B não cria, remove, lê conteúdo ou assume controle. Existência, diretório homônimo, acesso incerto ou falha de consulta impedem o início. Somente nome ausente, com TEMPOR e direitos confirmados, permite considerar o controle ausente naquele instante. Não há reserva nem garantia de exclusividade.

Antes de abrir o INI ou consultar qualquer diretório ou controle, validar a sintaxe e consultar a associação DOS da letra localmente. Aceitar somente destino NT direto de disco local identificado; uma unidade não reconhecida, mapeada ou substituída não é sondada pelo caminho informado. Abertura por nome NT de volume com NtOpenFile e OBJ_DONT_REPARSE, sem seguir junções intermediárias ou finais. Essa política conservadora também recusa junções locais. Não consultar o conteúdo dos XMLs.

AccessCheck avalia o descritor do diretório aberto e o token efetivo de representação. Máscaras específicas: 0x80 (atributos) no ACBr; 0x83 (atributos, listar e adicionar arquivo) no XML e em TEMPOR. Uma negativa é falha; consulta impossível é não verificada. As duas bloqueiam se obrigatórias. Sem alterações de privilégios, ACL, proprietário, elevação ou arquivos de prova.

**Permissões aparentemente suficientes. A validação é preliminar e não garante o sucesso de futuras operações de gravação.** Direitos de leitura e substituição de um XML específico e de remoção do controle próprio não estão comprovados. Também não se verificam espaço, bloqueios por processos, antivírus ou mudanças posteriores. A posse e a concorrência continuam fora desta etapa.

Não registrar conteúdo ou outros dados do INI. A identificação inicial falha não impede seleção manual válida. O diagnóstico distingue falhas independentes de verificações que dependem de diretório não confirmado. Não informar instalação ou atividade de serviço por mera existência de uma pasta.
