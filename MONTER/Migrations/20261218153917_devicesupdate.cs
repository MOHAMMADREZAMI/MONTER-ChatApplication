using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MONTER.Migrations
{
    /// <inheritdoc />
    public partial class devicesupdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "currentchatid",
                table: "User");

            migrationBuilder.AddColumn<int>(
                name: "chatid",
                table: "Devices",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "chatid",
                table: "Devices");

            migrationBuilder.AddColumn<int>(
                name: "currentchatid",
                table: "User",
                type: "int",
                nullable: true);
        }
    }
}
