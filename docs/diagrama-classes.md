# Diagrama de classes do domínio

As classes de domínio são entidades simples, sem métodos próprios. As regras de negócio ficam nos serviços da camada de Aplicação. O diagrama apresenta os atributos persistidos, as propriedades de navegação e os enums existentes no projeto.

```mermaid
classDiagram
    class Usuario {
        +int Id
        +string Nome
        +string Email
        +string SenhaHash
        +PerfilUsuario Perfil
        +bool ConsentimentoLgpd
        +DateTime DataConsentimento
        +DateTime CriadoEm
        +DateTime? AtualizadoEm
    }

    class Unidade {
        +int Id
        +string Nome
        +string Endereco
        +string Cidade
        +string Estado
        +bool Ativa
        +DateTime CriadoEm
    }

    class Produto {
        +int Id
        +string Nome
        +string Descricao
        +decimal Preco
        +string Categoria
        +bool Ativo
        +DateTime CriadoEm
    }

    class Estoque {
        +int Id
        +int UnidadeId
        +int ProdutoId
        +int Quantidade
        +DateTime AtualizadoEm
        +Unidade? Unidade
        +Produto? Produto
    }

    class Pedido {
        +int Id
        +int UsuarioId
        +int UnidadeId
        +CanalPedido CanalPedido
        +StatusPedido Status
        +FormaPagamento FormaPagamento
        +decimal Total
        +DateTime CriadoEm
        +DateTime? AtualizadoEm
        +Usuario? Usuario
        +Unidade? Unidade
        +List~ItemPedido~ Itens
    }

    class ItemPedido {
        +int Id
        +int PedidoId
        +int ProdutoId
        +int Quantidade
        +decimal PrecoUnitario
        +decimal Subtotal
        +Pedido? Pedido
        +Produto? Produto
    }

    class Pagamento {
        +int Id
        +int PedidoId
        +StatusPagamento Status
        +decimal Valor
        +string TransacaoExternaId
        +string Mensagem
        +DateTime CriadoEm
        +Pedido? Pedido
    }

    class Fidelidade {
        +int Id
        +int UsuarioId
        +int PontosAcumulados
        +int PontosUtilizados
        +int SaldoPontos
        +DateTime AtualizadoEm
        +Usuario? Usuario
        +List~HistoricoFidelidade~ Historicos
    }

    class HistoricoFidelidade {
        +int Id
        +int FidelidadeId
        +int Pontos
        +string Tipo
        +string Descricao
        +DateTime CriadoEm
        +Fidelidade? Fidelidade
    }

    class LogAuditoria {
        +int Id
        +int UsuarioId
        +string Acao
        +string Entidade
        +int EntidadeId
        +string DetalhesJson
        +DateTime CriadoEm
        +Usuario? Usuario
    }

    class PerfilUsuario {
        <<enumeration>>
        ADMIN
        GERENTE
        ATENDENTE
        COZINHA
        CLIENTE
    }

    class CanalPedido {
        <<enumeration>>
        APP
        TOTEM
        BALCAO
        PICKUP
        WEB
    }

    class StatusPedido {
        <<enumeration>>
        AGUARDANDO_PAGAMENTO
        PAGO
        EM_PREPARO
        PRONTO
        ENTREGUE
        CANCELADO
    }

    class FormaPagamento {
        <<enumeration>>
        PIX
        CARTAO_CREDITO
        CARTAO_DEBITO
        DINHEIRO
        MOCK
    }

    class StatusPagamento {
        <<enumeration>>
        PENDENTE
        APROVADO
        RECUSADO
    }

    class TipoMovimentacaoEstoque {
        <<enumeration>>
        ENTRADA
        SAIDA
    }

    Usuario "1" <-- "0..*" Pedido : usuário
    Unidade "1" <-- "0..*" Pedido : unidade
    Pedido "1" *-- "0..*" ItemPedido : itens
    Produto "1" <-- "0..*" ItemPedido : produto
    Unidade "1" <-- "0..*" Estoque : unidade
    Produto "1" <-- "0..*" Estoque : produto
    Pedido "1" <-- "0..*" Pagamento : pedido
    Usuario "1" <-- "0..1" Fidelidade : usuário
    Fidelidade "1" *-- "0..*" HistoricoFidelidade : históricos
    Usuario "1" <-- "0..*" LogAuditoria : usuário

    Usuario --> PerfilUsuario
    Pedido --> CanalPedido
    Pedido --> StatusPedido
    Pedido --> FormaPagamento
    Pagamento --> StatusPagamento
```

`TipoMovimentacaoEstoque` não é atributo de uma entidade persistida. Ele é usado na requisição de movimentação para distinguir entrada e saída. A associação entre pedido e pagamento aparece como `0..*` porque essa é a cardinalidade configurada no Entity Framework; uma tentativa recusada pode ser seguida por outra.
