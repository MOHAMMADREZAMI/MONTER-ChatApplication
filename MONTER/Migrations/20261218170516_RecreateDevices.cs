using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MONTER.Migrations
{
    /// <inheritdoc />
    public partial class RecreateDevices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Devices");

            migrationBuilder.CreateTable(
                name: "Devices",
                columns: table => new
                {
                    DeviceId = table.Column<string>(
                        type: "nvarchar(450)",
                        nullable: false),

                    username = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: false),

                    token = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: false),

                    platform = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: false),

                    chatid = table.Column<int>(
                        type: "int",
                        nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Devices", x => x.DeviceId);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Devices");

            migrationBuilder.CreateTable(
                name: "Devices",
                columns: table => new
                {
                    DeviceId = table.Column<int>(
                        type: "int",
                        nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),

                    username = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: false),

                    token = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: false),

                    platform = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: false),

                    chatid = table.Column<int>(
                        type: "int",
                        nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Devices", x => x.DeviceId);
                });
        }
    }
}
