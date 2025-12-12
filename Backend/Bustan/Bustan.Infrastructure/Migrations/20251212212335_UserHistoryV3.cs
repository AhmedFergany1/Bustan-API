using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bustan.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UserHistoryV3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "UserHistories",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "UserHistories");
        }
    }
}
