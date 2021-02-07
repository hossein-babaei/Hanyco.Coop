using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Hanyco.Coop.Data.Migrations
{
    public partial class Update1 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExemptionType",
                schema: "dbo",
                table: "ApplicantInfo");

            migrationBuilder.RenameColumn(
                name: "NantionalCode",
                schema: "dbo",
                table: "ApplicantInfo",
                newName: "NationalCode");

            migrationBuilder.RenameColumn(
                name: "BithLocation",
                schema: "dbo",
                table: "ApplicantInfo",
                newName: "BirthLocation");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastEdit",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "LastSeen",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastEdit",
                schema: "dbo",
                table: "ApplicantInfo");

            migrationBuilder.DropColumn(
                name: "LastSeen",
                schema: "dbo",
                table: "ApplicantInfo");

            migrationBuilder.RenameColumn(
                name: "NationalCode",
                schema: "dbo",
                table: "ApplicantInfo",
                newName: "NantionalCode");

            migrationBuilder.RenameColumn(
                name: "BirthLocation",
                schema: "dbo",
                table: "ApplicantInfo",
                newName: "BithLocation");

            migrationBuilder.AddColumn<byte>(
                name: "ExemptionType",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);
        }
    }
}
