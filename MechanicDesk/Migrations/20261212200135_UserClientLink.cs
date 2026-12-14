using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MechanicDesk.Migrations;

/// <inheritdoc />
public partial class _20261212200135_UserClientLink : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "ClientId",
            table: "Users",
            type: "int",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Users_ClientId",
            table: "Users",
            column: "ClientId",
            unique: true,
            filter: "[ClientId] IS NOT NULL");

        migrationBuilder.AddForeignKey(
            name: "FK_Users_Clients_ClientId",
            table: "Users",
            column: "ClientId",
            principalTable: "Clients",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Users_Clients_ClientId",
            table: "Users");

        migrationBuilder.DropIndex(
            name: "IX_Users_ClientId",
            table: "Users");

        migrationBuilder.DropColumn(
            name: "ClientId",
            table: "Users");
    }
}
