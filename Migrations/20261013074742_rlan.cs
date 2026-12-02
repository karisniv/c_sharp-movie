using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieWebAPI.Migrations
{
    /// <inheritdoc />
    public partial class rlan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Language",
                table: "MovieProps");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Language",
                table: "MovieProps",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
