using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NovaStore.DataAccess.Migrations
{
    public partial class AddCustomerFavorites : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_StoreAccountId",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "StoreAccountId",
                table: "AspNetUsers",
                newName: "LegacyCustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_LegacyCustomerId",
                table: "AspNetUsers",
                column: "LegacyCustomerId",
                unique: true,
                filter: "[LegacyCustomerId] IS NOT NULL");

            migrationBuilder.AddColumn<string>(
                name: "FavoriteProductIdsData",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FavoriteProductIdsData",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_LegacyCustomerId",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "LegacyCustomerId",
                table: "AspNetUsers",
                newName: "StoreAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_StoreAccountId",
                table: "AspNetUsers",
                column: "StoreAccountId",
                unique: true,
                filter: "[StoreAccountId] IS NOT NULL");
        }
    }
}
