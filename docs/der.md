# Diagrama entidade-relacionamento

O DER abaixo foi montado a partir do `AppDbContextModelSnapshot` e das configurações do Entity Framework Core. Os nomes correspondem às tabelas reais do banco SQLite.

```mermaid
erDiagram
    USUARIOS {
        int Id PK
        string Nome
        string Email UK
        string SenhaHash
        string Perfil
        bool ConsentimentoLgpd
        datetime DataConsentimento
        datetime CriadoEm
        datetime AtualizadoEm
    }

    UNIDADES {
        int Id PK
        string Nome
        string Endereco
        string Cidade
        string Estado
        bool Ativa
        datetime CriadoEm
    }

    PRODUTOS {
        int Id PK
        string Nome
        string Descricao
        decimal Preco
        string Categoria
        bool Ativo
        datetime CriadoEm
    }

    ESTOQUES {
        int Id PK
        int UnidadeId FK
        int ProdutoId FK
        int Quantidade
        datetime AtualizadoEm
    }

    PEDIDOS {
        int Id PK
        int UsuarioId FK
        int UnidadeId FK
        string CanalPedido
        string Status
        string FormaPagamento
        decimal Total
        datetime CriadoEm
        datetime AtualizadoEm
    }

    ITENS_PEDIDO {
        int Id PK
        int PedidoId FK
        int ProdutoId FK
        int Quantidade
        decimal PrecoUnitario
        decimal Subtotal
    }

    PAGAMENTOS {
        int Id PK
        int PedidoId FK
        string Status
        decimal Valor
        string TransacaoExternaId
        string Mensagem
        datetime CriadoEm
    }

    FIDELIDADES {
        int Id PK
        int UsuarioId FK,UK
        int PontosAcumulados
        int PontosUtilizados
        int SaldoPontos
        datetime AtualizadoEm
    }

    HISTORICOS_FIDELIDADE {
        int Id PK
        int FidelidadeId FK
        int Pontos
        string Tipo
        string Descricao
        datetime CriadoEm
    }

    LOGS_AUDITORIA {
        int Id PK
        int UsuarioId FK
        string Acao
        string Entidade
        int EntidadeId
        string DetalhesJson
        datetime CriadoEm
    }

    USUARIOS ||--o{ PEDIDOS : realiza
    USUARIOS ||--o| FIDELIDADES : possui
    USUARIOS ||--o{ LOGS_AUDITORIA : origina
    UNIDADES ||--o{ ESTOQUES : mantém
    PRODUTOS ||--o{ ESTOQUES : compõe
    UNIDADES ||--o{ PEDIDOS : recebe
    PEDIDOS ||--o{ ITENS_PEDIDO : contém
    PRODUTOS ||--o{ ITENS_PEDIDO : referencia
    PEDIDOS ||--o{ PAGAMENTOS : recebe
    FIDELIDADES ||--o{ HISTORICOS_FIDELIDADE : registra
```

## Restrições e decisões refletidas no banco

- `Usuarios.Email` possui índice único.
- `Fidelidades.UsuarioId` possui índice único, portanto um usuário tem no máximo uma conta de fidelidade.
- A combinação `Estoques.UnidadeId + Estoques.ProdutoId` possui índice único. Só pode existir um saldo por produto em cada unidade.
- Os enums de pedido, pagamento e perfil são armazenados como texto.
- Os valores monetários usam precisão `(18, 2)`.
- A exclusão de um pedido remove seus itens em cascata. A exclusão de uma fidelidade remove seu histórico em cascata. As demais FKs relevantes usam exclusão restrita.
- `LogsAuditoria.EntidadeId` identifica o registro afetado, mas não é uma chave estrangeira, pois o log pode apontar para tipos diferentes de entidade.

## Cardinalidade de pagamentos

No modelo atual, `Pagamentos.PedidoId` tem índice comum, sem restrição de unicidade. Assim, a cardinalidade persistida é **um pedido para zero ou muitos pagamentos**, coerente com novas tentativas após uma recusa. Depois que um pagamento é aprovado, o pedido muda para `PAGO` e a regra da aplicação rejeita novas tentativas com `409`. Portanto, o banco não implementa uma relação 1:1 estrita.
