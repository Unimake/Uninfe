# Tela Configurações

A tela **Configurações** centraliza as opções gerais do UniNFe e o cadastro das empresas monitoradas. Nela são definidos proxy, senha de acesso, atualização automática, empresa, serviço fiscal, ambiente, pastas de trabalho, certificado digital, FTP, impressão, responsável técnico, AACBS e outras integrações e opções operacionais.

## Acesso

No menu principal, clique em **Configurações**.

Quando há senha de configuração cadastrada e o tempo de acesso anterior expirou, o UniNFe solicita a senha antes de abrir a tela.

## Organização da tela

A tela possui duas áreas principais:

| Aba | Para que serve |
|---|---|
| Geral | Configura opções globais do aplicativo, usadas por todas as empresas. |
| Empresas | Permite incluir, selecionar, alterar, salvar, cancelar e excluir empresas monitoradas pelo UniNFe. A inclusão começa pela tela [Cadastro de Nova Empresa](cadastro-nova-empresa.md). |

Na aba **Empresas**, as configurações da empresa selecionada são separadas em abas internas:

| Aba da empresa | Para que serve |
|---|---|
| Principal | Define identificação da empresa, serviço fiscal, ambiente, UF ou município, tipo de emissão e opções principais de processamento. |
| Pastas | Define as pastas usadas para envio, retorno, erro, validação, enviados, backup, envio em lote e download. |
| Certificado digital | Configura o certificado usado na comunicação com os serviços fiscais. |
| FTP | Configura envio e consulta de arquivos por FTP. |
| DANFE | Configura integração com UniDANFE e DANFE Mon. |
| Responsável Técnico | Configura os dados do responsável técnico e CSRT. |
| Integrações | Configura credenciais e alertas de integrações como e-bank e u-Messenger. |
| AACBS | Habilita a Apuração Assistida da CBS e configura o CNPJ da matriz, as credenciais e o ambiente. [Configuração da empresa para AACBS](../servicos/aacbs/consulta-debitos-creditos.md#configuracao-da-empresa) |
| Outras Configurações | Configura opções adicionais conforme o serviço da empresa. |

Algumas abas e campos aparecem ou ficam ocultos conforme o serviço selecionado para a empresa.

## Botões principais

| Botão | Para que serve |
|---|---|
| Nova | Abre a tela [Cadastro de Nova Empresa](cadastro-nova-empresa.md), onde são informados documento, nome e serviço inicial da empresa. |
| Salvar | Grava as alterações feitas na empresa ou nas configurações gerais. O botão **Nova** muda para **Salvar** quando há alterações pendentes. |
| Excluir | Remove a empresa selecionada após confirmação. |
| Cancelar | Cancela as alterações pendentes. O botão **Excluir** muda para **Cancelar** quando há alterações pendentes. |
| Voltar | Retorna ao menu anterior. Se houver alterações não salvas, o UniNFe pede confirmação antes de abandonar a tela. |

<a id="aba-geral"></a>

## Aba Geral

A aba **Geral** reúne opções que valem para o aplicativo como um todo.

| Campo | Para que serve |
|---|---|
| Usar um servidor proxy | Ativa o uso de proxy para comunicações externas do UniNFe, como serviços fiscais e atualização do aplicativo. |
| Servidor | Endereço do servidor proxy. Fica habilitado quando o uso de proxy está ativo e a detecção automática não está marcada. |
| Porta | Porta do servidor proxy. Fica habilitada quando o uso de proxy está ativo e a detecção automática não está marcada. |
| Usuário | Usuário para autenticação no proxy. O preenchimento é obrigatório quando o proxy está ativo. |
| Senha | Senha do usuário do proxy. O preenchimento é obrigatório quando o proxy está ativo. |
| Detectar configuração de proxy automaticamente | Faz o UniNFe usar a detecção automática de proxy, desabilitando o preenchimento manual de servidor e porta. |
| Senha de acesso a tela de configurações | Define uma senha para proteger o acesso à tela de configurações. |
| Repetir a senha | Confirma a senha de acesso à tela de configurações. As duas senhas devem ser idênticas. |
| Gravar log das operações realizadas | Ativa o registro das operações executadas pelo UniNFe nos logs. |
| Checar a conexão com a internet ao enviar o XML | Faz o UniNFe verificar a conexão antes de enviar XML aos serviços fiscais. |
| Exibir tela de confirmação ao fechar manualmente o UniNFe | Exibe confirmação quando o usuário tenta fechar o aplicativo manualmente. |
| Manter o UniNFe atualizado | Ativa a verificação automática de atualização do UniNFe. |
| Salvar | Grava as configurações gerais. |

## Aba Empresas

Na aba **Empresas**, o campo **Empresas** lista as empresas cadastradas. Ao selecionar uma empresa, o UniNFe carrega suas configurações nas abas internas.

Ao criar uma empresa nova, o UniNFe abre a tela [Cadastro de Nova Empresa](cadastro-nova-empresa.md) para coletar documento, nome e serviço. Depois da confirmação, as abas da empresa ficam disponíveis para completar a configuração.

Ao trocar o serviço de uma empresa já cadastrada, o UniNFe pede confirmação. Para um mesmo documento, os serviços **NF-e** e **Todos** usam o mesmo arquivo de configuração, de modo que o UniNFe impede a duplicidade também na troca de serviço.

## Aba Principal

A aba **Principal** identifica a empresa e define as opções básicas do serviço fiscal.

| Campo | Para que serve |
|---|---|
| Nome | Nome da empresa exibido no UniNFe. É obrigatório. |
| CNPJ/CPF/CEI/CAEPF | Documento da empresa. Em empresas já cadastradas, o campo é exibido como informação da empresa selecionada. |
| Serviço | Serviço fiscal monitorado para a empresa, como NF-e, NFC-e, CT-e, MDF-e, NFS-e, eSocial, EFD-Reinf, NFCom, NF3e, NFGas, CIOT ou outros disponíveis na instalação. |
| Unidade Federativa (UF) | UF usada para o serviço fiscal da empresa. Para NFS-e, o campo é apresentado como **Município**. |
| Município | Município usado para configuração de NFS-e. Ao selecionar o município, o UniNFe preenche o código do município e o padrão identificado. |
| Código do município | Código do município selecionado para NFS-e. |
| Padrão | Padrão de NFS-e identificado para o município selecionado. |
| Ambiente | Define se a empresa opera em ambiente de produção ou homologação, conforme as opções disponíveis no aplicativo. |
| Tipo de emissão | Define o tipo de emissão usado para os documentos fiscais quando o serviço selecionado utiliza essa opção. |
| Formatação pastas | Define o formato de organização das pastas de armazenamento, quando aplicável ao serviço. |
| Quantidade em segundos p/efetuar a consultar da autorização da NFe/NFCe/MDFe | Intervalo usado para consultar a autorização após o envio. O valor deve ficar entre 2 e 15 segundos. |
| Quantos dias devem ser mantidos os arquivos na pasta temporário e retorno? | Define a retenção configurável dos arquivos nas pastas de erro e retorno. Use `0` para desativar a limpeza por esse prazo. Os arquivos de trabalho nas subpastas **Temp** têm uma rotina de limpeza própria. |
| Gravar os retornos dos webservices também no formato texto (TXT) | Gera retorno em TXT além do XML para as operações que oferecem esse formato. |
| Gravar os eventos na mesma pasta dos arquivos de NFe/NFCe/MDFe/CTe autorizados/denegados | Grava eventos junto aos documentos autorizados ou denegados. |
| Gravar os eventos de cancelamento na mesma pasta dos arquivos da NFe/NFCe/MDFe/CTe autorizados/denegados | Grava eventos de cancelamento junto aos documentos correspondentes. |
| Gravar os eventos na consulta de NFe/NFCe/MDFe/CTe de terceiros? | Grava eventos retornados em consultas de documentos de terceiros. |
| Gravar o nome dos XML da NFe/CTe retornados na manifestação no formato com o número do NSU | Usa o NSU no nome dos XML retornados na manifestação, quando a opção está disponível para o serviço. |
| Comparar Digest Value do DFe em processamento com o retornado pela SEFAZ? | Compara o Digest Value do documento em processamento com o valor retornado pela SEFAZ. |
| Gravar avisos na pasta retorno (não impeditivo) | Grava avisos não impeditivos na pasta de retorno. |
| Ativar envio RPS síncrono (THEMA) | Ativa o envio síncrono de RPS para o padrão THEMA, quando disponível. |
| WS-Usuário | Usuário de webservice exibido em alguns padrões de NFS-e, incluindo SIGCORP. Preencha conforme as exigências do município. |
| WS-Senha | Senha de webservice exibida junto ao campo **WS-Usuário**. |
| ClientID | Identificador de cliente exigido por algumas integrações de NFS-e. |
| Client Secret | Segredo do cliente exigido por algumas integrações de NFS-e. |
| ID Token | Identificador do CSC usado na NFC-e. Quando informado, o CSC também deve ser informado. |
| CSC | Código de Segurança do Contribuinte usado na NFC-e. Quando informado, o ID Token também deve ser informado. |

## Aba Pastas

A aba **Pastas** define onde o UniNFe lê arquivos de entrada e grava retornos, erros e arquivos processados.

| Campo | Para que serve |
|---|---|
| Criar as pastas automaticamente | Permite ao UniNFe criar automaticamente as pastas configuradas quando elas ainda não existem. |
| Pasta onde serão gravados os arquivos XML´s a serem enviados individualmente para os WebServices | Pasta de envio individual. O ERP grava nesta pasta os XML que o UniNFe deve processar individualmente. |
| Pasta onde serão gravados os arquivos XML´s de retorno dos WebServices | Pasta de retorno. O UniNFe grava nela os XML de retorno dos serviços fiscais. |
| Pasta para arquivamento temporário dos XML´s que apresentaram erro na tentativa de envio | Pasta usada para armazenar XML que apresentaram erro durante o processamento. |
| Pasta onde serão gravados os arquivos XML´s a serem somente validados | Pasta usada pela rotina de validação de XML. |
| Pasta onde serão gravados os arquivos XML´s enviados | Pasta onde o UniNFe arquiva arquivos enviados/processados conforme a configuração da empresa. |
| Pasta para Backup dos XML´s enviados | Pasta de backup dos XML enviados/autorizados. Quando não informada para serviços que usam backup, o UniNFe alerta antes de salvar. |
| Pasta onde serão gravados os arquivos XML´s de NF-e a serem enviadas em lote para os WebServices | Pasta de envio em lote, usada nos serviços que trabalham com esse fluxo. |
| Pasta onde serão gravados os arquivos XML´s de NFe baixados da Sefaz e retornos de distribuição | Pasta usada para XML baixados da SEFAZ e retornos de distribuição, quando o serviço possui esse recurso. |

Ao alterar a pasta de envio, o UniNFe pode perguntar se deve redefinir os demais diretórios para manter a mesma estrutura. A tela também impede o uso da mesma pasta em empresas diferentes quando isso poderia causar conflito.

Para usar AACBS, mantenha a pasta de envio e a subpasta **Temp** dela separadas das pastas de Validação, Lote e Contingência e de suas respectivas subpastas **Temp**.

## Aba Certificado Digital

A aba **Certificado digital** configura o certificado usado pela empresa.

| Campo | Para que serve |
|---|---|
| Utilizar certificado | Indica se a empresa usa certificado digital. Para NFS-e, essa opção pode ser alterada na tela; para outros serviços, o uso do certificado segue a necessidade do serviço. |
| Utilizar certificado instalado no Windows? | Usa um certificado instalado no repositório de certificados do Windows. |
| Informações do certificado digital selecionado | Mostra sujeito, validade, dias restantes para vencimento e thumbprint do certificado selecionado. Se o certificado instalado não for detectado na estação, a tela mostra um alerta. |
| Local de armazenamento do Certificado Digital | Caminho do arquivo do certificado quando a opção de certificado instalado no Windows não está marcada. |
| Senha do Certificado | Senha do arquivo de certificado. |
| PIN do certificado A3 (opcional) | Campo mascarado exibido para certificados em uso instalados no Windows. Preencha para usar a automação do PIN com um certificado A3. |
| Testar o PIN informado | Ícone ao lado do campo de PIN que valida o PIN informado para o certificado A3. |

O botão de seleção abre a lista de certificados do Windows quando essa opção está marcada. No modo de certificado em arquivo, abre o seletor de arquivos.

Ao salvar, o UniNFe valida o certificado configurado e exibe um aviso se o CNPJ ou CPF do certificado diferir do documento da empresa. A validação do PIN ocorre pelo botão de teste ou durante o processamento, quando aplicável.

O UniNFe usa a proteção de dados do Windows (DPAPI), vinculada à máquina, para guardar o PIN. Quando consegue ler um PIN de uma configuração antiga, o UniNFe o migra para o formato protegido no próximo salvamento. Se o log informar que o PIN está inválido ou que o PIN protegido não pôde ser aberto nesta máquina, informe o PIN novamente nesta aba e clique em **Salvar**. Isso pode ocorrer, por exemplo, após restaurar uma configuração em outra máquina.

Na configuração automática pelo ERP, o campo de entrada continua sendo `CertificadoPIN`. A proteção do PIN é aplicada ao arquivo de configuração gravado pelo UniNFe. [Configuração automática por arquivo](configuracao-automatica-por-arquivo.md)

## Aba FTP

A aba **FTP** configura a conexão FTP usada pela empresa.

| Campo | Para que serve |
|---|---|
| Ativo? | Ativa o uso de FTP para a empresa. |
| Nome do servidor | Endereço do servidor FTP. |
| Porta | Porta de conexão do FTP. |
| Nome do usuário | Usuário para autenticação no FTP. |
| Senha | Senha do usuário FTP. |
| Modo passivo? | Ativa o modo passivo na conexão FTP. |
| Pasta onde serão gravados os arquivos XML´s enviados | Pasta de destino dos XML autorizados/enviados no FTP. |
| Pasta onde serão gravados os arquivos XML´s de retorno dos WebServices | Pasta de retornos no FTP. |
| Gravar os XML's autorizados em uma única pasta | Grava os XML autorizados em uma pasta única. Quando desmarcado, o UniNFe organiza os XML em pastas conforme a estrutura do serviço. |
| Testar | Testa a conexão FTP e verifica as pastas configuradas. Se uma pasta não existir, o UniNFe pode perguntar se deve criá-la. |

Se o teste de FTP acusar erro e o FTP estiver ativo, o UniNFe impede salvar enquanto o problema não for corrigido.

## Aba DANFE

A aba **DANFE** configura integração com impressão e ferramentas relacionadas ao UniDANFE e DANFE Mon.

| Campo | Para que serve |
|---|---|
| Pasta do executável do UniDANFE | Caminho onde está o executável do UniDANFE. |
| Pasta do arquivo de configurações do UniDANFE | Caminho onde ficam os arquivos de configuração do UniDANFE. |
| Pasta onde deve ser gravado o XML para a impressão do documento fiscal a partir do DANFE Mon | Pasta monitorada pelo DANFE Mon para impressão. |
| Nomes das configurações - NFe/MDFe/CTe/NFCe | Nome da configuração de impressão usada para documentos fiscais. |
| Nomes das configurações - CCe | Nome da configuração de impressão usada para Carta de Correção eletrônica. |
| XML´s a serem copiados na pasta para impressão do DANFE a partir do DANFE Mon - XML do documento fiscal eletrônico | Copia o XML do documento fiscal para a pasta usada pelo DANFE Mon. |
| XML´s a serem copiados na pasta para impressão do DANFE a partir do DANFE Mon - XML de distribuição do documento fiscal eletrônico | Copia o XML de distribuição para a pasta usada pelo DANFE Mon. |
| E-mail | Define um destinatário a ser repassado ao UniDANFE conforme o documento. |
| Adiciona este e-mail ao que constar no XML | Para NF-e e NFC-e, marque para acrescentar o endereço configurado ao que consta no XML. Com a opção desmarcada, o endereço preenchido na tela substitui o do XML. |

Para CT-e e CT-e OS, o UniNFe repassa o endereço da aba quando ele está preenchido e a opção **Adiciona este e-mail ao que constar no XML** está desmarcada. A regra de envio automático de e-mails é configurada no próprio UniDANFE.

## Aba Responsável Técnico

A aba **Responsável Técnico** registra os dados do responsável técnico da empresa.

| Campo | Para que serve |
|---|---|
| CNPJ | CNPJ do responsável técnico. |
| Contato | Nome do contato do responsável técnico. |
| E-mail | E-mail do responsável técnico. A tela valida o formato do e-mail ao sair do campo. |
| Telefone | Telefone do responsável técnico. |
| ID CSRT | Identificador do CSRT. Quando informado, deve ser maior que zero e é gravado com dois dígitos. |
| CSRT | Código de Segurança do Responsável Técnico. |

Se qualquer um dos campos obrigatórios do responsável técnico for preenchido, os campos **CNPJ**, **Contato**, **E-mail** e **Telefone** devem ser preenchidos em conjunto.

<a id="aba-integracoes"></a>

## Aba Integrações

A aba **Integrações** configura credenciais e alertas externos.

| Campo | Para que serve |
|---|---|
| e-bank - AppID | AppID da integração e-bank. O valor deve ter no máximo 200 caracteres. |
| e-bank - Secret | Secret da integração e-bank. O valor deve ter no máximo 200 caracteres. |
| u-Messenger - AppID | AppID da integração u-Messenger. |
| u-Messenger - Secret | Secret da integração u-Messenger. |
| Utilizar oAppID e Secret do Ebank para o uMessenger | Usa as mesmas credenciais do e-bank para o u-Messenger e desabilita o preenchimento separado de AppID e Secret do u-Messenger. |
| Enviar alerta de documentos rejeitados para WhatsApp? | Envia alerta via WhatsApp quando houver documentos rejeitados. |
| Enviar alerta de documentos denegados para WhatsApp? | Envia alerta via WhatsApp quando houver documentos denegados. |
| Enviar alerta de erros ocorridos no UniNFe para WhatsApp? | Envia alerta via WhatsApp quando ocorrerem erros no UniNFe. |
| Numero para envio | Número de WhatsApp para envio dos alertas. O campo aparece quando algum alerta do u-Messenger está marcado. |

## Aba AACBS

A aba **AACBS** configura o acesso da empresa selecionada às consultas de débitos, créditos, pagamentos e recolhimentos da CBS e às solicitações de DARF do adquirente (RAD) e do contribuinte (PCONT). A aba está disponível para todos os tipos de empresa cadastrados. A integração vem desabilitada por padrão.

Marque **Habilitar integração AACBS**, informe o **CNPJ da matriz (14 dígitos)** autorizado para a integração e preencha **ClientID** e **ClientSecret** com um par habilitado no ambiente escolhido. O **ClientSecret** é mascarado e fica protegido na configuração salva na máquina.

Em **Ambiente**, escolha **Produção** (`1`) ou **Produção Restrita (Piloto)** (`2`). Clique em **Salvar**. A escolha pertence à AACBS da empresa e é independente do ambiente de NF-e/NFC-e e da edição do UniNFe. Se o cadastro estiver sem uma escolha válida, selecione e salve o ambiente antes de enviar pedidos.

Confira as pastas de envio, retorno e erro na aba **Pastas** da mesma empresa. Os dados de cada solicitação DARF, como chaves, período de apuração, opção e valores, são informados no XML do pedido. [Configuração e fluxo por arquivos da AACBS](../servicos/aacbs/consulta-debitos-creditos.md#configuracao-da-empresa)

## Aba Outras Configurações

A aba **Outras Configurações** exibe opções adicionais conforme o serviço da empresa.

| Campo | Para que serve |
|---|---|
| Salvar na pasta autorizados somente o XML de distribuição? | Define se, na pasta de autorizados, será salvo somente o XML de distribuição. |
| Intervalo de tempo (em segundos) entre o envio de cada arquivo de NFSe | Intervalo entre envios de arquivos de NFS-e. Aparece para empresas configuradas com NFS-e. |
| Versão do QrCode da NFCe (Deixe 0 para o padrão) | Versão do QR Code da NFC-e. Use `0` para manter o padrão do UniNFe. |
| Ativar preparação de TLS antes do envio do XML? | Ativa uma preparação de TLS antes do envio do XML. Use somente quando houver problemas de conexão TLS. |
| Integrador | Identifica o integrador nas operações CIOT enviadas ao eFrete. É obrigatório para usar o provedor eFrete. |
| Token | Token de autenticação do eFrete. Quando informado, tem prioridade sobre usuário e senha. |
| Usuário | Usuário de autenticação do eFrete. Deve ser preenchido junto com a senha. |
| Senha | Senha de autenticação do eFrete. Deve ser preenchida junto com o usuário. |

Os campos do grupo **Configuração eFrete (CIOT)** aparecem para empresas configuradas com o serviço CIOT ou com todos os serviços. A prioridade de autenticação é token, usuário e senha e, quando essas credenciais não forem informadas, certificado digital. Se houver token ou usuário e senha, o campo **Integrador** também deve estar preenchido. O provedor de cada solicitação é definido pela tag `ProvedorCIOT` do XML; consulte a [documentação do CIOT](../servicos/ciot/).

## Salvamento e validações

Ao salvar, o UniNFe valida as configurações da empresa e das abas aplicáveis ao serviço selecionado. Entre as validações executadas estão:

- nome da empresa obrigatório;
- UF ou município obrigatório quando o serviço exige;
- tempo de consulta de autorização entre 2 e 15 segundos;
- par **ID Token** e **CSC** preenchido em conjunto para NFC-e;
- **Usuário** e **Senha** do eFrete preenchidos em conjunto;
- **Integrador** preenchido quando houver token ou usuário e senha do eFrete;
- senha de acesso à tela de configurações confirmada corretamente;
- usuário e senha quando o proxy está ativo e, no modo manual, servidor e porta;
- certificado digital válido quando configurado;
- dados parciais do responsável técnico completados antes de salvar;
- correção de erros encontrados no teste de FTP quando o FTP está ativo.

Ao habilitar ou alterar a AACBS, o UniNFe verifica o CNPJ da matriz, o preenchimento das credenciais e o ambiente selecionado.

Quando é informado ou alterado um prazo de limpeza maior que zero, o UniNFe alerta sobre a exclusão de arquivos das pastas de erro e retorno. Revise as pastas antes de confirmar essa opção.
