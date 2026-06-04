using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ConsolidatorId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ConsolidatorId",
                table: "RecordLists",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_RecordLists_ConsolidatorId_CutOffId",
                table: "RecordLists",
                columns: new[] { "ConsolidatorId", "CutOffId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_RecordLists_Users_ConsolidatorId",
                table: "RecordLists",
                column: "ConsolidatorId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecordLists_Users_ConsolidatorId",
                table: "RecordLists");

            migrationBuilder.DropIndex(
                name: "IX_RecordLists_ConsolidatorId_CutOffId",
                table: "RecordLists");

            migrationBuilder.DropColumn(
                name: "ConsolidatorId",
                table: "RecordLists");
        }
    }
}
