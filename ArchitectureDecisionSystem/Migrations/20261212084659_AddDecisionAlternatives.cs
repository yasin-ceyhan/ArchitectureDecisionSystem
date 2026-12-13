using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArchitectureDecisionSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddDecisionAlternatives : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Alternatives",
                table: "ArchitectureDecisions");

            migrationBuilder.CreateTable(
                name: "DecisionAlternative",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArchitectureDecisionId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsSelected = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DecisionAlternative", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DecisionAlternative_ArchitectureDecisions_ArchitectureDecisionId",
                        column: x => x.ArchitectureDecisionId,
                        principalTable: "ArchitectureDecisions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DecisionAlternative_ArchitectureDecisionId",
                table: "DecisionAlternative",
                column: "ArchitectureDecisionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DecisionAlternative");

            migrationBuilder.AddColumn<string>(
                name: "Alternatives",
                table: "ArchitectureDecisions",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
