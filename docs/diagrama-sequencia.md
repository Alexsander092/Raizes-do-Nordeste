# Diagrama de sequência

Este diagrama representa o fluxo crítico de criação e pagamento de um pedido. O gateway mock não é uma integração externa no código atual: sua regra determinística está implementada dentro de `ServicoPagamentoMock`.

```mermaid
sequenceDiagram
    autonumber
    actor Cliente
    participant API as Controllers da API
    participant SP as ServicoPedido
    participant RU as RepositorioUnidade
    participant RP as RepositorioProduto
    participant RE as RepositorioEstoque
    participant RPed as RepositorioPedido
    participant AUD as ServicoAuditoria
    participant SPM as ServicoPagamentoMock
    participant RPag as RepositorioPagamento
    participant RF as RepositorioFidelidade

    Cliente->>API: POST /pedidos + JWT
    API->>SP: CriarPedidoAsync(requisicao, usuarioId)
    SP->>RU: ObterPorIdAsync(unidadeId)
    RU-->>SP: Unidade ou null

    alt Unidade inexistente ou inativa
        SP-->>API: RegraNegocioException 404
        API-->>Cliente: 404 NAO_ENCONTRADO
    else Unidade válida
        loop Para cada item
            SP->>RP: ObterPorIdAsync(produtoId)
            RP-->>SP: Produto ou null
            SP->>RE: ObterPorUnidadeEProdutoAsync(unidadeId, produtoId)
            RE-->>SP: Estoque ou null
            SP->>SP: Congelar preço e calcular subtotal
        end

        alt Produto inexistente ou inativo
            SP-->>API: RegraNegocioException 404
            API-->>Cliente: 404 NAO_ENCONTRADO
        else Algum item sem estoque suficiente
            SP-->>API: RegraNegocioException 409
            API-->>Cliente: 409 ESTOQUE_INSUFICIENTE
        else Todos os itens válidos
            SP->>SP: Somar subtotais e criar pedido AGUARDANDO_PAGAMENTO
            SP->>RPed: AdicionarAsync(pedido) e salvar
            RPed-->>SP: Pedido e itens persistidos
            SP->>AUD: Registrar PEDIDO_CRIADO
            AUD-->>SP: Log persistido
            SP-->>API: PedidoResposta
            API-->>Cliente: 201 Created
        end
    end

    Cliente->>API: POST /pagamentos + JWT
    API->>SPM: ProcessarPagamentoAsync(requisicao, usuarioId)
    SPM->>RPed: ObterPorIdComItensAsync(pedidoId)
    RPed-->>SPM: Pedido com itens ou null

    alt Pedido inexistente
        SPM-->>API: RegraNegocioException 404
        API-->>Cliente: 404 NAO_ENCONTRADO
    else Pedido fora de AGUARDANDO_PAGAMENTO
        SPM-->>API: RegraNegocioException 409
        API-->>Cliente: 409 PEDIDO_JA_PROCESSADO
    else Pedido aguardando pagamento
        SPM->>SPM: Arredondar total e calcular total % 7
        Note over SPM: Múltiplo de 7 = RECUSADO<br/>Demais valores = APROVADO
        SPM->>RPag: Adicionar pagamento e salvar
        RPag-->>SPM: Pagamento persistido

        alt Pagamento aprovado
            SPM->>RPed: Alterar pedido para PAGO
            loop Para cada item
                SPM->>RE: Obter estoque da unidade e produto
                RE-->>SPM: Estoque
                SPM->>RE: Descontar quantidade
            end
            SPM->>RE: Salvar alterações
            SPM->>RF: Obter ou criar fidelidade
            RF-->>SPM: Conta de fidelidade
            SPM->>RF: Creditar floor(total), registrar histórico e salvar
            SPM->>AUD: Registrar PAGAMENTO_APROVADO
            AUD-->>SPM: Log persistido
        else Pagamento recusado
            Note over SPM: Pedido continua AGUARDANDO_PAGAMENTO<br/>Estoque e pontos não mudam
            SPM->>AUD: Registrar PAGAMENTO_RECUSADO
            AUD-->>SPM: Log persistido
        end

        SPM->>RPed: Salvar alterações pendentes
        SPM-->>API: PagamentoResposta
        API-->>Cliente: 200 OK com APROVADO ou RECUSADO
    end
```

A validação de estoque acontece durante a criação, mas a quantidade só é alterada no ramo de pagamento aprovado. Como uma recusa mantém o pedido em `AGUARDANDO_PAGAMENTO`, outra tentativa pode gerar um novo registro em `Pagamentos`.
