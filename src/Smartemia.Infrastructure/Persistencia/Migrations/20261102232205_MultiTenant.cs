using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Smartemia.Infrastructure.Persistencia.Migrations
{
    public partial class MultiTenant : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RegistrosAcesso_DataHora",
                table: "RegistrosAcesso");

            migrationBuilder.DropIndex(
                name: "IX_Alunos_Cpf",
                table: "Alunos");

            migrationBuilder.AddColumn<int>(
                name: "AcademiaId",
                table: "Usuarios",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AcademiaId",
                table: "RegistrosAcesso",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AcademiaId",
                table: "Planos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AcademiaId",
                table: "Catracas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AcademiaId",
                table: "Alunos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Academias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Cnpj = table.Column<string>(type: "nvarchar(14)", maxLength: 14, nullable: false),
                    Cidade = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Uf = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    EmailContato = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Telefone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CriadaEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AprovadaEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MotivoRejeicao = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Academias", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_AcademiaId",
                table: "Usuarios",
                column: "AcademiaId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrosAcesso_AcademiaId_DataHora",
                table: "RegistrosAcesso",
                columns: new[] { "AcademiaId", "DataHora" });

            migrationBuilder.CreateIndex(
                name: "IX_Planos_AcademiaId",
                table: "Planos",
                column: "AcademiaId");

            migrationBuilder.CreateIndex(
                name: "IX_Catracas_AcademiaId",
                table: "Catracas",
                column: "AcademiaId");

            migrationBuilder.CreateIndex(
                name: "IX_Catracas_ChaveApi",
                table: "Catracas",
                column: "ChaveApi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Alunos_AcademiaId_Cpf",
                table: "Alunos",
                columns: new[] { "AcademiaId", "Cpf" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Academias_Cnpj",
                table: "Academias",
                column: "Cnpj",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Alunos_Academias_AcademiaId",
                table: "Alunos",
                column: "AcademiaId",
                principalTable: "Academias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Catracas_Academias_AcademiaId",
                table: "Catracas",
                column: "AcademiaId",
                principalTable: "Academias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Planos_Academias_AcademiaId",
                table: "Planos",
                column: "AcademiaId",
                principalTable: "Academias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RegistrosAcesso_Academias_AcademiaId",
                table: "RegistrosAcesso",
                column: "AcademiaId",
                principalTable: "Academias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Usuarios_Academias_AcademiaId",
                table: "Usuarios",
                column: "AcademiaId",
                principalTable: "Academias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Alunos_Academias_AcademiaId",
                table: "Alunos");

            migrationBuilder.DropForeignKey(
                name: "FK_Catracas_Academias_AcademiaId",
                table: "Catracas");

            migrationBuilder.DropForeignKey(
                name: "FK_Planos_Academias_AcademiaId",
                table: "Planos");

            migrationBuilder.DropForeignKey(
                name: "FK_RegistrosAcesso_Academias_AcademiaId",
                table: "RegistrosAcesso");

            migrationBuilder.DropForeignKey(
                name: "FK_Usuarios_Academias_AcademiaId",
                table: "Usuarios");

            migrationBuilder.DropTable(
                name: "Academias");

            migrationBuilder.DropIndex(
                name: "IX_Usuarios_AcademiaId",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_RegistrosAcesso_AcademiaId_DataHora",
                table: "RegistrosAcesso");

            migrationBuilder.DropIndex(
                name: "IX_Planos_AcademiaId",
                table: "Planos");

            migrationBuilder.DropIndex(
                name: "IX_Catracas_AcademiaId",
                table: "Catracas");

            migrationBuilder.DropIndex(
                name: "IX_Catracas_ChaveApi",
                table: "Catracas");

            migrationBuilder.DropIndex(
                name: "IX_Alunos_AcademiaId_Cpf",
                table: "Alunos");

            migrationBuilder.DropColumn(
                name: "AcademiaId",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "AcademiaId",
                table: "RegistrosAcesso");

            migrationBuilder.DropColumn(
                name: "AcademiaId",
                table: "Planos");

            migrationBuilder.DropColumn(
                name: "AcademiaId",
                table: "Catracas");

            migrationBuilder.DropColumn(
                name: "AcademiaId",
                table: "Alunos");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrosAcesso_DataHora",
                table: "RegistrosAcesso",
                column: "DataHora");

            migrationBuilder.CreateIndex(
                name: "IX_Alunos_Cpf",
                table: "Alunos",
                column: "Cpf",
                unique: true);
        }
    }
}
