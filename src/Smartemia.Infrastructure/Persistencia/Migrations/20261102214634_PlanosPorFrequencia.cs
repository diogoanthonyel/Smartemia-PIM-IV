using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Smartemia.Infrastructure.Persistencia.Migrations
{
    public partial class PlanosPorFrequencia : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AcessosPorSemana",
                table: "Planos",
                type: "int",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AcessosPorSemana",
                table: "Planos");
        }
    }
}
