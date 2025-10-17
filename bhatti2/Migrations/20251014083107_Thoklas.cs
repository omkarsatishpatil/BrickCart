using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace bhatti2.Migrations
{
    /// <inheritdoc />
    public partial class Thoklas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Thoklas",
                columns: table => new
                {
                    tid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Thoklaquantity = table.Column<int>(type: "int", nullable: false),
                    Thoklarate = table.Column<int>(type: "int", nullable: false),
                    Thoklaamount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Thoklas", x => x.tid);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Thoklas");
        }
    }
}
