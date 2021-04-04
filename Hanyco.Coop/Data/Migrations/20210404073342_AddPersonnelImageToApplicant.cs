using Microsoft.EntityFrameworkCore.Migrations;

namespace Hanyco.Coop.Data.Migrations
{
    public partial class AddPersonnelImageToApplicant : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PersonnelImage",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PersonnelImage",
                schema: "dbo",
                table: "ApplicantInfo");
        }
    }
}
