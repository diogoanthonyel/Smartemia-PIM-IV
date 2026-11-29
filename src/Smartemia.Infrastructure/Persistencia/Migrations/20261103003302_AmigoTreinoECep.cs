using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Smartemia.Infrastructure.Persistencia.Migrations
{
    public partial class AmigoTreinoECep : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "PermiteAmigoTreino",
                table: "Planos",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Bairro",
                table: "Academias",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Cep",
                table: "Academias",
                type: "nvarchar(8)",
                maxLength: 8,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Logradouro",
                table: "Academias",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PermiteAmigoTreino",
                table: "Planos");

            migrationBuilder.DropColumn(
                name: "Bairro",
                table: "Academias");

            migrationBuilder.DropColumn(
                name: "Cep",
                table: "Academias");

            migrationBuilder.DropColumn(
                name: "Logradouro",
                table: "Academias");
        }
    }
}
