using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Task_11_Web_api.Migrations
{
    /// <inheritdoc />
    public partial class AddExpenseForeignKeyToTransaction2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ExpenseId",
                table: "TRANSACTIONS",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TRANSACTIONS_ExpenseId",
                table: "TRANSACTIONS",
                column: "ExpenseId");

            migrationBuilder.AddForeignKey(
                name: "FK_TRANSACTIONS_Expenses_ExpenseId",
                table: "TRANSACTIONS",
                column: "ExpenseId",
                principalTable: "Expenses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TRANSACTIONS_Expenses_ExpenseId",
                table: "TRANSACTIONS");

            migrationBuilder.DropIndex(
                name: "IX_TRANSACTIONS_ExpenseId",
                table: "TRANSACTIONS");

            migrationBuilder.DropColumn(
                name: "ExpenseId",
                table: "TRANSACTIONS");
        }
    }
}
