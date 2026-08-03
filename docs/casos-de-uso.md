# Casos de uso

O diagrama resume as operações expostas pela API e os perfis autorizados em cada grupo. O cardápio por unidade pode ser consultado sem autenticação; as demais operações exigem JWT, salvo cadastro e login.

```mermaid
flowchart LR
    cliente["Cliente<br/>(App/Web/Totem)"]
    atendente["Atendente"]
    cozinha["Cozinha"]
    gestao["Gerente / Administrador"]
    gateway["Gateway de Pagamento<br/>(mock)"]

    subgraph sistema["API Raízes do Nordeste"]
        acesso(["Cadastrar-se e autenticar-se"])
        cardapio(["Consultar cardápio por unidade"])
        perfil(["Consultar perfil"])
        pedido(["Criar pedido"])
        consultarPedido(["Consultar pedidos"])
        pagamento(["Solicitar ou consultar pagamento"])
        cancelar(["Cancelar pedido"])
        status(["Atualizar status do pedido"])
        fidelidade(["Consultar e resgatar pontos"])
        produto(["Cadastrar e atualizar produtos"])
        unidade(["Cadastrar unidade"])
        estoque(["Consultar e movimentar estoque"])
        auditoria(["Consultar auditoria"])
    end

    cliente --- acesso
    cliente --- cardapio
    cliente --- perfil
    cliente --- pedido
    cliente --- consultarPedido
    cliente --- pagamento
    cliente --- cancelar
    cliente --- fidelidade

    atendente --- acesso
    atendente --- cardapio
    atendente --- pedido
    atendente --- consultarPedido
    atendente --- pagamento
    atendente --- status

    cozinha --- acesso
    cozinha --- consultarPedido
    cozinha --- status

    gestao --- acesso
    gestao --- consultarPedido
    gestao --- produto
    gestao --- estoque
    gestao --- auditoria
    gestao --- status
    gestao --- cancelar
    gestao --- unidade

    gateway --- pagamento
```

No grupo de gestão, cadastrar unidade é exclusivo de `ADMIN`; cadastrar ou atualizar produto, consultar ou movimentar estoque e consultar auditoria aceitam os perfis definidos nos controllers. A atualização de status e o cancelamento são operações do `GERENTE`, não do `ADMIN`. O cliente só consulta os próprios pedidos e pagamentos e só pode cancelar um pedido próprio.

## Feature: Realizar Pedido + Solicitar Pagamento

**Descrição:** permite que um cliente ou atendente crie um pedido em uma unidade e, em seguida, solicite seu processamento pelo gateway de pagamento simulado. O pedido nasce aguardando pagamento. Somente uma aprovação altera o pedido para pago, baixa o estoque e credita pontos.

**Ator principal:** cliente autenticado. O atendente também pode executar o fluxo em nome do atendimento de balcão.

**Atores de apoio:** gateway de pagamento mock, unidade, estoque, programa de fidelidade e auditoria.

### Pré-condições

1. O usuário está autenticado com perfil `CLIENTE` ou `ATENDENTE`.
2. A unidade informada existe e está ativa.
3. Há pelo menos um item no pedido.
4. Todos os produtos informados existem, estão ativos e possuem estoque suficiente na unidade.
5. O canal e a forma de pagamento pertencem aos enums aceitos pela API.

### Pós-condições

1. O pedido e seus itens ficam persistidos, com os preços praticados no momento da criação.
2. Cada solicitação processada gera um registro de pagamento, aprovado ou recusado.
3. Quando o pagamento é aprovado, o pedido passa para `PAGO`, o estoque é baixado, os pontos são creditados e o log `PAGAMENTO_APROVADO` é gravado.
4. Quando o pagamento é recusado, o pedido continua em `AGUARDANDO_PAGAMENTO`, o estoque e os pontos não mudam e o log `PAGAMENTO_RECUSADO` é gravado.
5. A criação do pedido gera o log `PEDIDO_CRIADO`.

### Fluxo base

1. O ator escolhe uma unidade e os produtos desejados.
2. O cliente envia `POST /pedidos` com `canalPedido`, `unidadeId`, `itens` e `formaPagamento`.
3. A API identifica o usuário pelo JWT e verifica se a unidade existe e está ativa.
4. Para cada item, o serviço busca o produto, verifica se está ativo e consulta a quantidade disponível na unidade.
5. O serviço copia o preço atual do produto para `PrecoUnitario`, calcula cada subtotal e soma o total do pedido.
6. A API persiste o pedido com status `AGUARDANDO_PAGAMENTO`, persiste os itens e registra a auditoria.
7. A API responde `201 Created` com o pedido criado.
8. O cliente envia `POST /pagamentos` com o identificador do pedido e a forma de pagamento.
9. O serviço carrega o pedido com seus itens e confirma que o status ainda é `AGUARDANDO_PAGAMENTO`.
10. O mock arredonda o total para inteiro. Se o resultado não for múltiplo de 7, aprova o pagamento.
11. A API registra o pagamento como `APROVADO`, muda o pedido para `PAGO`, desconta as quantidades dos estoques e credita `floor(total)` pontos ao usuário.
12. A API grava o log `PAGAMENTO_APROVADO` e responde `200 OK` com os dados da transação.

### Fluxos de exceção

- **Unidade inexistente ou inativa:** no passo 3, a API interrompe a criação e responde `404` com o erro `NAO_ENCONTRADO`.
- **Produto inexistente ou inativo:** no passo 4, a API interrompe a criação e responde `404` com o erro `NAO_ENCONTRADO`.
- **Estoque insuficiente:** no passo 4, a API reúne os itens sem quantidade suficiente e responde `409` com o erro `ESTOQUE_INSUFICIENTE`. Nada é baixado.
- **Pedido inexistente no pagamento:** no passo 9, a API responde `404` com o erro `NAO_ENCONTRADO`.
- **Pagamento recusado:** no passo 10, se o total arredondado for múltiplo de 7, o pagamento é registrado como `RECUSADO`; a API responde `200 OK`, mantém o pedido aguardando pagamento e permite uma nova tentativa.
- **Pagamento repetido após conclusão ou cancelamento:** no passo 9, se o pedido não estiver em `AGUARDANDO_PAGAMENTO`, a API responde `409` com o erro `PEDIDO_JA_PROCESSADO`.

### Regras de negócio

- **RN01 — preço congelado:** o preço do produto é copiado para `ItemPedido.PrecoUnitario` na criação. Alterações posteriores no cadastro do produto não mudam o pedido.
- **RN02 — cálculo do total:** cada subtotal é `PrecoUnitario × Quantidade`, e o total é a soma dos subtotais.
- **RN03 — idempotência por estado:** pedidos fora de `AGUARDANDO_PAGAMENTO` não aceitam novo pagamento. Uma recusa não muda esse estado e, por isso, permite nova tentativa.
- **RN04 — baixa de estoque:** a criação apenas valida a disponibilidade. A quantidade é descontada somente depois da aprovação do pagamento.
- **RN05 — decisão do mock:** total arredondado múltiplo de 7 resulta em `RECUSADO`; os demais valores resultam em `APROVADO`.
- **RN06 — fidelidade:** uma aprovação credita a parte inteira inferior do total do pedido como pontos.
