using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LineaPCP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MaoDeObra : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "funcionarios",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Nome = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Funcao = table.Column<string>(type: "varchar(60)", maxLength: 60, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Ativo = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_funcionarios", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "alocacoes_ordem",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    OrdemProducaoId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    FuncionarioId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    AlocadoEm = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_alocacoes_ordem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_alocacoes_ordem_funcionarios_FuncionarioId",
                        column: x => x.FuncionarioId,
                        principalTable: "funcionarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_alocacoes_ordem_ordens_producao_OrdemProducaoId",
                        column: x => x.OrdemProducaoId,
                        principalTable: "ordens_producao",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_alocacoes_ordem_FuncionarioId",
                table: "alocacoes_ordem",
                column: "FuncionarioId");

            migrationBuilder.CreateIndex(
                name: "IX_alocacoes_ordem_OrdemProducaoId_FuncionarioId",
                table: "alocacoes_ordem",
                columns: new[] { "OrdemProducaoId", "FuncionarioId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_funcionarios_Nome",
                table: "funcionarios",
                column: "Nome");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "alocacoes_ordem");

            migrationBuilder.DropTable(
                name: "funcionarios");
        }
    }
}
