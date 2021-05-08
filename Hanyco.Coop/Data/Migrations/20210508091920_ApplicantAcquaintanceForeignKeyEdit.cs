using Microsoft.EntityFrameworkCore.Migrations;

namespace Hanyco.Coop.Data.Migrations
{
    public partial class ApplicantAcquaintanceForeignKeyEdit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Acquaintance_ApplicantInfo_ApplicantInfoId",
                schema: "dbo",
                table: "Acquaintance");

            migrationBuilder.DropIndex(
                name: "IX_Acquaintance_ApplicantInfoId",
                schema: "dbo",
                table: "Acquaintance");

            migrationBuilder.DropColumn(
                name: "ApplicantInfoId",
                schema: "dbo",
                table: "Acquaintance");

            migrationBuilder.CreateIndex(
                name: "IX_Acquaintance_ApplicantId",
                schema: "dbo",
                table: "Acquaintance",
                column: "ApplicantId");

            migrationBuilder.AddForeignKey(
                name: "FK_Acquaintance_ApplicantInfo_ApplicantId",
                schema: "dbo",
                table: "Acquaintance",
                column: "ApplicantId",
                principalSchema: "dbo",
                principalTable: "ApplicantInfo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Acquaintance_ApplicantInfo_ApplicantId",
                schema: "dbo",
                table: "Acquaintance");

            migrationBuilder.DropIndex(
                name: "IX_Acquaintance_ApplicantId",
                schema: "dbo",
                table: "Acquaintance");

            migrationBuilder.AddColumn<int>(
                name: "ApplicantInfoId",
                schema: "dbo",
                table: "Acquaintance",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Acquaintance_ApplicantInfoId",
                schema: "dbo",
                table: "Acquaintance",
                column: "ApplicantInfoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Acquaintance_ApplicantInfo_ApplicantInfoId",
                schema: "dbo",
                table: "Acquaintance",
                column: "ApplicantInfoId",
                principalSchema: "dbo",
                principalTable: "ApplicantInfo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
