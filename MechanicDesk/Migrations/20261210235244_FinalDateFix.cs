using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MechanicDesk.Migrations;

/// <inheritdoc />
public partial class _20261210235244_FinalDateFix : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_WorkOrders_Cars_CarId",
            table: "WorkOrders");

        migrationBuilder.AlterColumn<DateTime>(
            name: "FinalDate",
            table: "WorkOrders",
            type: "date",
            nullable: true,
            oldClrType: typeof(DateTime),
            oldType: "date");

        migrationBuilder.AddForeignKey(
            name: "FK_WorkOrders_Cars_CarId",
            table: "WorkOrders",
            column: "CarId",
            principalTable: "Cars",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_WorkOrders_Cars_CarId",
            table: "WorkOrders");

        migrationBuilder.AlterColumn<DateTime>(
            name: "FinalDate",
            table: "WorkOrders",
            type: "date",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
            oldClrType: typeof(DateTime),
            oldType: "date",
            oldNullable: true);

        migrationBuilder.AddForeignKey(
            name: "FK_WorkOrders_Cars_CarId",
            table: "WorkOrders",
            column: "CarId",
            principalTable: "Cars",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
