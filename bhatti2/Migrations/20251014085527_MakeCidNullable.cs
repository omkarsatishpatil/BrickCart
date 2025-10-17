using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace bhatti2.Migrations
{
    /// <inheritdoc />
    public partial class MakeCidNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Breads_Customers_cid",
                table: "Breads");

            migrationBuilder.DropForeignKey(
                name: "FK_Thoklas_Customers_cid",
                table: "Thoklas");

            migrationBuilder.AlterColumn<int>(
                name: "cid",
                table: "Thoklas",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "cid",
                table: "Breads",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Breads_Customers_cid",
                table: "Breads",
                column: "cid",
                principalTable: "Customers",
                principalColumn: "cid");

            migrationBuilder.AddForeignKey(
                name: "FK_Thoklas_Customers_cid",
                table: "Thoklas",
                column: "cid",
                principalTable: "Customers",
                principalColumn: "cid");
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

            migrationBuilder.AlterColumn<int>(
                name: "cid",
                table: "Thoklas",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "cid",
                table: "Breads",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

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
    }
}
