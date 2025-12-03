using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace payroll_system_backend_infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveRecordBatch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Records_RecordBatches_RecordBatchId",
                table: "Records");

            migrationBuilder.DropTable(
                name: "RecordBatches");

            migrationBuilder.DropIndex(
                name: "IX_Records_RecordBatchId",
                table: "Records");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RecordBatches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecordBatches", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Records_RecordBatchId",
                table: "Records",
                column: "RecordBatchId");

            migrationBuilder.AddForeignKey(
                name: "FK_Records_RecordBatches_RecordBatchId",
                table: "Records",
                column: "RecordBatchId",
                principalTable: "RecordBatches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
