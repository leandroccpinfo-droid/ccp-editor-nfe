# Arquitetura

| Aspecto | Decisão aprovada |
| --- | --- |
| Desenvolvimento | C#, .NET 10, VS Code; SDK 10.0.405 validado no checkpoint 001-A |
| Interface | Aplicativo desktop WPF/XAML, sem WebView |
| Plataforma inicial | Windows 10/11 x64, observando edição e versão na matriz de compatibilidade do .NET 10 |
| Operação | Local e offline, sem banco de dados, servidor ou instalação obrigatória |
| XML | Priorizar bibliotecas nativas: System.Xml para leitura segura e LINQ to XML para manipulação |

## Separação de responsabilidades prevista

A configuração resolve os caminhos da loja. O controle de sessão acompanha a origem do XML e a posse do arquivo de depuração. O editor mantém o original somente leitura separado do documento de trabalho: salvar um produto atualiza a sessão, não o disco. As abas representam o mesmo documento em edição, sem reconstruí-lo a partir de uma lista fixa de campos.

A revisão compara os dois estados. A validação do documento deve ser independente dos controles WPF, para admitir futuras regras por campo. A gravação coordena backup, substituição, verificação e só então liberação do controle, conforme [Segurança](SECURITY.md).

## Distribuição pretendida

Publicação self-contained e single-file para Windows x64, para que a máquina cliente não precise de SDK nem de instalação prévia do runtime da aplicação. A etapa 001-G gerou o primeiro EXE local e observou a extração de DLLs nativas. Consulte o [perfil, as evidências e o roteiro de validação independente](PORTABILIDADE.md). O empacotamento não comprova por si só a portabilidade.
