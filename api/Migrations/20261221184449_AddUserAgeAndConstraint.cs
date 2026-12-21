using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tilde.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddUserAgeAndConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Age",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 18);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Users_Age_Range",
                table: "Users",
                sql: "[Age] >= 5 AND [Age] <= 120");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Users_Age_Range",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Age",
                table: "Users");
        }
    }
}
