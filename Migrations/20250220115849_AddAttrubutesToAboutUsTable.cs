using Microsoft.EntityFrameworkCore.Migrations;

namespace DecorShop.Migrations
{
    public partial class AddAttrubutesToAboutUsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AboutMeSubTitle",
                table: "AboutUs",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DateOfBirth",
                table: "AboutUs",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Education",
                table: "AboutUs",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Hobby",
                table: "AboutUs",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameOnThePic",
                table: "AboutUs",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShortDescriptionOnThePic",
                table: "AboutUs",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Specialization",
                table: "AboutUs",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AboutMeSubTitle",
                table: "AboutUs");

            migrationBuilder.DropColumn(
                name: "DateOfBirth",
                table: "AboutUs");

            migrationBuilder.DropColumn(
                name: "Education",
                table: "AboutUs");

            migrationBuilder.DropColumn(
                name: "Hobby",
                table: "AboutUs");

            migrationBuilder.DropColumn(
                name: "NameOnThePic",
                table: "AboutUs");

            migrationBuilder.DropColumn(
                name: "ShortDescriptionOnThePic",
                table: "AboutUs");

            migrationBuilder.DropColumn(
                name: "Specialization",
                table: "AboutUs");
        }
    }
}
