using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LapshopPro.Migrations
{
    /// <inheritdoc />
    public partial class AdditionalPages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TbAdditionalPages",
                columns: table => new
                {
                    AdditionalPageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdditionalPageTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Decription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MetaKeyWord = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MetaDecription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Imagename = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbAdditionalPages", x => x.AdditionalPageId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TbAdditionalPages");
        }
    }
}
