using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineReserve.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$wa3CbhqT3txq/fzLHxG7VexIgJYIjIdSQ6owAX7ef3PA0oCc83TaK");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$CcuuCl/egdVQI2JYlq6p1.gZh0RIpy1Zdrqe.1VzA7WtCJrsKEHzi");
        }
    }
}
