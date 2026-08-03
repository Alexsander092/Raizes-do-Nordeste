# Arquitetura

A solução está dividida em quatro projetos .NET 8. A API funciona como ponto de entrada e raiz de composição: recebe as requisições, configura autenticação e registra as implementações concretas dos serviços e repositórios.

```mermaid
flowchart TB
    clientes["App / Web / Totem / Balcão"]

    subgraph solucao["Raízes do Nordeste"]
        api["API<br/>Controllers, JWT, Swagger,<br/>middleware e injeção de dependência"]
        aplicacao["Aplicação<br/>DTOs, interfaces de serviços<br/>e casos de uso"]
        dominio["Domínio<br/>Entidades, enums, exceções<br/>e contratos de repositório"]
        infraestrutura["Infraestrutura<br/>EF Core, repositórios,<br/>migrations e seed"]
    end

    sqlite[("SQLite<br/>raizesdonordeste.db")]

    clientes -->|"HTTP / JSON"| api
    api -->|"executa casos de uso"| aplicacao
    aplicacao -->|"usa entidades e contratos"| dominio
    api -->|"compõe e inicializa"| infraestrutura
    infraestrutura -->|"implementa contratos e mapeia entidades"| dominio
    infraestrutura -.->|"referência de projeto declarada"| aplicacao
    infraestrutura -->|"EF Core"| sqlite
```

## Responsabilidade das camadas

**API:** contém os controllers e transforma chamadas HTTP em chamadas aos serviços da Aplicação. Também configura JWT e autorização por perfil, serialização JSON, Swagger, tratamento padronizado de erros, injeção de dependência e execução das migrations no início da aplicação.

**Aplicação:** coordena os casos de uso. Nessa camada estão as regras de criação e atualização de pedidos, pagamento mock, estoque, fidelidade, autenticação e auditoria, além dos DTOs usados na entrada e saída. Ela depende do Domínio para trabalhar com entidades, enums e interfaces de repositório.

**Domínio:** reúne o modelo central do sistema: entidades, enums, exceção de regra de negócio e contratos dos repositórios. O projeto não referencia as outras camadas.

**Infraestrutura:** persiste as entidades com EF Core e SQLite. Implementa os contratos de repositório definidos no Domínio e mantém os mapeamentos, migrations e dados iniciais. As configurações concretas são registradas pela API em `ConfiguracaoServicos`.

## Sentido das dependências

O fluxo principal é `API → Aplicação → Domínio`. A API também referencia a Infraestrutura porque conhece `AppDbContext`, aplica migrations e registra repositórios concretos. A Infraestrutura depende do Domínio para implementar suas interfaces.

O arquivo de projeto da Infraestrutura também declara uma referência para a Aplicação, embora o código-fonte dessa camada não use tipos dela atualmente. Essa referência aparece tracejada no diagrama por fazer parte da configuração real da solução, mas não do fluxo dos casos de uso.
