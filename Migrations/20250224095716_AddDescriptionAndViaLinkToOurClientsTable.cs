using Microsoft.EntityFrameworkCore.Migrations;

namespace DecorShop.Migrations
{
    public partial class AddDescriptionAndViaLinkToOurClientsTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "OurClients",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ViaLink",
                table: "OurClients",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "OurClients");

            migrationBuilder.DropColumn(
                name: "ViaLink",
                table: "OurClients");
        }
    }
}
