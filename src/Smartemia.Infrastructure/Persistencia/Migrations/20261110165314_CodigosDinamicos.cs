using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Smartemia.Infrastructure.Persistencia.Migrations
{
    public partial class CodigosDinamicos : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CodigosUsados",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AlunoId = table.Column<int>(type: "int", nullable: false),
                    Janela = table.Column<long>(type: "bigint", nullable: false),
                    ComAmigo = table.Column<bool>(type: "bit", nullable: false),
                    UsadoEm = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CodigosUsados", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CodigosUsados_Alunos_AlunoId",
                        column: x => x.AlunoId,
                        principalTable: "Alunos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CodigosUsados_AlunoId_Janela_ComAmigo",
                table: "CodigosUsados",
                columns: new[] { "AlunoId", "Janela", "ComAmigo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CodigosUsados_UsadoEm",
                table: "CodigosUsados",
                column: "UsadoEm");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CodigosUsados");
        }
    }
}
