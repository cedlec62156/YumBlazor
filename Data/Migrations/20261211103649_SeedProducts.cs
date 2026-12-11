using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace YumBlazor.Migrations
{
    /// <inheritdoc />
    public partial class SeedProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Product",
                columns: new[] { "Id", "CategoryId", "Description", "ImageUrl", "Name", "Price", "SpecialTag" },
                values: new object[,]
                {
                    { 1, 1, "Soupe gratinée à l'oignon et au fromage.", null, "Soupe à l'oignon", 6.50m, null },
                    { 2, 1, "Salade fraîche aux légumes, œuf et thon.", null, "Salade niçoise", 7.00m, null },
                    { 3, 1, "Quiche traditionnelle aux lardons.", null, "Quiche lorraine", 6.75m, null },
                    { 4, 2, "Bœuf mijoté au vin rouge, servi avec des légumes.", null, "Boeuf bourguignon", 18.50m, null },
                    { 5, 2, "Poulet rôti accompagné de pommes de terre.", null, "Poulet rôti", 16.00m, null },
                    { 6, 2, "Légumes du soleil mijotés aux herbes de Provence.", null, "Ratatouille", 14.00m, null },
                    { 7, 3, "Tarte aux pommes maison.", null, "Tarte aux pommes", 6.00m, null },
                    { 8, 3, "Mousse légère au chocolat noir.", null, "Mousse au chocolat", 5.50m, null },
                    { 9, 3, "Crème à la vanille avec une fine couche caramélisée.", null, "Crème brûlée", 6.25m, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Product",
                keyColumn: "Id",
                keyValue: 9);
        }
    }
}
