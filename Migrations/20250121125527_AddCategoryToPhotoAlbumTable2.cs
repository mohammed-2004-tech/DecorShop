using Microsoft.EntityFrameworkCore.Migrations;

namespace DecorShop.Migrations
{
    public partial class AddCategoryToPhotoAlbumTable2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "PhotoAlbum");

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "PhotoAlbum",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_PhotoAlbum_CategoryId",
                table: "PhotoAlbum",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_PhotoAlbum_Category_CategoryId",
                table: "PhotoAlbum",
                column: "CategoryId",
                principalTable: "Category",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PhotoAlbum_Category_CategoryId",
                table: "PhotoAlbum");

            migrationBuilder.DropIndex(
                name: "IX_PhotoAlbum_CategoryId",
                table: "PhotoAlbum");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "PhotoAlbum");

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "PhotoAlbum",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
