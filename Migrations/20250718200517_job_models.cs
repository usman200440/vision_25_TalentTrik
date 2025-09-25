using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vision_2025__GigHire_.Migrations
{
    public partial class job_models : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "job_Profiles",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FieldName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Contact = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Website_Link = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompanyLogo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    User_Id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_job_Profiles", x => x.id);
                    table.ForeignKey(
                        name: "FK_job_Profiles_registers_User_Id",
                        column: x => x.User_Id,
                        principalTable: "registers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict); // 🛠️ Fixed here
                });

            migrationBuilder.CreateTable(
                name: "job_Posts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JobType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PostedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Contact = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Company_Id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_job_Posts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_job_Posts_job_Profiles_Company_Id",
                        column: x => x.Company_Id,
                        principalTable: "job_Profiles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "job_Applicants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JobPosting_Id = table.Column<int>(type: "int", nullable: false),
                    Candidate_Id = table.Column<int>(type: "int", nullable: false),
                    Applied_On = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ResumePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CoverLetter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Shortlist = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_job_Applicants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_job_Applicants_job_Posts_JobPosting_Id",
                        column: x => x.JobPosting_Id,
                        principalTable: "job_Posts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_job_Applicants_registers_Candidate_Id",
                        column: x => x.Candidate_Id,
                        principalTable: "registers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict); // 🛠️ Fixed here
                });

            migrationBuilder.CreateIndex(
                name: "IX_job_Applicants_Candidate_Id",
                table: "job_Applicants",
                column: "Candidate_Id");

            migrationBuilder.CreateIndex(
                name: "IX_job_Applicants_JobPosting_Id",
                table: "job_Applicants",
                column: "JobPosting_Id");

            migrationBuilder.CreateIndex(
                name: "IX_job_Posts_Company_Id",
                table: "job_Posts",
                column: "Company_Id");

            migrationBuilder.CreateIndex(
                name: "IX_job_Profiles_User_Id",
                table: "job_Profiles",
                column: "User_Id",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "job_Applicants");
            migrationBuilder.DropTable(name: "job_Posts");
            migrationBuilder.DropTable(name: "job_Profiles");
        }
    }
}
