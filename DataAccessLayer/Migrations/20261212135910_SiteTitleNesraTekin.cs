using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class SiteTitleNesraTekin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "SiteSettings",
                keyColumn: "SiteSettingID",
                keyValue: 1,
                column: "SiteTitle",
                value: "Nesra Tekin");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "SiteSettings",
                keyColumn: "SiteSettingID",
                keyValue: 1,
                column: "SiteTitle",
                value: "Nesra Tekin | Web & Mobile Application Developer");
        }
    }
}
