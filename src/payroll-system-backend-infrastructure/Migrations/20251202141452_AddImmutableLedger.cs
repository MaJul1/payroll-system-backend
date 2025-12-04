using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace payroll_system_backend_infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddImmutableLedger : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Additions",
                table: "Ledgers");

            migrationBuilder.RenameColumn(
                name: "Deductions",
                table: "Ledgers",
                newName: "BasePay");

            migrationBuilder.CreateTable(
                name: "ImmutableAdjustments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Amount = table.Column<double>(type: "float", nullable: false),
                    AdjustmentType = table.Column<int>(type: "int", nullable: false),
                    LedgerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImmutableAdjustments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ImmutableAdjustments_Ledgers_LedgerId",
                        column: x => x.LedgerId,
                        principalTable: "Ledgers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ImmutableAdjustments_LedgerId",
                table: "ImmutableAdjustments",
                column: "LedgerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ImmutableAdjustments");

            migrationBuilder.RenameColumn(
                name: "BasePay",
                table: "Ledgers",
                newName: "Deductions");

            migrationBuilder.AddColumn<double>(
                name: "Additions",
                table: "Ledgers",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
