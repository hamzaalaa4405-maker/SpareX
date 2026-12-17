using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SpareX.Migrations
{
    /// <inheritdoc />
    public partial class SetEgyptianPricesAndProductPhotos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ImageUrl", "Price" },
                values: new object[] { "https://cpimg.tistatic.com/10703241/b/6/extra-10703241.jpg", 1250.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ImageUrl", "Price" },
                values: new object[] { "https://images.prom.ua/5060055124_w640_h640_filtr-vozdushnyj-cerato.jpg", 450.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ImageUrl", "Price" },
                values: new object[] { "https://exhibitorsearch.messefrankfurt.com/images/original/product_pictures/10000007202401/374124/1721705158819_2860351406.jpg", 1850.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ImageUrl", "Price" },
                values: new object[] { "https://image.made-in-china.com/2f0j00KpgGPfQsFEzI/Jeje-12V-Maintenance-Free-Car-Battery-Cmf-57069-70ah-Beyonix-Sealed-Lead-Acid.jpg", 3500.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ImageUrl", "Price" },
                values: new object[] { "https://oscaro.media/catalog/images/osc360/15837913/Lv2/img01.jpg", 725.00m });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ImageUrl", "Price" },
                values: new object[] { "https://placehold.co/600x400?text=Engine+Oil", 24.99m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ImageUrl", "Price" },
                values: new object[] { "https://placehold.co/600x400?text=Air+Filter", 12.50m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ImageUrl", "Price" },
                values: new object[] { "https://placehold.co/600x400?text=Brake+Pads", 45.00m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ImageUrl", "Price" },
                values: new object[] { "https://placehold.co/600x400?text=Car+Battery", 89.99m });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ImageUrl", "Price" },
                values: new object[] { "https://placehold.co/600x400?text=Intake+Hose", 32.75m });
        }
    }
}
