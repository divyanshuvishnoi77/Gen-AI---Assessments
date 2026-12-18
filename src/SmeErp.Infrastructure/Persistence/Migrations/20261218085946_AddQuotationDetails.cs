using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmeErp.Infrastructure.Persistence.Migrations
{
    public partial class AddQuotationDetails : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TaxPercent",
                table: "Quotations");

            migrationBuilder.RenameColumn(
                name: "Total",
                table: "Quotations",
                newName: "TotalAmount");

            migrationBuilder.RenameColumn(
                name: "LineTotal",
                table: "QuotationLines",
                newName: "TotalAmount");

            migrationBuilder.AddColumn<decimal>(
                name: "DiscountAmount",
                table: "Quotations",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "ValidUntilUtc",
                table: "Quotations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DiscountPercent",
                table: "QuotationLines",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "GstPercent",
                table: "QuotationLines",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxAmount",
                table: "QuotationLines",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DiscountAmount",
                table: "Quotations");

            migrationBuilder.DropColumn(
                name: "ValidUntilUtc",
                table: "Quotations");

            migrationBuilder.DropColumn(
                name: "DiscountPercent",
                table: "QuotationLines");

            migrationBuilder.DropColumn(
                name: "GstPercent",
                table: "QuotationLines");

            migrationBuilder.DropColumn(
                name: "TaxAmount",
                table: "QuotationLines");

            migrationBuilder.RenameColumn(
                name: "TotalAmount",
                table: "Quotations",
                newName: "Total");

            migrationBuilder.RenameColumn(
                name: "TotalAmount",
                table: "QuotationLines",
                newName: "LineTotal");

            migrationBuilder.AddColumn<decimal>(
                name: "TaxPercent",
                table: "Quotations",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);
        }
    }
}
