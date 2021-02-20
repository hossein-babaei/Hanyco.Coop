using Microsoft.EntityFrameworkCore.Migrations;

namespace Hanyco.Coop.Data.Migrations
{
    public partial class Update2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AcademicOrientation",
                schema: "dbo",
                table: "EducationInfo");

            migrationBuilder.DropColumn(
                name: "FieldOfStudy",
                schema: "dbo",
                table: "EducationInfo");

            migrationBuilder.DropColumn(
                name: "StateName",
                schema: "dbo",
                table: "City");

            migrationBuilder.DropColumn(
                name: "BirthLocation",
                schema: "dbo",
                table: "ApplicantInfo");

            migrationBuilder.DropColumn(
                name: "FieldOfStudyName",
                schema: "dbo",
                table: "AcademicOrientation");

            migrationBuilder.AddColumn<int>(
                name: "AcademicOrientationId",
                schema: "dbo",
                table: "EducationInfo",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FieldOfStudyId",
                schema: "dbo",
                table: "EducationInfo",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "MilitaryServiceStatus",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.AlterColumn<string>(
                name: "MaritalStatus",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "nvarchar(7)",
                maxLength: 7,
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "Gender",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<int>(
                name: "BirthLocationId",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BirthStateId",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CityId",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StateId",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_EducationInfo_AcademicOrientationId",
                schema: "dbo",
                table: "EducationInfo",
                column: "AcademicOrientationId");

            migrationBuilder.CreateIndex(
                name: "IX_EducationInfo_FieldOfStudyId",
                schema: "dbo",
                table: "EducationInfo",
                column: "FieldOfStudyId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantInfo_BirthLocationId",
                schema: "dbo",
                table: "ApplicantInfo",
                column: "BirthLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantInfo_CityId",
                schema: "dbo",
                table: "ApplicantInfo",
                column: "CityId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicantInfo_City_BirthLocationId",
                schema: "dbo",
                table: "ApplicantInfo",
                column: "BirthLocationId",
                principalSchema: "dbo",
                principalTable: "City",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicantInfo_City_CityId",
                schema: "dbo",
                table: "ApplicantInfo",
                column: "CityId",
                principalSchema: "dbo",
                principalTable: "City",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EducationInfo_AcademicOrientation_AcademicOrientationId",
                schema: "dbo",
                table: "EducationInfo",
                column: "AcademicOrientationId",
                principalSchema: "dbo",
                principalTable: "AcademicOrientation",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EducationInfo_FieldOfStudy_FieldOfStudyId",
                schema: "dbo",
                table: "EducationInfo",
                column: "FieldOfStudyId",
                principalSchema: "dbo",
                principalTable: "FieldOfStudy",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicantInfo_City_BirthLocationId",
                schema: "dbo",
                table: "ApplicantInfo");

            migrationBuilder.DropForeignKey(
                name: "FK_ApplicantInfo_City_CityId",
                schema: "dbo",
                table: "ApplicantInfo");

            migrationBuilder.DropForeignKey(
                name: "FK_EducationInfo_AcademicOrientation_AcademicOrientationId",
                schema: "dbo",
                table: "EducationInfo");

            migrationBuilder.DropForeignKey(
                name: "FK_EducationInfo_FieldOfStudy_FieldOfStudyId",
                schema: "dbo",
                table: "EducationInfo");

            migrationBuilder.DropIndex(
                name: "IX_EducationInfo_AcademicOrientationId",
                schema: "dbo",
                table: "EducationInfo");

            migrationBuilder.DropIndex(
                name: "IX_EducationInfo_FieldOfStudyId",
                schema: "dbo",
                table: "EducationInfo");

            migrationBuilder.DropIndex(
                name: "IX_ApplicantInfo_BirthLocationId",
                schema: "dbo",
                table: "ApplicantInfo");

            migrationBuilder.DropIndex(
                name: "IX_ApplicantInfo_CityId",
                schema: "dbo",
                table: "ApplicantInfo");

            migrationBuilder.DropColumn(
                name: "AcademicOrientationId",
                schema: "dbo",
                table: "EducationInfo");

            migrationBuilder.DropColumn(
                name: "FieldOfStudyId",
                schema: "dbo",
                table: "EducationInfo");

            migrationBuilder.DropColumn(
                name: "BirthLocationId",
                schema: "dbo",
                table: "ApplicantInfo");

            migrationBuilder.DropColumn(
                name: "BirthStateId",
                schema: "dbo",
                table: "ApplicantInfo");

            migrationBuilder.DropColumn(
                name: "CityId",
                schema: "dbo",
                table: "ApplicantInfo");

            migrationBuilder.DropColumn(
                name: "StateId",
                schema: "dbo",
                table: "ApplicantInfo");

            migrationBuilder.AddColumn<string>(
                name: "AcademicOrientation",
                schema: "dbo",
                table: "EducationInfo",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FieldOfStudy",
                schema: "dbo",
                table: "EducationInfo",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StateName",
                schema: "dbo",
                table: "City",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<byte>(
                name: "MilitaryServiceStatus",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "tinyint",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15);

            migrationBuilder.AlterColumn<bool>(
                name: "MaritalStatus",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "bit",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(7)",
                oldMaxLength: 7);

            migrationBuilder.AlterColumn<bool>(
                name: "Gender",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(5)",
                oldMaxLength: 5,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BirthLocation",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FieldOfStudyName",
                schema: "dbo",
                table: "AcademicOrientation",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");
        }
    }
}
