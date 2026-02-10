using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LapshopPro.Migrations
{
    /// <inheritdoc />
    public partial class SettinsUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "TbSettings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Contactnumber",
                table: "TbSettings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LastlPanner",
                table: "TbSettings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Whatsapp",
                table: "TbSettings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "TbSettings");

            migrationBuilder.DropColumn(
                name: "Contactnumber",
                table: "TbSettings");

            migrationBuilder.DropColumn(
                name: "LastlPanner",
                table: "TbSettings");

            migrationBuilder.DropColumn(
                name: "Whatsapp",
                table: "TbSettings");
        }
    }
}
