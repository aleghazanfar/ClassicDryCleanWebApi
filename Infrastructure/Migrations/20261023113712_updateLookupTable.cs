using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updateLookupTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "Lookups");

            migrationBuilder.AddColumn<bool>(
                name: "IsLocked",
                table: "ArticleServicePrices",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsLocked",
                table: "ArticleServicePrices");

            migrationBuilder.AddColumn<bool>(
                name: "IsLocked",
                table: "Lookups",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
