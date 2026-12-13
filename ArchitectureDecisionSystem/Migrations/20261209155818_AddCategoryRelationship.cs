using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArchitectureDecisionSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "ArchitectureDecisions");

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "ArchitectureDecisions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ArchitectureDecisions_CategoryId",
                table: "ArchitectureDecisions",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_ArchitectureDecisions_Categories_CategoryId",
                table: "ArchitectureDecisions",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ArchitectureDecisions_Categories_CategoryId",
                table: "ArchitectureDecisions");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_ArchitectureDecisions_CategoryId",
                table: "ArchitectureDecisions");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "ArchitectureDecisions");

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "ArchitectureDecisions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
