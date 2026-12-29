# 002-C — Origem do envoltório nfeProc e proposta DT-C05-01

**28/12/2026 · Loja 01 · Windows x64 · PowerShell 7.7.1 · Codex**

[Issue #16](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/issues/16) · [PR #18 Draft](https://github.com/leandroccpinfo-droid/ccp-editor-nfe/pull/18) · [Matriz C01 a C08](TESTES_002_C.md#critérios-revisados-e-evidências-exigidas)

## Parecer

**Há evidência forte de que o SGL prepara intencionalmente esse formato para a visualização.** O XML com raiz `nfeProc` sem namespace já estava disponível na primeira pausa acompanhada. O mesmo formato apareceu em outra visualização. O módulo de preparação de NF-e do SGL contém os fragmentos específicos do envoltório e da nota interna. O monitor recebeu depois um comando de prévia por caminho de arquivo.

Isso sustenta a hipótese de um arquivo de trabalho do emissor. **Não está demonstrado que seja o documento definitivo antes da assinatura ou que alterações nele sejam consumidas.** O arquivo também pode ser uma representação preparada somente para a prévia. Não há prova de que o modo de emissão use o mesmo estágio. A estrutura não satisfaz o formato fiscal processado dos XSD locais. Mantida a recusa de edição.

| Pergunta | Conclusão | Limite |
| --- | --- | --- |
| Quem monta o XML? | O candidato mais forte é `SGL0502B.dll`, referenciado em `SGL0525.dll`. | Referências estáticas e módulos presentes. Não há rastreamento da chamada nem identificação do processo que abriu o arquivo para escrita. |
| Quando surge o envoltório? | Já existia na leitura durante o primeiro alerta, antes da chamada de impressão registrada. | O evento de criação não revela o primeiro byte escrito. Não há horário exato da abertura do alerta. |
| O formato depende do DEBUG? | Ocorreu na pausa e na amostra posterior. | A segunda geração não foi acompanhada. Não foi provada exclusividade do formato ao modo de depuração. |
| Quando ocorre a assinatura? | Não foram observados elementos de assinatura ou protocolo nas leituras. A prévia consultada no código de referência não chama diretamente a assinatura. | O instante de assinatura no SGL permanece desconhecido. Ausência de um elemento não prova estado anterior à assinatura. |
| Como a nota chega à prévia? | O comando registrado recebe o caminho do XML. A implementação de referência limpa a lista e tenta carregar o arquivo. | Não houve alteração de marcador ou auditoria de leitura do processo. C06 continua sem prova dinâmica. |

## Cronologia reconstruída

Horários locais de 28/12/2026. A investigação correlacionou os registros anteriores com uma leitura posterior de `LOG.TXT` e dos temporários dos canais na instalação 01. Os horários do log têm resolução de segundos. Não foram publicados nomes de notas, chaves, argumentos completos, respostas brutas ou dados fiscais.

| Hora | Evidência | Interpretação |
| --- | --- | --- |
| 12h27min57s | Controle próprio armado na [primeira sessão](TESTES_002_C.md#visualização-acompanhada-na-loja-01). | Pasta inicialmente vazia e observação ativa. |
| 12h28min30s | Criação e alteração do XML. O operador confirmou o primeiro alerta. Na pausa, XML sem itens e com envoltório. | A leitura foi anterior à retirada do controle. A primeira amostra já não estava identificável nesta investigação. Não foi reaberta. |
| 12h30min25s | `NFE.ATIVO` e resposta no log. | Há atividade do monitor durante a pausa. Não confundir consulta de atividade com leitura da nota. |
| 12h32min03s | Retirada assistida por identidade e confirmação de ausência. Mesma janela permaneceu aberta. Depois, OK manual. | REC-01, sem edição. O instante exato do clique não foi medido. |
| 12h32min34s | `NFE.IMPRIMIRDANFE` com caminho na pasta XML da instalação e quinto argumento 1. | Forte correlação temporal com a primeira prévia. Não foi conservado o identificador da primeira amostra para comparação direta nesta revisão. |
| 12h33min29s a 12h33min45s | Fim da sonda às 12h33min29s. Resposta de impressão às 12h33min44s e `NFE.OCULTAR` às 12h33min45s. | A sonda terminou antes do retorno registrado. O relato de prévia visível não cobre todo o encerramento do comando. |
| 12h34min15s a 12h35min12s | Outra sequência com impressão às 12h34min16s, para nome distinto. | Registro separado, sem atribuição a um dos dois ensaios e sem leitura de outro XML. |
| 12h38min11s a 12h38min12s | [Amostra posterior](TESTES_002_C.md#conferência-após-a-correção-da-quantidade) e `NFE.ATIVO` no mesmo segundo. Impressão no segundo seguinte. O caminho do log e de `ENT.TMP` corresponde ao arquivo autorizado. | Evidência direta do argumento da prévia. Dois itens, quantidades positivas e descrição original única. Sem observação do primeiro alerta nessa geração. O trecho consultado termina no comando, sem resposta final correspondente comprovada. |

Os três nomes de destino das chamadas de prévia são distintos. Não se conclui que houve sobrescrita do primeiro arquivo. No período examinado não apareceram comandos explícitos de criação, assinatura ou envio de NF-e no log consultado. A sonda anterior somou 766 amostras sem observar TCP ou UDP nos processos acompanhados. O intervalo entre coletas, o fim antecipado da sonda, outros possíveis canais e a falta de inspeção completa das filas impedem comprovar ausência de transmissão. Nenhum comando foi enviado nesta investigação.

## Componentes da estação

Leitura de metadados com Get-Process, Get-Item e Get-ChildItem. Pesquisa estática de literais em bytes e UTF-16LE, sem carregar ou executar os componentes examinados. Os prefixos SHA-256 abaixo identificam somente os binários da instalação, em conjunto com a versão. A lista de módulos é posterior aos ensaios e à reabertura do SGL.

| Componente | Versão e prefixo | Achado |
| --- | --- | --- |
| GER-SGL.exe | 1.0.0 · `E630AF57F69F` | O processo consultado tinha carregados os três módulos SGL das linhas seguintes. |
| SGL0525.dll | 1.0.0 · `F20810B1F638` | Interface Visualizar NF e referência a SGL0502B.DLL. |
| SGL0502B.dll | 1.0.0 · `0AA83D3FABB2` | Identificação de preparação da NF-e, abertura `<nfeProc versao=`, fechamento, declaração de namespace da NFe, infNFe, qCom, xProd, pasta XML, sufixo, IMPVIS e referência a ACBR-NFE.DLL. |
| ACBR-NFE.dll do SGL | 1.0.0 · `7FE1B53AFACF` | Controle DEBUG, canais ENT/SAI, IMPVIS, atividade, impressão, validação, assinatura e envio. Candidata à ponte com o monitor. Não foi observada a instrução que apresenta o alerta. |
| ACBrMonitor.exe | 1.4.0.531 · `1CBA8490B88A` | Log e canal compatíveis com o consumo por caminho. A mera presença de literais XML no leitor não identifica quem gerou o arquivo. |
| AFM0502B.dll e ACBR-NFE.dll do AFM | 1.0.0 · `157EDE08CAE8` e `6106FE0AA1C1` | Divisão semelhante entre preparação e comunicação. O AFM não foi executado ou homologado. |

Nas raízes de instalação foram examinados 469 EXE/DLL do SGL, 426 do AFM e 10 do monitor 01. A combinação de abertura com versão, fechamento do envoltório e literal de namespace na NFe apareceu em três variantes de SGL0502B e duas de AFM0502B. Não apareceu nos dez binários da raiz do monitor. Isso não exclui construção dinâmica ou outra codificação. A presença de bibliotecas ACBrLib e de alternativas de integração no disco não comprova seu uso no ensaio.

A busca por fontes e scripts em diretórios de programa convencionais evitou Junctions, bases de clientes, repositórios fiscais e credenciais. Examinou 226 arquivos de extensões de código ou script e 216 entradas candidatas em 38 ZIPs, sem extração. Os dois scripts Conferir-NFCe com referência a nfeProc não demonstraram a montagem da NF-e do SGL0525. Foram encontrados exemplos COBOL do monitor. Não se localizou o código-fonte da rotina do SGL ou AFM responsável pela gravação. Não se investigaram todos os formatos de arquivo, compactados proprietários ou instalações externas. Um TXT de trabalho na pasta NFE do SGL teve datas correlacionadas e o marcador da amostra posterior, sem literal nfeProc. A correlação não estabelece dependência de leitura.

## Código de referência do ACBr

O SVN público foi consultado em leitura, sem compilar ou instalar. A revisão 49420 declara versão 1.4 e build 531 no [projeto Lazarus, linhas 23 a 25](https://svn.code.sf.net/p/acbr/code/!svn/bc/49420/trunk2/Projetos/ACBrMonitorPLUS/Lazarus/ACBrMonitor.lpi). É uma referência compatível com a versão exibida localmente. Não há prova de identidade entre essa revisão e o executável instalado.

1. O [manual de impressão](https://acbr.sourceforge.io/ACBrMonitor/NFEImprimirDanfe.html) define o caminho no primeiro parâmetro e a prévia no quinto. Em [DoACBrNFeUnit.pas, linhas 2204 a 2269](https://svn.code.sf.net/p/acbr/code/!svn/bc/49420/trunk2/Projetos/ACBrMonitorPLUS/Lazarus/DoACBrNFeUnit.pas), o método de impressão limpa a coleção, cria o carregador com o primeiro argumento e solicita a impressão.
2. [DoACBrDFeUnit.pas, linhas 97 a 156](https://svn.code.sf.net/p/acbr/code/!svn/bc/49420/trunk2/Projetos/ACBrMonitorPLUS/Lazarus/DoACBrDFeUnit.pas) distingue texto XML de arquivo e tenta o caminho fornecido. Há alternativas de localização caso a carga não produza documento. [DoACBrNFeUnit.pas, linhas 860 a 885](https://svn.code.sf.net/p/acbr/code/!svn/bc/49420/trunk2/Projetos/ACBrMonitorPLUS/Lazarus/DoACBrNFeUnit.pas) usa LoadFromFile para o caminho e verifica a presença de notas na coleção. O nome no log não garante qual arquivo foi efetivamente aberto.
3. [ACBrNFeNotasFiscais.pas, linhas 187 e 1029 a 1125](https://svn.code.sf.net/p/acbr/code/!svn/bc/49420/trunk2/Fontes/ACBrDFe/ACBrNFe/ACBrNFeNotasFiscais.pas) lê o arquivo, reconhece os delimitadores de NFe, nfeProc e procNFe e chama o leitor. O parâmetro de regeneração é falso por padrão. [pcnNFeR.pas, linhas 1250 a 1265](https://svn.code.sf.net/p/acbr/code/!svn/bc/49420/trunk2/Fontes/ACBrDFe/ACBrNFe/PCNNFe/pcnNFeR.pas) lê o protocolo quando o grupo existe. A tolerância do leitor não é uma aprovação pelo esquema.
4. No [gerador pcnNFeW.pas, linhas 315 a 380](https://svn.code.sf.net/p/acbr/code/!svn/bc/49420/trunk2/Fontes/ACBrDFe/ACBrNFe/PCNNFe/pcnNFeW.pas), o envoltório com namespace e o protocolo dependem de número de protocolo preenchido. A forma sem namespace e sem protocolo observada na loja não coincide com esse percurso padrão do gerador. A montagem em SGL0502B explica melhor a diferença.
5. A [unidade de comandos, linhas 1444 a 1470, 2020 a 2056 e 2131 a 2163](https://svn.code.sf.net/p/acbr/code/!svn/bc/49420/trunk2/Projetos/ACBrMonitorPLUS/Lazarus/DoACBrNFeUnit.pas) contém um caminho específico de assinatura e opções de assinatura ao criar ou enviar. O [manual de envio](https://acbr.sourceforge.io/ACBrMonitor/NFEEnviarNFe.html) também descreve a opção. A existência desses caminhos não localiza assinatura nas visualizações. Não transportar a sequência da prévia para emissão.

## Validade estrutural e elegibilidade operacional

A conferência em memória utilizou somente a segunda amostra sintética autorizada. A leitura recusou redirecionamentos nos caminhos verificados, proibiu DTD, desativou o resolvedor e limitou o tamanho. O conjunto local de esquemas foi compilado com System.Xml, associando por nome somente os seis XSD locais previstos. Nenhum schemaLocation do documento foi seguido. As leituras antes e depois coincidiram byte a byte.

| Critério | Resultado |
| --- | --- |
| XML bem formado | O parser chegou ao fim. Esse teste não avalia conformidade com o leiaute. |
| Documento fiscal processado 4.00 | A raiz sem namespace não é a declaração global em `procNFe_v4.00.xsd`, linhas 2 a 4. Em `leiauteNFe_v4.00.xsd`, linhas 7039 a 7045, TNfeProc exige NFe e protNFe. Falta o segundo. |
| NFe interna 4.00 | Namespace esperado. TNFe exige Signature na linha 6768 do leiaute. A verificação de declaração da raiz foi feita separadamente. XmlDocument.Validate produziu nove erros no documento e nove na conferência da NFe interna, incluindo assinatura. São leituras sobrepostas, não 18 defeitos distintos. Não atribuir todos os erros ao envoltório. |
| Estado fiscal | Não determinado. Não foram observados Signature, SignatureValue, elementos XMLDSig, protNFe, infProt ou nProt. A verificação foi local, sem consulta à SEFAZ, validação criptográfica ou certificação de situação fiscal. |
| C05 e edição | Bloqueados. A amostra não satisfaz o contrato de raiz atual, a completude para edição não foi estabelecida na pausa e o consumo de uma alteração continua sem prova. |

Para reprodução na estação, os prefixos SHA-256 dos esquemas locais são `procNFe_v4.00.xsd` B7AF3072FF73, `nfe_v4.00.xsd` ADCE3646C13C, `leiauteNFe_v4.00.xsd` 40263179F83F, `tiposBasico_v4.00.xsd` 62AB340C27C2, `DFeTiposBasicos_v1.00.xsd` AB07372346A4 e `xmldsig-core-schema_v1.01.xsd` F56744A5F51C. O resultado vale para esse conjunto local. Não é parecer fiscal ou validação de uma edição oficial diferente.

O [analisador atual](../tests/002-C/Medir-AmostraVisualizacao.ps1) usa nomes locais para diagnóstico e uma raiz NFe no namespace previsto para a estrutura mínima. SinalDeProtecao é uma regra de recusa conservadora. Um valor verdadeiro não comprova autorização e um valor falso não confere elegibilidade. O [comparador](../tests/002-C/Comparar-Mas01.ps1) mede uma única troca de bytes em amostras já vinculadas. Não grava, não determina a procedência e não substitui a avaliação de C05.

## DT-C05-01 — Proposta para decisão técnica

**Registro histórico.** A [revisão posterior da DT-C05-01](RETOMADA_002_C_LOJA_01.md#dt-c05-01-revisada) prepara uma exceção exclusiva no instrumento sintético da loja 01. O aplicativo e o analisador geral permanecem inalterados.

**Estado proposto, sem aprovação ou implementação.** Manter toda edição bloqueada neste formato. Reconhecer separadamente, em diagnóstico, uma possível representação intermediária do SGL. A classificação serve para investigar um fluxo documentado e não pode por si habilitar ações. Não remover nfeProc do conjunto de sinais de proteção.

**Motivo e impacto.** O contrato atual recusa os dois exemplos antes de C06. Usar a conformidade de um documento final assinado como requisito único para identificar um rascunho excluiria também o estágio pretendido de edição. Aceitar um envoltório pelo nome ou pela falta de protocolo poderia, por outro lado, admitir uma cópia alterada de documento processado. A proposta afeta a classificação de C05 e os testes de 002-D, 002-E e 002-H. Não muda a 002-B, o editor, o modo de operação, a recuperação ou as autorizações do ciclo.

### Critérios propostos

1. **Separar resultados.** Registrar leitura segura, correspondência do formato, validação de esquema, sinais de proteção, origem da sessão e decisão de edição como resultados independentes. Um dado ausente ou contraditório mantém a recusa. Não criar um botão para ignorar proteção.
2. **Provar procedência antes de considerar exceção.** Exigir evidência do gerador, estágio anterior à assinatura, finalidade do arquivo e vínculo com a mesma operação. Uma cópia de documento processado da qual tenham sido removidos assinatura e protocolo pode ser indistinguível pelo conteúdo. Nome, horário, HML e diretório não autenticam a origem. Sem prova independente, manter o arquivo somente para leitura.
3. **Delimitar estritamente a hipótese.** Somente em ensaio futuro expressamente autorizado, considerar a versão comprovada do SGL, a raiz sem namespace com versão esperada, uma única NFe filha direta no namespace fiscal e uma única infNFe coerente. Recusar múltiplas notas, versões conflitantes, atributos ou estruturas externas não previstos, namespaces enganosos, identificadores repetidos, subárvores concorrentes, DTD ou resolução externa. Não estender a AFM, outras versões, importações ou arquivos preexistentes.
4. **Preservar as recusas obrigatórias.** Bloquear assinatura, fragmentos de assinatura, protocolo, retorno, evento, lote, autorização, processamento prévio ou situação incerta em qualquer parte do documento. O formato proposto jamais deve tornar editável documento assinado, autorizado ou processado. Investigar os demais erros de esquema antes de definir um critério próprio de completude. Não suprimir todos os erros sob pretexto de faltar a assinatura.
5. **Proteger a sessão e o original.** Revalidar exclusividade, loja, controle, pausa, estágio, objeto, tamanho e hash. Exigir leituras estáveis, item e totais conferidos, revisão da única alteração sintética, backup íntegro fora da pasta monitorada, substituição protegida e verificação integral. Conservar envoltório, encoding, namespaces e cada byte fora do trecho aprovado. Proibir extração e reinserção silenciosa. Diante de divergência aplicar [REC-01 ou REC-02](SECURITY.md#encerramento-e-recuperação), sem liberação automática.

### Provas necessárias antes de avançar

| Prova | Critério de aceite futuro |
| --- | --- |
| Gerador e momento | Fonte correspondente do emissor ou rastreio autorizado que relacione fechamento do arquivo, primeiro alerta e eventual assinatura. Distinguir uma cópia para impressão de um documento de trabalho anterior à assinatura. Não executar emissão para descobrir. |
| Resistência a falsos positivos | Rejeitar em massa sintética raiz fiscal processada, assinatura ou protocolo parcial, invólucros aninhados, cópia sem credenciais de origem, troca de arquivo, alteração simultânea, reaproveitamento de nome e documento de outra loja. Conservar bloqueio do analisador geral. |
| Releitura | Só quando o responsável retirar a restrição de nova visualização, usar exclusivamente Visualizar NF, massa sintética nova, destino distinto e sessão exclusiva. Após prova de procedência e decisão específica sobre o formato, vincular a leitura efetiva à versão gravada, ao mesmo caminho e ao marcador exclusivo na prévia. Excluir caminhos alternativos e dados em cache. Nunca usar a amostra preexistente. |
| Recuperação e comunicação | Exercitar falhas apenas em TEMP. Na eventual visualização, monitorar desde antes do controle até a resposta final e encerramento dos canais. Registrar perda de eventos, filhos e comandos sem dados sensíveis. OK apenas manual. Não emitir, assinar para teste ou transmitir, mesmo em HML. |

Se o arquivo for somente uma cópia destinada à impressão, rejeitar seu uso como fonte para editar a NF-e de emissão. Buscar o estágio correto com o fornecedor. Se o estágio não puder ser distinguido com segurança, conservar o bloqueio. A aprovação desta proposta diagnóstica isoladamente não comprova C05, C06 ou C08 nem libera 002-D.

## Testes e limites desta revisão

Comandos executados a partir da árvore de continuação, com fragmentos artificiais. Os testes MAS-01 usam TEMP para a substituição sintética. Não houve execução dos testes que criam controle temporário, nova visualização ou criação de DEBUG.

```powershell
pwsh -NoProfile -File tests/002-C/Testar-EncapsulamentoC05.ps1
pwsh -NoProfile -File tests/002-C/Testar-Mas01.ps1 -Loja 01
pwsh -NoProfile -File tests/002-C/Testar-Mas01.ps1 -Loja 04
pwsh -NoProfile -File tests/002-C/Testar-AmostraVisualizacao.ps1
```

| Casos | Esperado e observado |
| --- | --- |
| [E01 a E20](../tests/002-C/Testar-EncapsulamentoC05.ps1) | 20/20. E01 controla a comparação de bytes com raiz simples. E02 reproduz o formato misto em memória. E03 a E16 mantêm a recusa com namespaces, duplicação, aninhamento, dados ausentes, assinatura, protocolo e elementos adicionais. E17 a E19 recusam DTD, truncamento e segunda raiz. E20 recusa a forma alternativa procNFe pela estrutura. |
| [MAS-01](../tests/002-C/Testar-Mas01.ps1) | 45/45 no perfil 01 e 20/20 no perfil 04. Sem diretório residual de MAS-01 na conferência. |
| [Analisador](../tests/002-C/Testar-AmostraVisualizacao.ps1) | V01 a V25 aprovados. Não houve mudança do analisador, comparador ou aplicativo. |

A primeira execução falhou em E19. O PowerShell separou a concatenação em elementos adicionais do vetor. A correção agrupou as concatenações de E17, E19 e do caso anterior M11 e passou a verificar o tamanho dos pares. Os resultados da tabela são da nova execução. Nenhum teste sintético prova legitimidade do estágio real.

**Restrições de publicação.** Esta revisão registra resultados agregados, referências públicas e identificadores de componentes. Não incorporar ao repositório XML operacional, logs, arquivos temporários, certificados, executáveis ou trechos de fontes do fornecedor.
