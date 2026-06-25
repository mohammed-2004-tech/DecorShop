using Microsoft.EntityFrameworkCore.Migrations;

namespace DecorShop.Migrations
{
    public partial class AddPhotoAlbumSubtitleToTitlesTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SubTitle",
                table: "PhotoAlbum");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SubTitle",
                table: "PhotoAlbum",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
