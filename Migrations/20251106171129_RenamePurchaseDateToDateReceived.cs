using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PropertyInventory.Migrations
{
    /// <inheritdoc />
    public partial class RenamePurchaseDateToDateReceived : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PurchaseDate",
                table: "Properties",
                newName: "DateReceived");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DateReceived",
                table: "Properties",
                newName: "PurchaseDate");
        }
    }
}
