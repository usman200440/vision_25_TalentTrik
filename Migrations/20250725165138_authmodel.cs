using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vision_2025__GigHire_.Migrations
{
    public partial class authmodel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "resume",
                table: "registers",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "resume",
                table: "registers");
        }
    }
}
