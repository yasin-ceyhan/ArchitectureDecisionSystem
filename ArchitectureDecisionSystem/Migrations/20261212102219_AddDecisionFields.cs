using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArchitectureDecisionSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddDecisionFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Rationale",
                table: "ArchitectureDecisions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Decision",
                table: "ArchitectureDecisions");

            migrationBuilder.DropColumn(
                name: "DecisionDescription",
                table: "ArchitectureDecisions");

            migrationBuilder.AlterColumn<string>(
                name: "Rationale",
                table: "ArchitectureDecisions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}
