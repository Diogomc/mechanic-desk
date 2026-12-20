using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MechanicDesk.Migrations;

/// <inheritdoc />
public partial class _20261214020424_IncludeUserConfigOnContext : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Users_Clients_ClientId",
            table: "Users");

        migrationBuilder.AlterColumn<string>(
            name: "UserName",
            table: "Users",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.AlterColumn<string>(
            name: "Role",
            table: "Users",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(max)");

        migrationBuilder.CreateIndex(
            name: "IX_Users_UserName",
            table: "Users",
            column: "UserName",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_Users_Clients_ClientId",
            table: "Users",
            column: "ClientId",
            principalTable: "Clients",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Users_Clients_ClientId",
            table: "Users");

        migrationBuilder.DropIndex(
            name: "IX_Users_UserName",
            table: "Users");

        migrationBuilder.AlterColumn<string>(
            name: "UserName",
            table: "Users",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(20)",
            oldMaxLength: 20);

        migrationBuilder.AlterColumn<string>(
            name: "Role",
            table: "Users",
            type: "nvarchar(max)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "nvarchar(20)",
            oldMaxLength: 20);

        migrationBuilder.AddForeignKey(
            name: "FK_Users_Clients_ClientId",
            table: "Users",
            column: "ClientId",
            principalTable: "Clients",
            principalColumn: "Id");
    }
}
