using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Task_11_Web_api.Migrations
{
    /// <inheritdoc />
    public partial class AddWalletIdToTransactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "WalletId",
                table: "TRANSACTIONS",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "UserWallets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserAccountId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserWallets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserWallets_UserAccounts_UserAccountId",
                        column: x => x.UserAccountId,
                        principalTable: "UserAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TRANSACTIONS_WalletId",
                table: "TRANSACTIONS",
                column: "WalletId");

            migrationBuilder.CreateIndex(
                name: "IX_UserWallets_UserAccountId",
                table: "UserWallets",
                column: "UserAccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_TRANSACTIONS_UserWallets_WalletId",
                table: "TRANSACTIONS",
                column: "WalletId",
                principalTable: "UserWallets",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TRANSACTIONS_UserWallets_WalletId",
                table: "TRANSACTIONS");

            migrationBuilder.DropTable(
                name: "UserWallets");

            migrationBuilder.DropIndex(
                name: "IX_TRANSACTIONS_WalletId",
                table: "TRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "WalletId",
                table: "TRANSACTIONS");
        }
    }
}
