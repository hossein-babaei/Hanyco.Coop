using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Hanyco.Coop.Data.Migrations
{
    public partial class ApplicantInfoUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Update ApplicantInfo Set ApplicantStatusId=1 Where ApplicantStatus=0");
            migrationBuilder.Sql(@"Update ApplicantInfo Set ApplicantStatusId=2 Where ApplicantStatus=-1");
            migrationBuilder.Sql(@"Update ApplicantInfo Set ApplicantStatusId=3 Where ApplicantStatus=1");

            migrationBuilder.DropForeignKey(
                name: "FK_ApplicantInfo_ApplicantStatus_ApplicantStatusId",
                schema: "dbo",
                table: "ApplicantInfo");

            migrationBuilder.DropColumn(
                name: "ApplicantStatus",
                schema: "dbo",
                table: "ApplicantInfo");

            migrationBuilder.AlterColumn<int>(
                name: "ApplicantStatusId",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastEditByAdmin",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Note",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicantInfo_ApplicantStatus_ApplicantStatusId",
                schema: "dbo",
                table: "ApplicantInfo",
                column: "ApplicantStatusId",
                principalSchema: "dbo",
                principalTable: "ApplicantStatus",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicantInfo_ApplicantStatus_ApplicantStatusId",
                schema: "dbo",
                table: "ApplicantInfo");

            migrationBuilder.DropColumn(
                name: "LastEditByAdmin",
                schema: "dbo",
                table: "ApplicantInfo");

            migrationBuilder.DropColumn(
                name: "Note",
                schema: "dbo",
                table: "ApplicantInfo");

            migrationBuilder.AddColumn<int>(
                name: "ApplicantStatus",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql(@"Update ApplicantInfo Set ApplicantStatus=0 Where ApplicantStatusId=1");
            migrationBuilder.Sql(@"Update ApplicantInfo Set ApplicantStatus=-1 Where ApplicantStatusId=2");
            migrationBuilder.Sql(@"Update ApplicantInfo Set ApplicantStatus=1 Where ApplicantStatusId=3");

            migrationBuilder.AlterColumn<int>(
                name: "ApplicantStatusId",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicantInfo_ApplicantStatus_ApplicantStatusId",
                schema: "dbo",
                table: "ApplicantInfo",
                column: "ApplicantStatusId",
                principalSchema: "dbo",
                principalTable: "ApplicantStatus",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
