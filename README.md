# LojaApiDesafio

API desenvolvida em .NET / C# com Entity Framework Core e SQL Server para gerenciamento de pedidos, itens e confirmação de pagamento.

## Como rodar o projeto

1. Verifique a string de conexão (`DefaultConnection`) no arquivo `appsettings.json` apontando para a sua instância do SQL Server.
2. Abra o terminal na pasta do projeto e execute:

```bash
dotnet run
```

3. Acesse o Swagger no navegador (por exemplo, `https://localhost:7101/swagger/index.html`).

## Fluxo de uso e testes

- **Criar pedido (`POST`):** envie os dados do cliente e dos itens no corpo da requisição para gerar o pedido inicial.
- **Consultar pedido:** busque o pedido pelo `id` para conferir os dados salvos e os itens associados.
- **Confirmar pagamento:** chame o endpoint de confirmação de pagamento informando o `id` do pedido (ex.: `5`) e o `gatewayTransacaoId` no corpo da requisição:

```json
{
  "gatewayTransacaoId": "GW-005"
}
```
