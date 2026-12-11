using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace YumBlazor.Migrations
{
    /// <inheritdoc />
    public partial class SeedIdentityRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "a90d1104-3131-4ee9-81ba-751f28f50660", "a90d1104-3131-4ee9-81ba-751f28f50660", "Admin", "ADMIN" },
                    { "b1404d8c-aeab-4e42-8cab-808dd852af55", "b1404d8c-aeab-4e42-8cab-808dd852af55", "User", "USER" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "a90d1104-3131-4ee9-81ba-751f28f50660");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "b1404d8c-aeab-4e42-8cab-808dd852af55");
        }
    }
}
