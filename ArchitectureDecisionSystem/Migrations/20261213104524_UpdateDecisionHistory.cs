using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArchitectureDecisionSystem.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDecisionHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DecisionHistory_DecisionOptions_DecisionOptionId",
                table: "DecisionHistory");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "DecisionOptions",
                newName: "InitialDescription");

            migrationBuilder.RenameColumn(
                name: "DecisionOptionId",
                table: "DecisionHistory",
                newName: "PreviousDecisionOptionId");

            migrationBuilder.RenameIndex(
                name: "IX_DecisionHistory_DecisionOptionId",
                table: "DecisionHistory",
                newName: "IX_DecisionHistory_PreviousDecisionOptionId");

            migrationBuilder.AddColumn<string>(
                name: "CurrentDescription",
                table: "DecisionOptions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NewDecisionOptionId",
                table: "DecisionHistory",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NewDescription",
                table: "DecisionHistory",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DecisionHistory_NewDecisionOptionId",
                table: "DecisionHistory",
                column: "NewDecisionOptionId");

            migrationBuilder.AddForeignKey(
                name: "FK_DecisionHistory_DecisionOptions_NewDecisionOptionId",
                table: "DecisionHistory",
                column: "NewDecisionOptionId",
                principalTable: "DecisionOptions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DecisionHistory_DecisionOptions_PreviousDecisionOptionId",
                table: "DecisionHistory",
                column: "PreviousDecisionOptionId",
                principalTable: "DecisionOptions",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DecisionHistory_DecisionOptions_NewDecisionOptionId",
                table: "DecisionHistory");

            migrationBuilder.DropForeignKey(
                name: "FK_DecisionHistory_DecisionOptions_PreviousDecisionOptionId",
                table: "DecisionHistory");

            migrationBuilder.DropIndex(
                name: "IX_DecisionHistory_NewDecisionOptionId",
                table: "DecisionHistory");

            migrationBuilder.DropColumn(
                name: "CurrentDescription",
                table: "DecisionOptions");

            migrationBuilder.DropColumn(
                name: "NewDecisionOptionId",
                table: "DecisionHistory");

            migrationBuilder.DropColumn(
                name: "NewDescription",
                table: "DecisionHistory");

            migrationBuilder.RenameColumn(
                name: "InitialDescription",
                table: "DecisionOptions",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "PreviousDecisionOptionId",
                table: "DecisionHistory",
                newName: "DecisionOptionId");

            migrationBuilder.RenameIndex(
                name: "IX_DecisionHistory_PreviousDecisionOptionId",
                table: "DecisionHistory",
                newName: "IX_DecisionHistory_DecisionOptionId");

            migrationBuilder.AddForeignKey(
                name: "FK_DecisionHistory_DecisionOptions_DecisionOptionId",
                table: "DecisionHistory",
                column: "DecisionOptionId",
                principalTable: "DecisionOptions",
                principalColumn: "Id");
        }
    }
}
