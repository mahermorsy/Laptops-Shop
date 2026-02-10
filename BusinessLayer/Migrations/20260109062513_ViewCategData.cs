using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LapshopPro.Migrations
{
    /// <inheritdoc />
    public partial class ViewCategData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
            IF OBJECT_ID('dbo.VwCategoryData', 'V') IS NULL
            BEGIN
                EXEC('
                    CREATE VIEW dbo.VwCategoryData AS
                    SELECT
                        i.ItemId,
                        i.ItemName,
                        c.CategoryId,
                        c.CategoryName,
                        t.ItemTypeId,
                        t.ItemTypeName,
                        o.OsId,
                        o.OsName,
                        i.Processor,
                        i.Gpu,
                        i.HardDisk,
                        i.RamSize,
                        i.ScreenSize,
                        i.ScreenReslution
                    FROM dbo.TbItems i
                    INNER JOIN dbo.TbCategories c ON i.CategoryId = c.CategoryId
                    INNER JOIN dbo.TbItemTypes t ON i.ItemTypeId = t.ItemTypeId
                    INNER JOIN dbo.TbOs o ON i.OsId = o.OsId
                ')
            END
            ");
        }


        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF OBJECT_ID('dbo.VwCategoryData', 'V') IS NOT NULL
                    DROP VIEW dbo.VwCategoryData;
                ");
        }

    }
}
