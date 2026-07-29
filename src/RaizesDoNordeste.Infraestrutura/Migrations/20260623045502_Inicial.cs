using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RaizesDoNordeste.Infraestrutura.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Produtos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Descricao = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Preco = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Categoria = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Ativo = table.Column<bool>(type: "INTEGER", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Produtos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Unidades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Endereco = table.Column<string>(type: "TEXT", maxLength: 250, nullable: false),
                    Cidade = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Estado = table.Column<string>(type: "TEXT", maxLength: 2, nullable: false),
                    Ativa = table.Column<bool>(type: "INTEGER", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Unidades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    SenhaHash = table.Column<string>(type: "TEXT", maxLength: 250, nullable: false),
                    Perfil = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    ConsentimentoLgpd = table.Column<bool>(type: "INTEGER", nullable: false),
                    DataConsentimento = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "TEXT", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Estoques",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UnidadeId = table.Column<int>(type: "INTEGER", nullable: false),
                    ProdutoId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantidade = table.Column<int>(type: "INTEGER", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estoques", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Estoques_Produtos_ProdutoId",
                        column: x => x.ProdutoId,
                        principalTable: "Produtos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Estoques_Unidades_UnidadeId",
                        column: x => x.UnidadeId,
                        principalTable: "Unidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Fidelidades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UsuarioId = table.Column<int>(type: "INTEGER", nullable: false),
                    PontosAcumulados = table.Column<int>(type: "INTEGER", nullable: false),
                    PontosUtilizados = table.Column<int>(type: "INTEGER", nullable: false),
                    SaldoPontos = table.Column<int>(type: "INTEGER", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fidelidades", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Fidelidades_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LogsAuditoria",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UsuarioId = table.Column<int>(type: "INTEGER", nullable: false),
                    Acao = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Entidade = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    EntidadeId = table.Column<int>(type: "INTEGER", nullable: false),
                    DetalhesJson = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LogsAuditoria", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LogsAuditoria_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Pedidos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UsuarioId = table.Column<int>(type: "INTEGER", nullable: false),
                    UnidadeId = table.Column<int>(type: "INTEGER", nullable: false),
                    CanalPedido = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    FormaPagamento = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Total = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "TEXT", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pedidos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pedidos_Unidades_UnidadeId",
                        column: x => x.UnidadeId,
                        principalTable: "Unidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Pedidos_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HistoricosFidelidade",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FidelidadeId = table.Column<int>(type: "INTEGER", nullable: false),
                    Pontos = table.Column<int>(type: "INTEGER", nullable: false),
                    Tipo = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Descricao = table.Column<string>(type: "TEXT", maxLength: 250, nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistoricosFidelidade", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistoricosFidelidade_Fidelidades_FidelidadeId",
                        column: x => x.FidelidadeId,
                        principalTable: "Fidelidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItensPedido",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PedidoId = table.Column<int>(type: "INTEGER", nullable: false),
                    ProdutoId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantidade = table.Column<int>(type: "INTEGER", nullable: false),
                    PrecoUnitario = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Subtotal = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItensPedido", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItensPedido_Pedidos_PedidoId",
                        column: x => x.PedidoId,
                        principalTable: "Pedidos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItensPedido_Produtos_ProdutoId",
                        column: x => x.ProdutoId,
                        principalTable: "Produtos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Pagamentos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PedidoId = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Valor = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    TransacaoExternaId = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Mensagem = table.Column<string>(type: "TEXT", maxLength: 250, nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pagamentos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pagamentos_Pedidos_PedidoId",
                        column: x => x.PedidoId,
                        principalTable: "Pedidos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Produtos",
                columns: new[] { "Id", "Ativo", "Categoria", "CriadoEm", "Descricao", "Nome", "Preco" },
                values: new object[,]
                {
                    { 1, true, "Comida", new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), "Acarajé baiano tradicional recheado com vatapá, caruru e camarão", "Acarajé", 15.90m },
                    { 2, true, "Comida", new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), "Tapioca com manteiga de garrafa e carne seca acebolada com coalho", "Tapioca de Carne Seca", 12.50m },
                    { 3, true, "Comida", new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), "Baião de dois tradicional com arroz, feijão de corda, queijo coalho e carne de sol", "Baião de Dois", 22.00m },
                    { 4, true, "Comida", new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), "Caldo afrodisíaco de sururu feito com leite de coco e azeite de dendê", "Caldo de Sururu", 18.50m },
                    { 5, true, "Sobremesa", new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), "Sobremesa de banana frita com queijo de coalho assado, açúcar e canela", "Cartola", 14.00m },
                    { 6, true, "Sobremesa", new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), "Fatia fina de bolo de rolo pernambucano tradicional recheado com goiabada", "Bolo de Rolo", 9.90m },
                    { 7, true, "Bebida", new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), "Suco natural de cajá gelado", "Suco de Cajá", 8.00m },
                    { 8, true, "Bebida", new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), "Copo de água de coco natural super gelado", "Água de Coco", 6.00m }
                });

            migrationBuilder.InsertData(
                table: "Unidades",
                columns: new[] { "Id", "Ativa", "Cidade", "CriadoEm", "Endereco", "Estado", "Nome" },
                values: new object[,]
                {
                    { 1, true, "Recife", new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), "Av. Boa Viagem, 1000", "PE", "Matriz Recife-PE" },
                    { 2, true, "Fortaleza", new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), "Av. Beira Mar, 500", "CE", "Filial Fortaleza-CE" },
                    { 3, true, "Salvador", new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), "Rua do Carmo, 12", "BA", "Filial Salvador-BA" }
                });

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "AtualizadoEm", "ConsentimentoLgpd", "CriadoEm", "DataConsentimento", "Email", "Nome", "Perfil", "SenhaHash" },
                values: new object[,]
                {
                    { 1, null, true, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), "admin@raizes.com", "Admin Raízes", "ADMIN", "$2a$11$KrmwClxdcSN4rOpEFtFYBO0gcvXFMQTDzD4eUMUhz4cmsfrrVZwY6" },
                    { 2, null, true, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), "gerente@raizes.com", "Gerente Raízes", "GERENTE", "$2a$11$f2hoe8YEmJhhtmehHwZGz.4K7iGr.iQJaLoeRQ7bC0I7WjbXlimXy" },
                    { 3, null, true, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), "atendente@raizes.com", "Atendente Raízes", "ATENDENTE", "$2a$11$.cOle2V.UQojH1FaUkO.4.5SOA.7NSD.8wHx8kD3YqBwnW6OjHntu" },
                    { 4, null, true, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), "cozinha@raizes.com", "Cozinheiro Raízes", "COZINHA", "$2a$11$AVUKZTSCd8eYjOTNZ0zZteUKCaFtdOcXijEr/MotpP79aGAhwKyPS" },
                    { 5, null, true, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), "cliente@raizes.com", "Maria Cliente", "CLIENTE", "$2a$11$4uk0TOCzeBoRfg0b/ub3eOb/lQUEnor3pXwP67DPmvWnMhWVZ3zoG" }
                });

            migrationBuilder.InsertData(
                table: "Estoques",
                columns: new[] { "Id", "AtualizadoEm", "ProdutoId", "Quantidade", "UnidadeId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 1, 50, 1 },
                    { 2, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 2, 50, 1 },
                    { 3, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 3, 50, 1 },
                    { 4, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 4, 50, 1 },
                    { 5, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 5, 50, 1 },
                    { 6, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 6, 50, 1 },
                    { 7, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 7, 50, 1 },
                    { 8, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 8, 50, 1 },
                    { 9, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 1, 50, 2 },
                    { 10, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 2, 50, 2 },
                    { 11, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 3, 50, 2 },
                    { 12, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 4, 50, 2 },
                    { 13, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 5, 50, 2 },
                    { 14, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 6, 50, 2 },
                    { 15, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 7, 50, 2 },
                    { 16, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 8, 50, 2 },
                    { 17, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 1, 50, 3 },
                    { 18, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 2, 50, 3 },
                    { 19, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 3, 50, 3 },
                    { 20, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 4, 50, 3 },
                    { 21, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 5, 50, 3 },
                    { 22, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 6, 50, 3 },
                    { 23, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 7, 50, 3 },
                    { 24, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 8, 50, 3 }
                });

            migrationBuilder.InsertData(
                table: "Fidelidades",
                columns: new[] { "Id", "AtualizadoEm", "PontosAcumulados", "PontosUtilizados", "SaldoPontos", "UsuarioId" },
                values: new object[] { 1, new DateTime(2026, 6, 22, 22, 0, 0, 0, DateTimeKind.Utc), 0, 0, 0, 5 });

            migrationBuilder.CreateIndex(
                name: "IX_Estoques_ProdutoId",
                table: "Estoques",
                column: "ProdutoId");

            migrationBuilder.CreateIndex(
                name: "IX_Estoques_UnidadeId_ProdutoId",
                table: "Estoques",
                columns: new[] { "UnidadeId", "ProdutoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Fidelidades_UsuarioId",
                table: "Fidelidades",
                column: "UsuarioId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HistoricosFidelidade_FidelidadeId",
                table: "HistoricosFidelidade",
                column: "FidelidadeId");

            migrationBuilder.CreateIndex(
                name: "IX_ItensPedido_PedidoId",
                table: "ItensPedido",
                column: "PedidoId");

            migrationBuilder.CreateIndex(
                name: "IX_ItensPedido_ProdutoId",
                table: "ItensPedido",
                column: "ProdutoId");

            migrationBuilder.CreateIndex(
                name: "IX_LogsAuditoria_UsuarioId",
                table: "LogsAuditoria",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Pagamentos_PedidoId",
                table: "Pagamentos",
                column: "PedidoId");

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_UnidadeId",
                table: "Pedidos",
                column: "UnidadeId");

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_UsuarioId",
                table: "Pedidos",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Email",
                table: "Usuarios",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Estoques");

            migrationBuilder.DropTable(
                name: "HistoricosFidelidade");

            migrationBuilder.DropTable(
                name: "ItensPedido");

            migrationBuilder.DropTable(
                name: "LogsAuditoria");

            migrationBuilder.DropTable(
                name: "Pagamentos");

            migrationBuilder.DropTable(
                name: "Fidelidades");

            migrationBuilder.DropTable(
                name: "Produtos");

            migrationBuilder.DropTable(
                name: "Pedidos");

            migrationBuilder.DropTable(
                name: "Unidades");

            migrationBuilder.DropTable(
                name: "Usuarios");
        }
    }
}
