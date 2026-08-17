# Raízes do Nordeste

API REST para a rede de lanchonetes Raízes do Nordeste, com matriz e unidades, atendimento por App, Totem, Balcão, Pickup e Web. A stack é .NET 8, Entity Framework Core, SQLite e autenticação JWT com perfis.

## Requisito

- [.NET 8 SDK](https://dotnet.microsoft.com/pt-br/download/dotnet/8.0)

## Variáveis de ambiente

Não é necessário configurar nada para avaliar: os valores padrão estão em `appsettings.json`. O arquivo `.env.example` mostra o que pode ser sobrescrito. Para trocar o segredo JWT, defina a variável de ambiente `Jwt__Secret`.

## Como rodar

```bash
dotnet restore
dotnet run --project src/RaizesDoNordeste.API
```

Na primeira execução, o banco SQLite `raizesdonordeste.db` é criado automaticamente, as migrations são aplicadas e a carga inicial (usuários, unidades, produtos e estoque) é inserida.

## Swagger

Acesse `http://localhost:5000/swagger`.

Para chamar rotas protegidas: faça login, clique em **Authorize** e informe `Bearer <token>`.

## Usuários de teste

| Perfil | E-mail | Senha |
|---|---|---|
| ADMIN | `admin@raizes.com` | `Admin@123` |
| GERENTE | `gerente@raizes.com` | `Gerente@123` |
| ATENDENTE | `atendente@raizes.com` | `Atendente@123` |
| COZINHA | `cozinha@raizes.com` | `Cozinha@123` |
| CLIENTE | `cliente@raizes.com` | `Cliente@123` |

## Testes com Postman

1. Importe `docs/RaizesDoNordeste.postman_collection.json`.
2. Confirme que a variável `baseUrl` está como `http://localhost:5000`.
3. Execute a coleção na ordem. Os scripts propagam token e IDs entre as requisições.

A coleção cobre autenticação, autorização, validações, estoque, pagamento mock (aprovado e recusado) e auditoria.

## Padrão de erro

```json
{
  "error": "ESTOQUE_INSUFICIENTE",
  "message": "Não há quantidade suficiente para um ou mais itens.",
  "details": [
    {
      "field": "itens[0].quantidade",
      "issue": "Solicitado: 100. Disponível: 50"
    }
  ],
  "timestamp": "2026-07-18T18:00:00Z",
  "path": "/pedidos",
  "requestId": "0HN..."
}
```

## Documentação técnica

- [Casos de uso](docs/casos-de-uso.md)
- [DER](docs/der.md)
- [Diagrama de classes](docs/diagrama-classes.md)
- [Diagrama de sequência](docs/diagrama-sequencia.md)
- [Arquitetura](docs/arquitetura.md)
- [Coleção Postman](docs/RaizesDoNordeste.postman_collection.json)

## Repositório

https://github.com/Alexsander092/Raizes-do-Nordeste
