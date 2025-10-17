using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace bhatti2.Migrations
{
    /// <inheritdoc />
    public partial class addordertable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    oid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Breadquantity = table.Column<int>(type: "int", nullable: false),
                    Breadrate = table.Column<int>(type: "int", nullable: false),
                    Breadamount = table.Column<int>(type: "int", nullable: false),
                    Thoklaquantity = table.Column<int>(type: "int", nullable: false),
                    Thoklarate = table.Column<int>(type: "int", nullable: false),
                    Thoklaamount = table.Column<int>(type: "int", nullable: false),
                    totalamount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.oid);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Orders");
        }
    }
}
