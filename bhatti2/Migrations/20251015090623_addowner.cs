using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace bhatti2.Migrations
{
    /// <inheritdoc />
    public partial class addowner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Owners",
                columns: table => new
                {
                    oid = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    oname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    oemail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    opass = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    omob = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    oaddress = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Owners", x => x.oid);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Owners");
        }
    }
}
