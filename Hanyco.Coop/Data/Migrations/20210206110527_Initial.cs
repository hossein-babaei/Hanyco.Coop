using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Hanyco.Coop.Data.Migrations
{
    public partial class Initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.RenameTable(
                name: "AspNetUserTokens",
                newName: "AspNetUserTokens",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "AspNetUsers",
                newName: "AspNetUsers",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "AspNetUserRoles",
                newName: "AspNetUserRoles",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "AspNetUserLogins",
                newName: "AspNetUserLogins",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "AspNetUserClaims",
                newName: "AspNetUserClaims",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "AspNetRoles",
                newName: "AspNetRoles",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "AspNetRoleClaims",
                newName: "AspNetRoleClaims",
                newSchema: "dbo");

            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                schema: "dbo",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Firstname",
                schema: "dbo",
                table: "AspNetUsers",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Lastname",
                schema: "dbo",
                table: "AspNetUsers",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RegisterDate",
                schema: "dbo",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ApplicantInfo",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NantionalCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Firstname = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Lastname = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Fathername = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Gender = table.Column<bool>(type: "bit", nullable: false),
                    Birth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BithLocation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IdentitySerialNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Nationality = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Religion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MaritalStatus = table.Column<bool>(type: "bit", nullable: false),
                    Phonenumber = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    TelNumber = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    MilitaryServiceStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    ExemptionType = table.Column<byte>(type: "tinyint", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KnowledgeOfTheOrganization = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PossibilityOfPermanentWork = table.Column<bool>(type: "bit", nullable: false),
                    MissionPreparation = table.Column<bool>(type: "bit", nullable: false),
                    SpecialDisease = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PossibilityOfGuarantee = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HistoryOfMembershipInScientificCenters = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DrivingLicense = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DetentionHistory = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgoMembershipHistory = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestedSalary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FamiliarPeopleNames = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicantInfo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplicantInfo_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "dbo",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EducationInfo",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EducationLevel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FieldOfStudy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AcademicOrientation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AverageScore = table.Column<double>(type: "float", nullable: false),
                    FormId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EducationInfo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EducationInfo_ApplicantInfo_FormId",
                        column: x => x.FormId,
                        principalSchema: "dbo",
                        principalTable: "ApplicantInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FamilyInformation",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Firstname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Lastname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Relationship = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Education = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Job = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    FormId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FamilyInformation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FamilyInformation_ApplicantInfo_FormId",
                        column: x => x.FormId,
                        principalSchema: "dbo",
                        principalTable: "ApplicantInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LanguageSkill",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LanguageName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ReadingSkill = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    WritingSkill = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SpeakingSkill = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StudyLocation = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    FormId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LanguageSkill", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LanguageSkill_ApplicantInfo_FormId",
                        column: x => x.FormId,
                        principalSchema: "dbo",
                        principalTable: "ApplicantInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Skills",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SkillName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    SkillLevel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StudyLocation = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    FormId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skills", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Skills_ApplicantInfo_FormId",
                        column: x => x.FormId,
                        principalSchema: "dbo",
                        principalTable: "ApplicantInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkExperience",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    OrganizationalPosition = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Salary = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DurationOfEmployment = table.Column<int>(type: "int", nullable: false),
                    TerminationReasons = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Tel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FormId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkExperience", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkExperience_ApplicantInfo_FormId",
                        column: x => x.FormId,
                        principalSchema: "dbo",
                        principalTable: "ApplicantInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantInfo_UserId",
                schema: "dbo",
                table: "ApplicantInfo",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EducationInfo_FormId",
                schema: "dbo",
                table: "EducationInfo",
                column: "FormId");

            migrationBuilder.CreateIndex(
                name: "IX_FamilyInformation_FormId",
                schema: "dbo",
                table: "FamilyInformation",
                column: "FormId");

            migrationBuilder.CreateIndex(
                name: "IX_LanguageSkill_FormId",
                schema: "dbo",
                table: "LanguageSkill",
                column: "FormId");

            migrationBuilder.CreateIndex(
                name: "IX_Skills_FormId",
                schema: "dbo",
                table: "Skills",
                column: "FormId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkExperience_FormId",
                schema: "dbo",
                table: "WorkExperience",
                column: "FormId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EducationInfo",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "FamilyInformation",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "LanguageSkill",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Skills",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "WorkExperience",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ApplicantInfo",
                schema: "dbo");

            migrationBuilder.DropColumn(
                name: "Discriminator",
                schema: "dbo",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Firstname",
                schema: "dbo",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Lastname",
                schema: "dbo",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "RegisterDate",
                schema: "dbo",
                table: "AspNetUsers");

            migrationBuilder.RenameTable(
                name: "AspNetUserTokens",
                schema: "dbo",
                newName: "AspNetUserTokens");

            migrationBuilder.RenameTable(
                name: "AspNetUsers",
                schema: "dbo",
                newName: "AspNetUsers");

            migrationBuilder.RenameTable(
                name: "AspNetUserRoles",
                schema: "dbo",
                newName: "AspNetUserRoles");

            migrationBuilder.RenameTable(
                name: "AspNetUserLogins",
                schema: "dbo",
                newName: "AspNetUserLogins");

            migrationBuilder.RenameTable(
                name: "AspNetUserClaims",
                schema: "dbo",
                newName: "AspNetUserClaims");

            migrationBuilder.RenameTable(
                name: "AspNetRoles",
                schema: "dbo",
                newName: "AspNetRoles");

            migrationBuilder.RenameTable(
                name: "AspNetRoleClaims",
                schema: "dbo",
                newName: "AspNetRoleClaims");
        }
    }
}
