using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Banco_Aula.API.Migrations
{
    /// <inheritdoc />
    public partial class AtualizacaoModelos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contas_Clientes_ClienteId",
                table: "Contas");

            migrationBuilder.DropForeignKey(
                name: "FK_Emprestimos_Clientes_ClienteId",
                table: "Emprestimos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Clientes",
                table: "Clientes");

            migrationBuilder.RenameTable(
                name: "Clientes",
                newName: "clientes");

            migrationBuilder.RenameColumn(
                name: "Parcelas",
                table: "Emprestimos",
                newName: "prazo");

            migrationBuilder.RenameColumn(
                name: "Data",
                table: "Emprestimos",
                newName: "datavencimento");

            migrationBuilder.AlterColumn<decimal>(
                name: "Valor",
                table: "Emprestimos",
                type: "decimal(12,2)",
                precision: 12,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Emprestimos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "TaxaJuros",
                table: "Emprestimos",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "datasolicitacao",
                table: "Emprestimos",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddPrimaryKey(
                name: "PK_clientes",
                table: "clientes",
                column: "ClienteId");

            migrationBuilder.InsertData(
                table: "Agencias",
                columns: new[] { "Id", "Nome", "cidade" },
                values: new object[,]
                {
                    { 1, " Centro", "Campo Grande" },
                    { 2, "Moreninha", "Campo Grande" }
                });

            migrationBuilder.InsertData(
                table: "clientes",
                columns: new[] { "ClienteId", "Cidade", "Cpf", "Email", "Nome" },
                values: new object[,]
                {
                    { 1, "Campo Grande", "11111111111", "", "João Silva" },
                    { 2, "Moreninha", "222222222222", "", "Maria Oliveira" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Contas_clientes_ClienteId",
                table: "Contas",
                column: "ClienteId",
                principalTable: "clientes",
                principalColumn: "ClienteId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Emprestimos_clientes_ClienteId",
                table: "Emprestimos",
                column: "ClienteId",
                principalTable: "clientes",
                principalColumn: "ClienteId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contas_clientes_ClienteId",
                table: "Contas");

            migrationBuilder.DropForeignKey(
                name: "FK_Emprestimos_clientes_ClienteId",
                table: "Emprestimos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_clientes",
                table: "clientes");

            migrationBuilder.DeleteData(
                table: "Agencias",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Agencias",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "clientes",
                keyColumn: "ClienteId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "clientes",
                keyColumn: "ClienteId",
                keyValue: 2);

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Emprestimos");

            migrationBuilder.DropColumn(
                name: "TaxaJuros",
                table: "Emprestimos");

            migrationBuilder.DropColumn(
                name: "datasolicitacao",
                table: "Emprestimos");

            migrationBuilder.RenameTable(
                name: "clientes",
                newName: "Clientes");

            migrationBuilder.RenameColumn(
                name: "prazo",
                table: "Emprestimos",
                newName: "Parcelas");

            migrationBuilder.RenameColumn(
                name: "datavencimento",
                table: "Emprestimos",
                newName: "Data");

            migrationBuilder.AlterColumn<decimal>(
                name: "Valor",
                table: "Emprestimos",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(12,2)",
                oldPrecision: 12,
                oldScale: 2);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Clientes",
                table: "Clientes",
                column: "ClienteId");

            migrationBuilder.AddForeignKey(
                name: "FK_Contas_Clientes_ClienteId",
                table: "Contas",
                column: "ClienteId",
                principalTable: "Clientes",
                principalColumn: "ClienteId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Emprestimos_Clientes_ClienteId",
                table: "Emprestimos",
                column: "ClienteId",
                principalTable: "Clientes",
                principalColumn: "ClienteId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
