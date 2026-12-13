using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Salon.DAL.Migrations
{
    /// <inheritdoc />
    public partial class MasterSchedule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Appointments_Slot",
                table: "Appointments");

            migrationBuilder.AddColumn<int>(
                name: "MasterId",
                table: "Appointments",
                type: "INTEGER",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_MasterId_Slot",
                table: "Appointments",
                columns: new[] { "MasterId", "Slot" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Appointments_MasterId_Slot",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "MasterId",
                table: "Appointments");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_Slot",
                table: "Appointments",
                column: "Slot",
                unique: true);
        }
    }
}
