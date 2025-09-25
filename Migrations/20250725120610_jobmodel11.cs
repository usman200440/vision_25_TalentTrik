using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vision_2025__GigHire_.Migrations
{
    public partial class jobmodel11 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CoverLetter",
                table: "job_Applicants");

            migrationBuilder.AddColumn<string>(
                name: "Linkedin_Link",
                table: "job_Applicants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Portfolio_Link",
                table: "job_Applicants",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Linkedin_Link",
                table: "job_Applicants");

            migrationBuilder.DropColumn(
                name: "Portfolio_Link",
                table: "job_Applicants");

            migrationBuilder.AddColumn<string>(
                name: "CoverLetter",
                table: "job_Applicants",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
