using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LapshopPro.Migrations
{
    /// <inheritdoc />
    public partial class AdditionalPages1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CurrentState",
                table: "TbAdditionalPages",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentState",
                table: "TbAdditionalPages");
        }
    }
}
