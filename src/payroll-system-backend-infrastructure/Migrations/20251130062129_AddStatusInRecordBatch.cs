using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace payroll_system_backend_infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddStatusInRecordBatch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "RecordBatches",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "RecordBatches");
        }
    }
}
