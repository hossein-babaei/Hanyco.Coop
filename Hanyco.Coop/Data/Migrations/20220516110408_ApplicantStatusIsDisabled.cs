using Microsoft.EntityFrameworkCore.Migrations;

namespace Hanyco.Coop.Data.Migrations
{
    public partial class ApplicantStatusIsDisabled : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDisabled",
                schema: "dbo",
                table: "ApplicantStatus",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDisabled",
                schema: "dbo",
                table: "ApplicantStatus");
        }
    }
}
