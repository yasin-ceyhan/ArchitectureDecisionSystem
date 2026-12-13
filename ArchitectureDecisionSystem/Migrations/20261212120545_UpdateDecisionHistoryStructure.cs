using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArchitectureDecisionSystem.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDecisionHistoryStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DecisionHistories_ArchitectureDecisions_ArchitectureDecisionId",
                table: "DecisionHistories");

            migrationBuilder.DropTable(
                name: "DecisionOptionHistories");

            migrationBuilder.DropColumn(
                name: "ChangeReason",
                table: "DecisionHistories");

            migrationBuilder.DropColumn(
                name: "NewOptionId",
                table: "DecisionHistories");

            migrationBuilder.DropColumn(
                name: "PreviousOptionId",
                table: "DecisionHistories");

            migrationBuilder.AlterColumn<int>(
                name: "ArchitectureDecisionId",
                table: "DecisionHistories",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "DecisionOptionId",
                table: "DecisionHistories",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PreviousDescription",
                table: "DecisionHistories",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DecisionHistories_DecisionOptionId",
                table: "DecisionHistories",
                column: "DecisionOptionId");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DecisionHistories_ArchitectureDecisions_ArchitectureDecisionId",
                table: "DecisionHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_DecisionHistories_DecisionOptions_DecisionOptionId",
                table: "DecisionHistories");

            migrationBuilder.DropIndex(
                name: "IX_DecisionHistories_DecisionOptionId",
                table: "DecisionHistories");

            migrationBuilder.DropColumn(
                name: "DecisionOptionId",
                table: "DecisionHistories");

            migrationBuilder.DropColumn(
                name: "PreviousDescription",
                table: "DecisionHistories");

            migrationBuilder.AlterColumn<int>(
                name: "ArchitectureDecisionId",
                table: "DecisionHistories",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ChangeReason",
                table: "DecisionHistories",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "NewOptionId",
                table: "DecisionHistories",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PreviousOptionId",
                table: "DecisionHistories",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DecisionOptionHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DecisionOptionId = table.Column<int>(type: "int", nullable: false),
                    ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NewDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NewName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PreviousDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PreviousName = table.Column<string>(type: "nvarchar(max)", nullable: true)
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
                name: "IX_DecisionOptionHistories_DecisionOptionId",
                table: "DecisionOptionHistories",
                column: "DecisionOptionId");

            migrationBuilder.AddForeignKey(
                name: "FK_DecisionHistories_ArchitectureDecisions_ArchitectureDecisionId",
                table: "DecisionHistories",
                column: "ArchitectureDecisionId",
                principalTable: "ArchitectureDecisions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
