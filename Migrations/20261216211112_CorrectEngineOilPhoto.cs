using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SpareX.Migrations
{
    /// <inheritdoc />
    public partial class CorrectEngineOilPhoto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CompatibleCarModel", "Description", "ImageUrl", "Name" },
                values: new object[] { "Mazda vehicles requiring 5W-30 oil", "Genuine Mazda 5W-30 engine oil for dependable everyday protection.", "https://galonoleje.pl/133198-large_default/mazda-original-oil-ultra-5w30-1l-oryginalny-olej-silnikowy-oem.jpg", "Mazda Original Oil 5W-30" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CompatibleCarModel", "Description", "ImageUrl", "Name" },
                values: new object[] { "Most cars", "Synthetic oil for everyday engine protection.", "https://cpimg.tistatic.com/10703241/b/6/extra-10703241.jpg", "Engine Oil 5W-30" });
        }
    }
}
