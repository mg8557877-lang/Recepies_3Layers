using Microsoft.EntityFrameworkCore.Migrations;
using DALRecepies;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DALRecepies.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMenuAndSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Menus_Kitchens_kitchenId",
                table: "Menus");

            migrationBuilder.RenameColumn(
                name: "kitchenId",
                table: "Menus",
                newName: "KitchenId");

            migrationBuilder.RenameColumn(
                name: "SubjectId",
                table: "Menus",
                newName: "ServingsCount");

            migrationBuilder.RenameColumn(
                name: "UnitId",
                table: "Menus",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_Menus_kitchenId",
                table: "Menus",
                newName: "IX_Menus_KitchenId");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Menus",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "EstimatedHours",
                table: "Menus",
                type: "int",
                nullable: false,
                defaultValue: 1,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Menus",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.InsertData(
                table: "Kitchens",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 100, "אפייה פרווה" },
                    { 101, "מטבח חלבי" }
                });

            migrationBuilder.InsertData(
                table: "Menus",
                columns: new[] { "Id", "Description", "EstimatedHours", "KitchenId", "Name", "ServingsCount" },
                values: new object[,]
                {
                    { 100, "עוגות שמרים ועוגיות ללא מיקסר", 3, 100, "מאפים ועוגות לשבת", 12 },
                    { 101, "פסטות ופשטידות", 2, 101, "ארוחת ערב חלבית", 6 }
                });

            migrationBuilder.InsertData(
                table: "SpecificRecipes",
                columns: new[] { "Id", "MenuId", "Name" },
                values: new object[,]
                {
                    { 100, 100, "עוגת שמרים שוקולד" },
                    { 101, 100, "עוגיות שוקולד צ'יפס פרווה" },
                    { 102, 101, "לזניה גבינות" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Menus_Kitchens_KitchenId",
                table: "Menus",
                column: "KitchenId",
                principalTable: "Kitchens",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Menus_Kitchens_KitchenId",
                table: "Menus");

            migrationBuilder.DeleteData(
                table: "SpecificRecipes",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "SpecificRecipes",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "SpecificRecipes",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Menus",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Kitchens",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Kitchens",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.RenameColumn(
                name: "KitchenId",
                table: "Menus",
                newName: "kitchenId");

            migrationBuilder.RenameColumn(
                name: "ServingsCount",
                table: "Menus",
                newName: "SubjectId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Menus",
                newName: "UnitId");

            migrationBuilder.RenameIndex(
                name: "IX_Menus_KitchenId",
                table: "Menus",
                newName: "IX_Menus_kitchenId");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Menus",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<int>(
                name: "EstimatedHours",
                table: "Menus",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 1);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Menus",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250);

            migrationBuilder.AddForeignKey(
                name: "FK_Menus_Kitchens_kitchenId",
                table: "Menus",
                column: "kitchenId",
                principalTable: "Kitchens",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
