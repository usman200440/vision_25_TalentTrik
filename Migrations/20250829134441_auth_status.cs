using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vision_2025__GigHire_.Migrations
{
    public partial class auth_status : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "registers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "status",
                table: "registers");
        }
    }
}
