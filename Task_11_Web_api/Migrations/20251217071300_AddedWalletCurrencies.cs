using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Task_11_Web_api.Migrations
{
    /// <inheritdoc />
    public partial class AddedWalletCurrencies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CurrencyCode",
                table: "UserWallets",
                type: "character varying(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrencyCode",
                table: "UserWallets");
        }
    }
}
