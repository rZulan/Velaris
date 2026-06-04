using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AllowDuplicate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RecordLists_ConsolidatorId_CutOffId",
                table: "RecordLists");

            migrationBuilder.CreateIndex(
                name: "IX_RecordLists_ConsolidatorId",
                table: "RecordLists",
                column: "ConsolidatorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RecordLists_ConsolidatorId",
                table: "RecordLists");

            migrationBuilder.CreateIndex(
                name: "IX_RecordLists_ConsolidatorId_CutOffId",
                table: "RecordLists",
                columns: new[] { "ConsolidatorId", "CutOffId" },
                unique: true);
        }
    }
}
