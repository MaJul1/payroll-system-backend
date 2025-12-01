using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace payroll_system_backend_infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDateCreatedInRecordBatch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "DateCreated",
                table: "RecordBatches",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateCreated",
                table: "RecordBatches");
        }
    }
}
