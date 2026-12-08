# Roteamento de NFS-e Nacional e municipal por XML

O ERP pode usar um único cadastro para emitir NFS-e pelo autorizador municipal e pelo Ambiente Nacional. Mantenha o município real, o ambiente, o certificado e as pastas de integração da empresa. O XML direciona a operação. A autorização depende do enquadramento fiscal e da habilitação da empresa no ambiente competente.

## Dois pedidos no mesmo cadastro

Neste exemplo, a empresa de CNPJ fictício `99999999000191` está cadastrada em São Paulo (`3550308`), no ambiente de homologação. Grave os dois arquivos na mesma pasta de envio. Os trechos mostram os elementos que identificam o leiaute. Complete cada XML com os campos exigidos pelo autorizador.

**Emissão municipal, arquivo `servico-001-env-loterps.xml`**

```xml
<sp:PedidoEnvioLoteRPS xmlns:sp="http://www.prefeitura.sp.gov.br/nfe">
  <Cabecalho Versao="1">
    <CPFCNPJRemetente><CNPJ>99999999000191</CNPJ></CPFCNPJRemetente>
    <!-- Demais campos do cabeçalho -->
  </Cabecalho>
  <!-- RPS do leiaute paulistano -->
</sp:PedidoEnvioLoteRPS>
```

**Emissão nacional, arquivo `locacao-002-env-loterps.xml`**

```xml
<DPS xmlns="http://www.sped.fazenda.gov.br/nfse" versao="1.01">
  <infDPS Id="DPS355030829999999900019100001000000000000002">
    <tpAmb>2</tpAmb>
    <dhEmi>2026-12-08T09:00:00-03:00</dhEmi>
    <verAplic>1.00</verAplic>
    <serie>1</serie>
    <nDPS>2</nDPS>
    <dCompet>2026-12-08</dCompet>
    <tpEmit>1</tpEmit>
    <cLocEmi>3550308</cLocEmi>
    <!-- Grupos fiscais do leiaute nacional -->
  </infDPS>
</DPS>
```

A raiz `DPS` e o namespace `http://www.sped.fazenda.gov.br/nfse` identificam o leiaute nacional. XMLs sem assinatura podem usar namespace padrão ou prefixado. Para XMLs nacionais já assinados, use namespace padrão nos elementos fiscais. O código `1001058` identifica o autorizador internamente. O XML mantém `cLocEmi` e os demais códigos IBGE reais. A conexão nacional usa o ambiente e o certificado da empresa, sem credenciais municipais.

```mermaid
flowchart TD
  A["Gravar o XML<br/>no diretório de envio"] --> B["Identificar o leiaute<br/>e a operação"]
  B --> C["Executar no<br/>autorizador escolhido"]
  B --> D["Gerar .err e arquivar<br/>a entrada em Erro"]
  C --> E["Gravar o retorno<br/>no diretório de retorno"]
  E --> F["Arquivar a NFS-e nacional<br/>autorizada em Enviados"]
```

| Arquivo | Pasta | Quando é gerado |
| --- | --- | --- |
| `<identificador>-ret-loterps.xml` | Retorno | Resposta da emissão municipal ou nacional |
| `<identificador>-ret-loterps.err` | Retorno | Erro local, como leiaute incompatível, versão indisponível ou falha de comunicação |
| `<chave>-procnfse.xml` | Enviados, em `Autorizados` | NFS-e nacional autorizada. O UniNFe aciona o UniDANFE conforme o cadastro |

## Consultas, cancelamento, eventos e substituição

| Operação | Sufixo do pedido | Estrutura nacional |
| --- | --- | --- |
| Consultar NFS-e por chave | `-ped-sitnfse.xml` | `NFSe/infNFSe` com o `Id` da nota |
| Consultar NFS-e por DPS | `-ped-sitnfserps.xml` | `DPS/infDPS` com o `Id` da DPS |
| Cancelar | `-ped-cannfse.xml` | `pedRegEvento/infPedReg` com `e101101` |
| Registrar evento | `-ped-regev.xml` | `pedRegEvento/infPedReg` com os dados do evento |
| Consultar evento específico | `-ped-consevennfse.xml` | `consPedRegEvento/infConsPedRegEvento` |
| Consultar eventos por chave | `-cons-chaveacesso.xml` | `consultaEventosNFSeChaveAcesso/ChaveNFSe`. Sufixo exclusivo do Ambiente Nacional |
| Distribuir por NSU | `-cons-nsunfse.xml` | `distribuicaoNFSe/NSU`. Sufixo exclusivo do Ambiente Nacional |
| Substituir NFS-e Nacional | `-env-loterps.xml` | Nova `DPS` com o grupo `infDPS/subst` |

As consultas com sufixo exclusivo aceitam XML sem namespace ou no namespace nacional, com ou sem prefixo. O elemento que contém a chave ou o NSU deve usar o mesmo namespace da raiz. Os demais pedidos nacionais da tabela usam o namespace nacional. Pedidos genéricos seguem o destino legado conforme o cadastro e o leiaute. Tamanho da chave, número do RPS, CNPJ e código IBGE, por si sós, não indicam o autorizador.

Há provedores municipais que aceitam as mesmas raízes `DPS`, `NFSe` ou `pedRegEvento` no namespace nacional. Quando o catálogo da DLL também reconhece o pedido para a operação do provedor cadastrado, vale o roteamento legado. Para indicar o Ambiente Nacional nesse caso, inclua `<?uninfe-nfse nacional?>` antes da raiz, após a declaração XML, se presente. A instrução exige uma das estruturas nacionais descritas neste guia e é removida antes de chamar a DLL.

## Versões e falhas

A Unimake.DFe resolve a versão e o endpoint para o ambiente cadastrado. A transmissão de um novo leiaute depende de o pacote instalado reconhecer a versão e conter o endpoint do ambiente. Após rejeição, timeout ou erro, a operação permanece no autorizador e na versão selecionados. O log registra o arquivo, o padrão, o autorizador, o serviço, a versão e o ambiente.

Se a pasta Erro estiver indisponível, o UniNFe tenta preservar a entrada em uma subpasta de recuperação chamada `Erro NFSe`, abaixo da pasta que recebeu o arquivo. Essa subpasta fica fora da varredura da fila. O ERP deve consultar a situação da nota antes de decidir se reenviará um pedido que teve falha de comunicação.
