using Microsoft.EntityFrameworkCore.Migrations;

namespace Hanyco.Coop.Data.Migrations
{
    public partial class ApplicantStatusTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ApplicantStatusId",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ApplicantStatus",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    IsSystemic = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicantStatus", x => x.Id);
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "ApplicantStatus",
                columns: new[] { "Id", "IsSystemic", "Title" },
                values: new object[] { 1, true, "استخدام نشده" });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "ApplicantStatus",
                columns: new[] { "Id", "IsSystemic", "Title" },
                values: new object[] { 2, true, "آرشیو" });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "ApplicantStatus",
                columns: new[] { "Id", "IsSystemic", "Title" },
                values: new object[] { 3, true, "استخدام شده" });

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantInfo_ApplicantStatusId",
                schema: "dbo",
                table: "ApplicantInfo",
                column: "ApplicantStatusId");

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

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicantInfo_ApplicantStatus_ApplicantStatusId",
                schema: "dbo",
                table: "ApplicantInfo");

            migrationBuilder.DropTable(
                name: "ApplicantStatus",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_ApplicantInfo_ApplicantStatusId",
                schema: "dbo",
                table: "ApplicantInfo");

            migrationBuilder.DropColumn(
                name: "ApplicantStatusId",
                schema: "dbo",
                table: "ApplicantInfo");
        }
    }
}
