using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArchitectureDecisionSystem.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDecision : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DecisionHistories_ArchitectureDecisions_ArchitectureDecisionId",
                table: "DecisionHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_DecisionHistories_DecisionOptions_DecisionOptionId",
                table: "DecisionHistories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DecisionHistories",
                table: "DecisionHistories");

            migrationBuilder.RenameTable(
                name: "DecisionHistories",
                newName: "DecisionHistory");

            migrationBuilder.RenameIndex(
                name: "IX_DecisionHistories_DecisionOptionId",
                table: "DecisionHistory",
                newName: "IX_DecisionHistory_DecisionOptionId");

            migrationBuilder.RenameIndex(
                name: "IX_DecisionHistories_ArchitectureDecisionId",
                table: "DecisionHistory",
                newName: "IX_DecisionHistory_ArchitectureDecisionId");

            migrationBuilder.AlterColumn<int>(
                name: "ArchitectureDecisionId",
                table: "DecisionHistory",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_DecisionHistory",
                table: "DecisionHistory",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DecisionHistory_ArchitectureDecisions_ArchitectureDecisionId",
                table: "DecisionHistory",
                column: "ArchitectureDecisionId",
                principalTable: "ArchitectureDecisions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DecisionHistory_DecisionOptions_DecisionOptionId",
                table: "DecisionHistory",
                column: "DecisionOptionId",
                principalTable: "DecisionOptions",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DecisionHistory_ArchitectureDecisions_ArchitectureDecisionId",
                table: "DecisionHistory");

            migrationBuilder.DropForeignKey(
                name: "FK_DecisionHistory_DecisionOptions_DecisionOptionId",
                table: "DecisionHistory");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DecisionHistory",
                table: "DecisionHistory");

            migrationBuilder.RenameTable(
                name: "DecisionHistory",
                newName: "DecisionHistories");

            migrationBuilder.RenameIndex(
                name: "IX_DecisionHistory_DecisionOptionId",
                table: "DecisionHistories",
                newName: "IX_DecisionHistories_DecisionOptionId");

            migrationBuilder.RenameIndex(
                name: "IX_DecisionHistory_ArchitectureDecisionId",
                table: "DecisionHistories",
                newName: "IX_DecisionHistories_ArchitectureDecisionId");

            migrationBuilder.AlterColumn<int>(
                name: "ArchitectureDecisionId",
                table: "DecisionHistories",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DecisionHistories",
                table: "DecisionHistories",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DecisionHistories_ArchitectureDecisions_ArchitectureDecisionId",
                table: "DecisionHistories",
                column: "ArchitectureDecisionId",
                principalTable: "ArchitectureDecisions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DecisionHistories_DecisionOptions_DecisionOptionId",
                table: "DecisionHistories",
                column: "DecisionOptionId",
                principalTable: "DecisionOptions",
                principalColumn: "Id");
        }
    }
}
