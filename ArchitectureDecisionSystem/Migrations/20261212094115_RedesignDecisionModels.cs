using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArchitectureDecisionSystem.Migrations
{
    /// <inheritdoc />
    public partial class RedesignDecisionModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DecisionAlternative");

            migrationBuilder.DropColumn(
                name: "Decision",
                table: "ArchitectureDecisions");

            migrationBuilder.AddColumn<int>(
                name: "SelectedOptionId",
                table: "ArchitectureDecisions",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DecisionHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArchitectureDecisionId = table.Column<int>(type: "int", nullable: false),
                    PreviousOptionId = table.Column<int>(type: "int", nullable: true),
                    NewOptionId = table.Column<int>(type: "int", nullable: true),
                    ChangeReason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ArchitectureDecisionId1 = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DecisionHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DecisionHistories_ArchitectureDecisions_ArchitectureDecisionId",
                        column: x => x.ArchitectureDecisionId,
                        principalTable: "ArchitectureDecisions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DecisionHistories_ArchitectureDecisions_ArchitectureDecisionId1",
                        column: x => x.ArchitectureDecisionId1,
                        principalTable: "ArchitectureDecisions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DecisionOptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArchitectureDecisionId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DecisionOptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DecisionOptions_ArchitectureDecisions_ArchitectureDecisionId",
                        column: x => x.ArchitectureDecisionId,
                        principalTable: "ArchitectureDecisions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DecisionOptionHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DecisionOptionId = table.Column<int>(type: "int", nullable: false),
                    PreviousName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PreviousDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NewName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NewDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DecisionOptionHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DecisionOptionHistories_DecisionOptions_DecisionOptionId",
                        column: x => x.DecisionOptionId,
                        principalTable: "DecisionOptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ArchitectureDecisions_SelectedOptionId",
                table: "ArchitectureDecisions",
                column: "SelectedOptionId");

            migrationBuilder.CreateIndex(
                name: "IX_DecisionHistories_ArchitectureDecisionId",
                table: "DecisionHistories",
                column: "ArchitectureDecisionId");

            migrationBuilder.CreateIndex(
                name: "IX_DecisionHistories_ArchitectureDecisionId1",
                table: "DecisionHistories",
                column: "ArchitectureDecisionId1");

            migrationBuilder.CreateIndex(
                name: "IX_DecisionOptionHistories_DecisionOptionId",
                table: "DecisionOptionHistories",
                column: "DecisionOptionId");

            migrationBuilder.CreateIndex(
                name: "IX_DecisionOptions_ArchitectureDecisionId",
                table: "DecisionOptions",
                column: "ArchitectureDecisionId");

            migrationBuilder.AddForeignKey(
                name: "FK_ArchitectureDecisions_DecisionOptions_SelectedOptionId",
                table: "ArchitectureDecisions",
                column: "SelectedOptionId",
                principalTable: "DecisionOptions",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ArchitectureDecisions_DecisionOptions_SelectedOptionId",
                table: "ArchitectureDecisions");

            migrationBuilder.DropTable(
                name: "DecisionHistories");

            migrationBuilder.DropTable(
                name: "DecisionOptionHistories");

            migrationBuilder.DropTable(
                name: "DecisionOptions");

            migrationBuilder.DropIndex(
                name: "IX_ArchitectureDecisions_SelectedOptionId",
                table: "ArchitectureDecisions");

            migrationBuilder.DropColumn(
                name: "SelectedOptionId",
                table: "ArchitectureDecisions");

            migrationBuilder.AddColumn<string>(
                name: "Decision",
                table: "ArchitectureDecisions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "DecisionAlternative",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArchitectureDecisionId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsSelected = table.Column<bool>(type: "bit", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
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
    }
}
