using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace payroll_system_backend_infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddNetPayInLedger : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "NetPay",
                table: "Ledgers",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NetPay",
                table: "Ledgers");
        }
    }
}
