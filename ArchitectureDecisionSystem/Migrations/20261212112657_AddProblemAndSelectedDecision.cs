using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArchitectureDecisionSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddProblemAndSelectedDecision : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ArchitectureDecisions_DecisionOptions_SelectedOptionId",
                table: "ArchitectureDecisions");

            migrationBuilder.DropForeignKey(
                name: "FK_DecisionHistories_ArchitectureDecisions_ArchitectureDecisionId1",
                table: "DecisionHistories");

            migrationBuilder.DropIndex(
                name: "IX_DecisionHistories_ArchitectureDecisionId1",
                table: "DecisionHistories");

            migrationBuilder.DropColumn(
                name: "ArchitectureDecisionId1",
                table: "DecisionHistories");

            migrationBuilder.DropColumn(
                name: "Context",
                table: "ArchitectureDecisions");

            migrationBuilder.DropColumn(
                name: "Decision",
                table: "ArchitectureDecisions");

            migrationBuilder.DropColumn(
                name: "DecisionDescription",
                table: "ArchitectureDecisions");

            migrationBuilder.RenameColumn(
                name: "SelectedOptionId",
                table: "ArchitectureDecisions",
                newName: "SelectedDecisionId");

            migrationBuilder.RenameColumn(
                name: "Rationale",
                table: "ArchitectureDecisions",
                newName: "ProblemAndNeed");

            migrationBuilder.RenameIndex(
                name: "IX_ArchitectureDecisions_SelectedOptionId",
                table: "ArchitectureDecisions",
                newName: "IX_ArchitectureDecisions_SelectedDecisionId");

            migrationBuilder.AddForeignKey(
                name: "FK_ArchitectureDecisions_DecisionOptions_SelectedDecisionId",
                table: "ArchitectureDecisions",
                column: "SelectedDecisionId",
                principalTable: "DecisionOptions",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ArchitectureDecisions_DecisionOptions_SelectedDecisionId",
                table: "ArchitectureDecisions");

            migrationBuilder.RenameColumn(
                name: "SelectedDecisionId",
                table: "ArchitectureDecisions",
                newName: "SelectedOptionId");

            migrationBuilder.RenameColumn(
                name: "ProblemAndNeed",
                table: "ArchitectureDecisions",
                newName: "Rationale");

            migrationBuilder.RenameIndex(
                name: "IX_ArchitectureDecisions_SelectedDecisionId",
                table: "ArchitectureDecisions",
                newName: "IX_ArchitectureDecisions_SelectedOptionId");

            migrationBuilder.AddColumn<int>(
                name: "ArchitectureDecisionId1",
                table: "DecisionHistories",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Context",
                table: "ArchitectureDecisions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Decision",
                table: "ArchitectureDecisions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DecisionDescription",
                table: "ArchitectureDecisions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_DecisionHistories_ArchitectureDecisionId1",
                table: "DecisionHistories",
                column: "ArchitectureDecisionId1");

            migrationBuilder.AddForeignKey(
                name: "FK_ArchitectureDecisions_DecisionOptions_SelectedOptionId",
                table: "ArchitectureDecisions",
                column: "SelectedOptionId",
                principalTable: "DecisionOptions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DecisionHistories_ArchitectureDecisions_ArchitectureDecisionId1",
                table: "DecisionHistories",
                column: "ArchitectureDecisionId1",
                principalTable: "ArchitectureDecisions",
                principalColumn: "Id");
        }
    }
}
