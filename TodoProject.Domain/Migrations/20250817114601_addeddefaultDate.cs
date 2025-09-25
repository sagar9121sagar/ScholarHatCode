using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoProject.Domain.Migrations
{
    /// <inheritdoc />
    public partial class addeddefaultDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "Todos",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(2025, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValue: new DateTime(2025, 8, 17, 17, 3, 32, 464, DateTimeKind.Local).AddTicks(2588));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedDate",
                table: "Todos",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(2025, 8, 17, 17, 3, 32, 464, DateTimeKind.Local).AddTicks(2588),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValue: new DateTime(2025, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
