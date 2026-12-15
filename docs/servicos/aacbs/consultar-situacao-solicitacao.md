# Consultar situação da solicitação AACBS

Use esta operação para acompanhar uma solicitação de débitos, créditos, pagamentos, recolhimentos, DARF do adquirente (RAD) ou DARF do contribuinte (PCONT) após receber o tíquete na abertura. Mantenha o mesmo contexto de empresa, credencial e ambiente. [Guia de integração AACBS](consulta-debitos-creditos.md)

## Arquivos da operação

Use as pastas configuradas para a empresa. O UniNFe preserva o identificador do pedido no retorno.

| Pasta | Sufixo do arquivo | Conteúdo |
|---|---|---|
| Envio | `-ped-aacbs-consultar-situacao-solicitacao.xml` | Pedido com o tíquete da abertura. |
| Retorno | `-ret-ped-aacbs-consultar-situacao-solicitacao.xml` | Situação da solicitação e dados de erro, quando aplicáveis. |
| Retorno | `-ret-ped-aacbs-consultar-situacao-solicitacao.err` | Falha no processamento do pedido pelo UniNFe. |

## Pedido XML

Grave o XML em UTF-8 com a raiz `consultarSituacaoSolicitacao`, o namespace AACBS e a versão `1.00`. O único campo do pedido é `tiqueteSolicitacao`. Copie o valor recebido na abertura pelo UniNFe. Antes da consulta, o UniNFe confere a empresa, a base do CNPJ, o ambiente e a credencial registrados para o tíquete. [Retomada por ambiente e tíquete](consulta-debitos-creditos.md#retomada-por-ambiente-e-tiquete)

O exemplo sintético usa o arquivo `creditos-0002-ped-aacbs-consultar-situacao-solicitacao.xml`.

```xml
<?xml version="1.0" encoding="utf-8"?>
<consultarSituacaoSolicitacao xmlns="http://www.unimake.com.br/dfe/aacbs" versao="1.00">
  <tiqueteSolicitacao>TÍQUETE-SINTÉTICO-CREDITOS-01</tiqueteSolicitacao>
</consultarSituacaoSolicitacao>
```

## Retorno XML

O exemplo de solicitação concluída corresponde ao arquivo `creditos-0002-ret-ped-aacbs-consultar-situacao-solicitacao.xml`.

```xml
<?xml version="1.0" encoding="utf-8"?>
<retConsultarSituacaoSolicitacao xmlns="http://www.unimake.com.br/dfe/aacbs" versao="1.00">
  <situacao>CONCLUIDA</situacao>
</retConsultarSituacaoSolicitacao>
```

| `situacao` | O que o ERP deve fazer |
|---|---|
| `PENDENTE` | A solicitação aguarda processamento. Guarde o tíquete e programe outra consulta de situação. |
| `EM_PROCESSAMENTO` | A Receita está processando a solicitação. Guarde o tíquete e consulte novamente quando o ERP decidir retomar. |
| `CONCLUIDA` | Use o mesmo tíquete para [consultar o link de download](consultar-link-download.md). O link será usado para [baixar o arquivo fiscal](baixar-arquivo-retorno.md). |
| `ERRO` | Registre o desfecho da solicitação e trate `codigoErro` e `mensagemErro`. |
| `EXPIRADA` | Registre a expiração e trate `codigoErro` e `mensagemErro`. |

Ao consultar novamente uma solicitação em andamento, gere outro identificador de arquivo e mantenha o mesmo tíquete. O ERP controla o momento de cada consulta.

Em `ERRO` ou `EXPIRADA`, a Receita também pode devolver `dadosInvalidos`. Cada `item` traz `campo`, `valor` e o atributo `tipo` com valor `texto` ou `numero`. Preserve o texto de `valor` como recebido, inclusive a grafia de números. O grupo pode vir vazio quando a origem devolve um conjunto vazio.

```xml
<retConsultarSituacaoSolicitacao xmlns="http://www.unimake.com.br/dfe/aacbs" versao="1.00">
  <situacao>ERRO</situacao>
  <codigoErro>DADOS_PAGAMENTO_RAD_INVALIDOS</codigoErro>
  <mensagemErro>Dados de pagamento inválidos no exemplo sintético.</mensagemErro>
  <dadosInvalidos>
    <item tipo="numero">
      <campo>valorDarfParcial[0]</campo>
      <valor>0.00</valor>
    </item>
  </dadosInvalidos>
</retConsultarSituacaoSolicitacao>
```

## Falhas de integração

Se houver um `.err`, leia a mensagem antes de decidir se deve consultar novamente. Em uma falha de autenticação, examine `HttpStatusCode` e `CodigoOAuth` quando presentes. As situações `ERRO` e `EXPIRADA` da Receita aparecem no retorno XML. [Erros e retomada no guia AACBS](consulta-debitos-creditos.md#erros-e-retomada)
