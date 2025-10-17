using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace bhatti2.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "cid",
                table: "Thoklas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "cid",
                table: "Breads",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Thoklas_cid",
                table: "Thoklas",
                column: "cid");

            migrationBuilder.CreateIndex(
                name: "IX_Breads_cid",
                table: "Breads",
                column: "cid");

            migrationBuilder.AddForeignKey(
                name: "FK_Breads_Customers_cid",
                table: "Breads",
                column: "cid",
                principalTable: "Customers",
                principalColumn: "cid",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Thoklas_Customers_cid",
                table: "Thoklas",
                column: "cid",
                principalTable: "Customers",
                principalColumn: "cid",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Breads_Customers_cid",
                table: "Breads");

            migrationBuilder.DropForeignKey(
                name: "FK_Thoklas_Customers_cid",
                table: "Thoklas");

            migrationBuilder.DropIndex(
                name: "IX_Thoklas_cid",
                table: "Thoklas");

            migrationBuilder.DropIndex(
                name: "IX_Breads_cid",
                table: "Breads");

            migrationBuilder.DropColumn(
                name: "cid",
                table: "Thoklas");

            migrationBuilder.DropColumn(
                name: "cid",
                table: "Breads");
        }
    }
}
