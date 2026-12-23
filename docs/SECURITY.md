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

Na [visualização da 002-C](TESTES_002_C.md), a retirada do controle próprio e o OK manual do primeiro alerta são eventos separados. O operador só confirma depois da verificação da alteração e da retirada segura. **OK não é cancelamento.** O responsável confirmou a existência de recuperação segura. Antes de criar o controle compartilhado, confirmar com o operador os passos concretos diante de falha, inclusive após a edição. Revalidar a exclusividade entre emissores e lojas e o vínculo com uma massa sintética autorizada. Em falha, parar o ensaio e seguir exclusivamente a sequência confirmada. Diante de dúvida, preservar a janela, o controle e os arquivos e comunicar o responsável. Não automatizar o alerta ou apagar o controle por caminho sem comprovar identidade e posse.

Fechar a aplicação não deve remover silenciosamente o controle. Em sessão interrompida, apresentar ao suporte a loja, os caminhos e o estado verificável do XML, do backup e do controle. Não retomar por mera presença do arquivo nem repetir automaticamente a substituição. Quando a posse ou o estado não puder ser comprovado, preservar os arquivos e solicitar conferência do operador.

## Dados e repositório

Não transmitir dados pela internet nem armazenar dados fiscais ou pessoais desnecessários. O backup operacional não é massa de teste. Não publicar XML real, certificados, credenciais, chaves privadas ou logs sensíveis. Usar somente dados sintéticos nos testes públicos. O versionamento de uma fixture XML exige revisão explícita e exceção individual no diretório de testes indicado no [.gitignore](../.gitignore).

## Validação preliminar da 002-B

A regra anterior de caminho configurável foi substituída: `C:\TEMPOR\DEBUG.txt` é fixo, comum às lojas e somente para consulta. A 002-B não cria, remove, lê conteúdo ou assume controle. Existência, diretório homônimo, acesso incerto ou falha de consulta impedem o início. Somente nome ausente, com TEMPOR e direitos confirmados, permite considerar o controle ausente naquele instante. Não há reserva nem garantia de exclusividade.

Antes de abrir o INI ou consultar qualquer diretório ou controle, validar a sintaxe e consultar a associação DOS da letra localmente. Aceitar somente destino NT direto de disco local identificado; uma unidade não reconhecida, mapeada ou substituída não é sondada pelo caminho informado. Abertura por nome NT de volume com NtOpenFile e OBJ_DONT_REPARSE, sem seguir junções intermediárias ou finais. A política original recusava inclusive junções locais. Na R02 essa recusa continua para a inspeção geral, com a única exceção de identificação descrita abaixo. Não consultar o conteúdo dos XMLs.

AccessCheck avalia o descritor do diretório aberto e o token efetivo de representação. Máscaras específicas: 0x80 (atributos) no ACBr; 0x83 (atributos, listar e adicionar arquivo) no XML e em TEMPOR. Uma negativa é falha; consulta impossível é não verificada. As duas bloqueiam se obrigatórias. Sem alterações de privilégios, ACL, proprietário, elevação ou arquivos de prova.

**Permissões aparentemente suficientes. A validação é preliminar e não garante o sucesso de futuras operações de gravação.** Direitos de leitura e substituição de um XML específico e de remoção do controle próprio não estão comprovados. Também não se verificam espaço, bloqueios por processos, antivírus ou mudanças posteriores. A posse e a concorrência continuam fora desta etapa.

Não registrar conteúdo ou outros dados do INI. A identificação inicial falha não impede seleção manual válida. O diagnóstico distingue falhas independentes de verificações que dependem de diretório não confirmado. Não informar instalação ou atividade de serviço por mera existência de uma pasta.

## Exceção do INI na R02

Apenas na inicialização, para `C:\AFM-3000\ARQ\CCPinfo.ini`. A leitura de conteúdo é única por identificação; consultas de metadados não são novas identificações. Aplicar, revalidar, iniciar e tentar novamente não releem o INI.

1. Classificar a letra com QueryDosDeviceW e aceitar somente nome NT direto de volume de disco local. Abrir a raiz por nome NT; os demais nomes são componentes únicos relativos ao handle validado do pai (NtOpenFile, OBJ_DONT_REPARSE e FILE_OPEN_REPARSE_POINT). Conferir tipo, atributos, volume e FileIdInfo por handle. Nunca abrir o caminho original seguindo a Junction.
2. Somente ARQ admite IO_REPARSE_TAG_MOUNT_POINT. Obter o buffer por DeviceIoControl/FSCTL_GET_REPARSE_POINT, validar tag, comprimentos, deslocamentos, terminadores e UTF-16. Usar somente o nome substituto na forma nativa de letra absoluta local com subdiretório. Validar a sintaxe e classificar a associação DOS antes de iniciar o percurso do destino. Não usar o nome de apresentação para abrir.
3. Recusar UNC, unidades mapeadas ou substituídas, dispositivos não autorizados, montagem por GUID, symlink e tags desconhecidas. No destino não se aceita outro ponto de nova análise, inclusive no arquivo. Isso interrompe cadeias e ciclos sem segui-los. XML, ACBr, TEMPOR e DEBUG continuam sem exceção.
4. Manter a primeira cadeia aberta; comparar os identificadores (volume e ID de 128 bits), destino NT e bytes da Junction numa segunda passagem. Ler pelo próprio handle de arquivo validado, com compartilhamento somente de leitura. Conferir a cadeia novamente antes de aceitar o resultado. Liberar os handles mesmo em erro. Divergência, indisponibilidade ou falha de acesso deixam a identificação sem loja e preservam o diagnóstico independente e a escolha manual.
5. A estratégia protege o objeto lido; não promete detectar toda troca transitória seguida de restauração nem autenticar a vinculação comercial de um diretório local. Não há garantia contra alterações posteriores à consulta. Ver [ensaios e limitações](TESTES_002_B_R02.md).

Referências Microsoft: [opções de abertura e RootDirectory](https://learn.microsoft.com/en-us/windows-hardware/drivers/ddi/ntifs/nf-ntifs-ntcreatefile), [REPARSE_DATA_BUFFER](https://learn.microsoft.com/en-us/windows-hardware/drivers/ddi/ntifs/ns-ntifs-_reparse_data_buffer) e [FILE_ID_INFO](https://learn.microsoft.com/en-us/windows/win32/api/winbase/ns-winbase-file_id_info).
