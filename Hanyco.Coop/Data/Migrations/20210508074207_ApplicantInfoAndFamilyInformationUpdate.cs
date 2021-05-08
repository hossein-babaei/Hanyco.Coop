using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Hanyco.Coop.Data.Migrations
{
    public partial class ApplicantInfoAndFamilyInformationUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Age",
                schema: "dbo",
                table: "FamilyInformation");

            migrationBuilder.AlterColumn<string>(
                name: "Tel",
                schema: "dbo",
                table: "WorkExperience",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(11)",
                oldMaxLength: 11,
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Birth",
                schema: "dbo",
                table: "FamilyInformation",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                schema: "dbo",
                table: "FamilyInformation",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "District",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Number",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Street",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ZipCode",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Birth",
                schema: "dbo",
                table: "FamilyInformation");

            migrationBuilder.DropColumn(
                name: "Gender",
                schema: "dbo",
                table: "FamilyInformation");

            migrationBuilder.DropColumn(
                name: "District",
                schema: "dbo",
                table: "ApplicantInfo");

            migrationBuilder.DropColumn(
                name: "Number",
                schema: "dbo",
                table: "ApplicantInfo");

            migrationBuilder.DropColumn(
                name: "Street",
                schema: "dbo",
                table: "ApplicantInfo");

            migrationBuilder.DropColumn(
                name: "ZipCode",
                schema: "dbo",
                table: "ApplicantInfo");

            migrationBuilder.AlterColumn<string>(
                name: "Tel",
                schema: "dbo",
                table: "WorkExperience",
                type: "nvarchar(11)",
                maxLength: 11,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Age",
                schema: "dbo",
                table: "FamilyInformation",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
