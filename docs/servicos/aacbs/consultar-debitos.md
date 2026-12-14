# Consultar débitos da CBS

Use a operação Consultar Débitos para solicitar à Receita Federal a preparação dos dados de débitos da CBS. Habilite a integração na aba AACBS da empresa antes de gravar o pedido. [Configuração e fluxo da AACBS](consulta-debitos-creditos.md)

## Arquivo de envio

Grave o XML na pasta de envio da empresa com o sufixo `-ped-aacbs-consultar-debitos.xml`. Use um identificador único do ERP, como em `debitos-0001-ped-aacbs-consultar-debitos.xml`.

| Campo | Como preencher |
|---|---|
| `cnpj` | Informe os oito dígitos iniciais do CNPJ da matriz configurada na aba AACBS, sem máscara e com os zeros à esquerda. |
| `urlRetorno` | Campo opcional para indicar uma URL HTTPS que receba o aviso de conclusão. Omita o campo ao acompanhar a solicitação pela consulta de situação. |

O pedido abaixo usa uma base de CNPJ sintética.

```xml
<?xml version="1.0" encoding="utf-8"?>
<consultarDebitos xmlns="http://www.unimake.com.br/dfe/aacbs" versao="1.00">
  <cnpj>00000001</cnpj>
</consultarDebitos>
```

## Retorno

Quando a Receita aceita a abertura, o UniNFe grava `debitos-0001-ret-ped-aacbs-consultar-debitos.xml` na pasta Retorno. O XML contém o tíquete da solicitação e a estimativa de atendimento em segundos. O valor `-1` de `tEASegundos` indica que a estimativa está indisponível. Confirme o andamento pela consulta de situação, inclusive quando a estimativa for `0`.

```xml
<?xml version="1.0" encoding="utf-8"?>
<retConsultarDebitos xmlns="http://www.unimake.com.br/dfe/aacbs" versao="1.00">
  <tiqueteSolicitacao>TÍQUETE-SINTÉTICO-DEBITOS-01</tiqueteSolicitacao>
  <tEASegundos>0</tEASegundos>
</retConsultarDebitos>
```

Se a Receita devolver uma rejeição da abertura, trate `codigoErro` e `mensagemErro` no XML de retorno. Em caso de falha de arquivo, configuração, autenticação, comunicação ou validação do retorno, consulte `debitos-0001-ret-ped-aacbs-consultar-debitos.err`. Se o `.err` indicar `ResultadoIndeterminado`, verifique o desfecho da abertura antes de gerar outro pedido. [Erros e retomada](consulta-debitos-creditos.md#erros-e-retomada)

## Próxima etapa

Guarde o `tiqueteSolicitacao` associado à empresa, à credencial e ao ambiente usados na abertura. Use o mesmo tíquete para consultar o andamento. [Consultar situação da solicitação](consultar-situacao-solicitacao.md)

No arquivo final, interprete `origem` pelo domínio de débitos e preserve o código recebido. Por exemplo, o código `56` é válido em débitos. [Códigos de origem e documento no download](baixar-arquivo-retorno.md#dominios-de-origem-e-documento)
