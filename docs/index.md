# Documentacao Do UniNFe

Este indice organiza a documentacao Markdown do UniNFe. As paginas devem ser criadas de forma incremental, sempre com base em evidencias encontradas no repositorio.

## Introducao

- [Introducao](introducao/)
- [O que é o UniNFe](introducao/o-que-e-uninfe.md)
- PENDENTE DE VALIDAÇÃO: criar `introducao/visao-geral-de-funcionamento.md`
- PENDENTE DE VALIDAÇÃO: criar `introducao/conceitos-importantes.md`

## Instalacao

- [Instalacao](instalacao/)
- [Instalação do UniNFe](instalacao/instalacao.md)
- PENDENTE DE VALIDAÇÃO: criar `instalacao/primeira-execucao.md`
- [Atualização do UniNFe](instalacao/atualizacao.md)
- [Executar o UniNFe como serviço no Windows](instalacao/executar-como-servico-windows.md)

## Configuracao

- [Tela Configurações](configuracao/telas-cadastros-configuracoes.md)
- [Cadastro de Nova Empresa](configuracao/cadastro-nova-empresa.md)
- [Configuração automática pelo ERP em XML ou TXT](configuracao/configuracao-automatica-por-arquivo.md)
- [Configuração da empresa para AACBS](servicos/aacbs/consulta-debitos-creditos.md#configuracao-da-empresa)
- PENDENTE DE VALIDAÇÃO: criar `configuracao/configuracao-geral.md`
- PENDENTE DE VALIDAÇÃO: criar `configuracao/empresas.md`
- PENDENTE DE VALIDAÇÃO: criar `configuracao/certificado-digital.md`
- PENDENTE DE VALIDAÇÃO: criar `configuracao/webservices-e-ambientes.md`
- PENDENTE DE VALIDAÇÃO: criar `configuracao/pastas-de-trabalho.md`

## Integracao Por Arquivos

- [Integracao](integracao/)
- PENDENTE DE VALIDAÇÃO: criar `integracao/visao-geral-integracao-por-arquivos.md`
- PENDENTE DE VALIDAÇÃO: criar `integracao/envio-de-arquivos.md`
- PENDENTE DE VALIDAÇÃO: criar `integracao/leitura-de-retornos.md`
- PENDENTE DE VALIDAÇÃO: criar `integracao/nomes-de-arquivos.md`
- PENDENTE DE VALIDAÇÃO: criar `integracao/tratamento-de-erros.md`
- PENDENTE DE VALIDAÇÃO: criar `integracao/logs.md`

## Contingência

- [Contingência](contingencia/)
- [Contingência em formulário de segurança](contingencia/formulario-de-seguranca.md)
- [Contingência SVC (RS, AN e SP)](contingencia/svc.md)
- [Contingência Off-line](contingencia/off-line.md)
- [Contingência EPEC](contingencia/epec.md)

## Servicos

- [NFS-e Nacional e municipal pelo mesmo cadastro de empresa](servicos/nfse/roteamento-nacional-e-municipal.md) — emissão, consultas e eventos por XML.

- [Apuração Assistida da CBS (AACBS)](servicos/aacbs/consulta-debitos-creditos.md)
  - [Erros e retomada pelo mesmo tíquete](servicos/aacbs/consulta-debitos-creditos.md#erros-e-retomada)
  - [Configuração dos ambientes e migração de cadastros](servicos/aacbs/consulta-debitos-creditos.md#configuracao-da-empresa)
  - [Retomada por ambiente e tíquete](servicos/aacbs/consulta-debitos-creditos.md#retomada-por-ambiente-e-tiquete)
  - [Consultar débitos da CBS](servicos/aacbs/consultar-debitos.md)
  - [Consultar créditos da CBS](servicos/aacbs/consultar-creditos.md)
  - [Consultar pagamentos da CBS](servicos/aacbs/consultar-pagamentos.md)
  - [Consultar recolhimentos da CBS](servicos/aacbs/consultar-recolhimentos.md)
  - [Gerar DARF do adquirente (RAD)](servicos/aacbs/gerar-darf-adquirente.md)
  - [Gerar DARF do contribuinte (PCONT)](servicos/aacbs/gerar-darf-contribuinte.md)
  - [Consultar situação da solicitação AACBS](servicos/aacbs/consultar-situacao-solicitacao.md)
  - [Consultar link de download do AACBS](servicos/aacbs/consultar-link-download.md)
  - [Baixar o arquivo de retorno da AACBS](servicos/aacbs/baixar-arquivo-retorno.md)
    - [Códigos de origem e documento de débitos e créditos](servicos/aacbs/baixar-arquivo-retorno.md#dominios-de-origem-e-documento)
- [Consulta status de serviço](servicos/consulta-status-servico.md)
- [Consulta cadastro de contribuinte](servicos/consulta-cadastro-contribuinte.md)
- [Serviços gerais do UniNFe](servicos/uninfe/)
- [UniNFe - Consulta de informações](servicos/uninfe/consulta-informacoes.md)
- [UniNFe - Consulta de certificados digitais](servicos/uninfe/consulta-informacoes-certificados.md)
- [NFe](servicos/nfe/)
- [NFe - Autorização por arquivo](servicos/nfe/autorizacao.md)
- [NFe - Consulta cadastro de contribuinte por arquivo](servicos/nfe/consulta-cadastro-contribuinte-arquivo.md)
- [NFe - Consulta de situação por arquivo](servicos/nfe/consulta-situacao-arquivo.md)
- [NFe - Consulta status de serviço por arquivo](servicos/nfe/consulta-status-servico-arquivo.md)
- [NFe - Conversão de TXT para XML de NFe e NFCe](servicos/nfe/conversao-txt-para-xml.md)
- [NFe/NFCe - Referência detalhada dos blocos TXT e tags XML](servicos/nfe/layout-txt/README.md)
- [NFe - Eventos por arquivo](servicos/nfe/eventos.md)
- [NFe - Inutilização de numeração de NFe e NFCe](servicos/nfe/inutilizacao-numeracao.md)
- [NFCe](servicos/nfce/)
- [NFCe - Autorização por arquivo](servicos/nfe/autorizacao.md)
- [NFCe - Consulta cadastro de contribuinte por arquivo](servicos/nfe/consulta-cadastro-contribuinte-arquivo.md)
- [NFCe - Consulta de situação por arquivo](servicos/nfe/consulta-situacao-arquivo.md)
- [NFCe - Consulta status de serviço por arquivo](servicos/nfe/consulta-status-servico-arquivo.md)
- [NFCe - Conversão de TXT para XML de NFe e NFCe](servicos/nfe/conversao-txt-para-xml.md)
- [NFCe - Consulta de chaves e download de XML em São Paulo](servicos/nfce/download-e-consulta-chaves-sp.md)
- [NFCe - Eventos por arquivo](servicos/nfe/eventos.md), com orientação sobre contingência em São Paulo
- [NFCe - Inutilização de numeração de NFe e NFCe](servicos/nfe/inutilizacao-numeracao.md)
- [CCG](servicos/ccg/)
- [CCG - Consulta GTIN](servicos/ccg/consulta-gtin.md)
- [CTe](servicos/cte/)
- [CTe - Autorização síncrona](servicos/cte/autorizacao-sincrona.md)
- [CTe - Autorização de CTe simplificado](servicos/cte/autorizacao-cte-simplificado.md)
- [CTe - Autorização de CTe OS](servicos/cte/autorizacao-cte-os.md)
- [CTe - Consulta de situação](servicos/cte/consulta-situacao.md)
- [CTe - Consulta status de serviço](servicos/cte/consulta-status-servico.md)
- [CTe - Eventos](servicos/cte/eventos.md)
- [DARE](servicos/dare/)
- [DARE - Consulta de receitas](servicos/dare/consulta-receitas.md)
- [DARE - Recepção](servicos/dare/recepcao.md)
- [MDFe](servicos/mdfe/)
- [MDFe - Autorização síncrona](servicos/mdfe/autorizacao-sincrona.md)
- [MDFe - Consulta de não encerrados](servicos/mdfe/consulta-nao-encerrados.md)
- [MDFe - Consulta de situação](servicos/mdfe/consulta-situacao.md)
- [MDFe - Consulta status de serviço](servicos/mdfe/consulta-status-servico.md)
- [MDFe - Eventos](servicos/mdfe/eventos.md)
- [NF-e ABI](servicos/nfeabi/)
- [NF-e ABI - Autorização síncrona](servicos/nfeabi/autorizacao-sincrona.md)
- [NF-e ABI - Consulta status de serviço](servicos/nfeabi/consulta-status-servico.md)
- [NF-e ABI - Consulta de protocolo](servicos/nfeabi/consulta-protocolo.md)
- [NFCom](servicos/nfcom/)
- [NFCom - Autorização síncrona](servicos/nfcom/autorizacao-sincrona.md)
- [NFCom - Consulta de situação](servicos/nfcom/consulta-situacao.md)
- [NFCom - Consulta status de serviço](servicos/nfcom/consulta-status-servico.md)
- [NFCom - Eventos](servicos/nfcom/eventos.md)
- [NFGas](servicos/nfgas/)
- [NFGas - Autorização síncrona](servicos/nfgas/autorizacao-sincrona.md)
- [NFGas - Consulta de situação](servicos/nfgas/consulta-situacao.md)
- [NFGas - Consulta status de serviço](servicos/nfgas/consulta-status-servico.md)
- [NFGas - Eventos](servicos/nfgas/eventos.md)
- [NF3e](servicos/nf3e/)
- [NF3e - Autorização síncrona](servicos/nf3e/autorizacao-sincrona.md)
- [NF3e - Consulta de situação](servicos/nf3e/consulta-situacao.md)
- [NF3e - Consulta status de serviço](servicos/nf3e/consulta-status-servico.md)
- [NF3e - Eventos](servicos/nf3e/eventos.md)
- [BPe](servicos/bpe/)
- [BPe - Autorização síncrona](servicos/bpe/autorizacao-sincrona.md)
- [BPe - Autorização síncrona de BPe TA](servicos/bpe/autorizacao-sincrona-bpe-ta.md)
- [BPe - Autorização síncrona de BPe TM](servicos/bpe/autorizacao-sincrona-bpe-tm.md)
- [BPe - Consulta de situação](servicos/bpe/consulta-situacao.md)
- [BPe - Consulta status de serviço](servicos/bpe/consulta-status-servico.md)
- [BPe - Eventos](servicos/bpe/eventos.md)
- [CIOT - Visão geral e provedores ANTT e eFrete](servicos/ciot/)
- [CIOT - Cadastro de motorista no eFrete](servicos/ciot/cadastro-motorista-efrete.md)
- [CIOT - Cadastro de proprietário no eFrete](servicos/ciot/cadastro-proprietario-efrete.md)
- [CIOT - Cadastro de veículo no eFrete](servicos/ciot/cadastro-veiculo-efrete.md)
- [CIOT - Cancelamento da operação de transporte](servicos/ciot/cancelamento-operacao-transporte.md)
- [CIOT - Consultar CIOT gerado](servicos/ciot/consultar-ciot-gerado.md)
- [CIOT - Consultar exceção](servicos/ciot/consultar-excecao.md)
- [CIOT - Consultar frota do transportador](servicos/ciot/consultar-frota-transportador.md)
- [CIOT - Consultar situação do transportador](servicos/ciot/consultar-situacao-transportador.md)
- [CIOT - Declaração de operação de transporte](servicos/ciot/declaracao-operacao-transporte.md)
- [CIOT - Encerramento da operação de transporte](servicos/ciot/encerramento-operacao-transporte.md)
- [CIOT - Gerar identificador da operação de transporte](servicos/ciot/gerar-id-operacao-transporte.md)
- [CIOT - Obter o PDF da operação de transporte no eFrete](servicos/ciot/obter-pdf-operacao-transporte-efrete.md)
- [CIOT - Retificação da operação de transporte](servicos/ciot/retificacao-operacao-transporte.md)
- [DCe](servicos/dce/)
- [DCe - Autorização síncrona](servicos/dce/autorizacao-sincrona.md)
- [DCe - Consulta de situação](servicos/dce/consulta-situacao.md)
- [DCe - Consulta status de serviço](servicos/dce/consulta-status-servico.md)
- [DCe - Eventos](servicos/dce/eventos.md)
- [DFe](servicos/dfe/)
- [DFe - Distribuição](servicos/dfe/distribuicao-dfe.md)
- [DFe - Distribuição de CT-e](servicos/dfe/distribuicao-dfe-cte.md)
- [eBoleto](servicos/eboleto/)
- [eBoleto - Alterar vencimento do boleto](servicos/eboleto/alterar-vencimento.md)
- [eBoleto - Cancelar boleto](servicos/eboleto/cancelar-boleto.md)
- [eBoleto - Consultar boleto](servicos/eboleto/consultar-boleto.md)
- [eBoleto - Enviar instrução do boleto](servicos/eboleto/enviar-instrucao.md)
- [eBoleto - Informar pagamento do boleto](servicos/eboleto/informar-pagamento.md)
- [eBoleto - Registrar boleto](servicos/eboleto/registrar-boleto.md)
- [eSocial](servicos/esocial/)
- [eSocial - Consulta de identificadores de eventos](servicos/esocial/consulta-identificadores-eventos.md)
- [eSocial - Consulta de lote de eventos](servicos/esocial/consulta-lote-eventos.md)
- [eSocial - Download de eventos](servicos/esocial/download-eventos.md)
- [eSocial - Recepção de lote de eventos](servicos/esocial/recepcao-lote-eventos.md)
- [EFD-Reinf](servicos/efdreinf/)
- [EFD-Reinf - Consulta de lote assíncrono](servicos/efdreinf/consulta-lote-assincrono.md)
- [EFD-Reinf - Consultas](servicos/efdreinf/consultas.md)
- [EFD-Reinf - Recepção de lote de eventos](servicos/efdreinf/recepcao-lote-eventos.md)
- [PIX](servicos/pix/)
- [PIX - Criar cobrança](servicos/pix/criar-cobranca.md)
- [PIX - Consultar movimentos](servicos/pix/consultar-movimentos.md)
- [PIX - Consultar PIX por TxId](servicos/pix/consultar-pix.md)
- [uMessenger](servicos/umessenger/)
- [uMessenger - Envio de mensagens](servicos/umessenger/envio-mensagens.md)
- [GNRE](servicos/gnre/)
- [GNRE - Consulta de configuração da UF](servicos/gnre/consulta-configuracao-uf.md)
- [GNRE - Consulta de resultado do lote](servicos/gnre/consulta-resultado-lote.md)
- [GNRE - Recepção de lote](servicos/gnre/recepcao-lote.md)

## Erros e soluções

- [Erros e soluções](erros-e-solucoes/erros-e-solucoes.md)
  - [Falhas de conexão relacionadas aos certificados raiz do Windows](erros-e-solucoes/erros-e-solucoes.md#erro-certificados-raiz-windows-desatualizados)

## Referencias

- [Referencias](referencias/)
- [Apoio e Suporte](referencias/apoio-e-suporte.md)
- [Menu principal](referencias/menu-principal.md)
- [Notas técnicas e notícias para desenvolvedores](referencias/notas-tecnicas-e-noticias-para-desenvolvedores.md)
- [Notas técnicas vigentes e prazos](referencias/notas-tecnicas-vigentes.md) — notas, manuais e resumos da planilha, com cronogramas por etapa e UF.
- [Tela Log](referencias/tela-log.md)
- [Tela Sobre](referencias/tela-sobre.md)
- [Tela Validar XML](referencias/tela-validar-xml.md)
- [Perguntas frequentes](referencias/perguntas-frequentes.md)
  - [NF-e sem XML completo na consulta de documentos destinados](referencias/perguntas-frequentes.md#faq-nfe-sem-xml-completo-na-distribuicao)
  - [Geração de idCSRT e hashCSRT da NF-e/NFC-e](referencias/perguntas-frequentes.md#faq-gerar-idcsrt-hashcsrt-nfe-nfce)
  - [Impressão de IBS e CBS no DANFE](referencias/perguntas-frequentes.md#faq-impressao-ibs-cbs-danfe)
  - [Documentação e modelos XML da NFS-e Nacional](referencias/perguntas-frequentes.md#faq-documentacao-modelos-xml-nfse-nacional)
  - [Retenção de PIS, COFINS e CSLL na NFS-e de São Paulo — layout 2](referencias/perguntas-frequentes.md#faq-retencao-pis-cofins-csll-nfse-sp-layout-2)
- [Reforma Tributária - NFe/NFCe](referencias/reforma-tributaria-nfe-nfce.md)
  - [NF-e e NFC-e na RTC — modelos XML, eventos e TXT (NT 2025.002 v1.60 e NT 2026.011 v1.00)](https://github.com/Unimake/Uninfe/blob/main/exemplos%20xml/NFe%20e%20NFCe%204.00/NFe/Exemplos%20RTC/NFe-NFCe-Mudancas-RTC-NT-2025.002-v1.60-e-2026.011.md)
- [Reforma Tributária - NFSe](referencias/reforma-tributaria-nfse.md) — inclui tabelas de alíquotas do ISSQN por município e UF.
- PENDENTE DE VALIDAÇÃO: criar `referencias/estrutura-de-pastas.md`
- PENDENTE DE VALIDAÇÃO: criar `referencias/tipos-de-retorno.md`
- PENDENTE DE VALIDAÇÃO: criar `referencias/exemplos-xml.md`

## Controle Interno

- [Catalogo da documentacao](_catalogo-documentacao.md)
