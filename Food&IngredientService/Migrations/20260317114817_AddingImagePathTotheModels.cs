using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Food_IngredientService.Migrations
{
    /// <inheritdoc />
    public partial class AddingImagePathTotheModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "Ingredients",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "Foods",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "Ingredients");

            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "Foods");
        }
    }
}
