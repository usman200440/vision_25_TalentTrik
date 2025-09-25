using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vision_2025__GigHire_.Migrations
{
    public partial class mig3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_registers_roles_rolesId",
                table: "registers");

            migrationBuilder.DropIndex(
                name: "IX_registers_rolesId",
                table: "registers");

            migrationBuilder.DropColumn(
                name: "rolesId",
                table: "registers");

            migrationBuilder.CreateIndex(
                name: "IX_registers_role_id",
                table: "registers",
                column: "role_id");

            migrationBuilder.AddForeignKey(
                name: "FK_registers_roles_role_id",
                table: "registers",
                column: "role_id",
                principalTable: "roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_registers_roles_role_id",
                table: "registers");

            migrationBuilder.DropIndex(
                name: "IX_registers_role_id",
                table: "registers");

            migrationBuilder.AddColumn<int>(
                name: "rolesId",
                table: "registers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_registers_rolesId",
                table: "registers",
                column: "rolesId");

            migrationBuilder.AddForeignKey(
                name: "FK_registers_roles_rolesId",
                table: "registers",
                column: "rolesId",
                principalTable: "roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
