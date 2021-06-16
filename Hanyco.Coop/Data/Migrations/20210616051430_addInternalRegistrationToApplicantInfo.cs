using Microsoft.EntityFrameworkCore.Migrations;

namespace Hanyco.Coop.Data.Migrations
{
    public partial class addInternalRegistrationToApplicantInfo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "InternalRegistration",
                schema: "dbo",
                table: "ApplicantInfo",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InternalRegistration",
                schema: "dbo",
                table: "ApplicantInfo");
        }
    }
}
