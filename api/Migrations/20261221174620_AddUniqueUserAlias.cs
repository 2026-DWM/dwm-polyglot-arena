using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tilde.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueUserAlias : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Users_Alias",
                table: "Users",
                column: "Alias",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_Alias",
                table: "Users");
        }
    }
}
