using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmeErp.Infrastructure.Persistence.Migrations
{
    public partial class AddCompanySettingsPanAndFooter : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Gstin",
                table: "CompanySettings",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FooterText",
                table: "CompanySettings",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Pan",
                table: "CompanySettings",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Tagline",
                table: "CompanySettings",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Website",
                table: "CompanySettings",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "CompanySettings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FooterText", "PrimaryColorHex", "Tagline", "Website" },
                values: new object[] { "Thank you for your business.", "#0D6EFD", "Inventory & quotations for growing SMEs", "https://www.smecorp.local" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FooterText",
                table: "CompanySettings");

            migrationBuilder.DropColumn(
                name: "Pan",
                table: "CompanySettings");

            migrationBuilder.DropColumn(
                name: "Tagline",
                table: "CompanySettings");

            migrationBuilder.DropColumn(
                name: "Website",
                table: "CompanySettings");

            migrationBuilder.AlterColumn<string>(
                name: "Gstin",
                table: "CompanySettings",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15,
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "CompanySettings",
                keyColumn: "Id",
                keyValue: 1,
                column: "PrimaryColorHex",
                value: "#0d6efd");
        }
    }
}
