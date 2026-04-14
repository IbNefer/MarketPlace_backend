using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class StatusRessourceUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "Ressources");

            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                table: "Ressources",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "StatusRessource",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ColorHex = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StatusRessource", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "StatusRessource",
                columns: new[] { "Id", "ColorHex", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "#FFA500", "Esperando revisión del administrador", "Pending" },
                    { 2, "#28A745", "Visible para todos los usuarios", "Available" },
                    { 3, "#DC3545", "No cumple con las normas", "Rejected" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Ressources_StatusId",
                table: "Ressources",
                column: "StatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_Ressources_StatusRessource_StatusId",
                table: "Ressources",
                column: "StatusId",
                principalTable: "StatusRessource",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ressources_StatusRessource_StatusId",
                table: "Ressources");

            migrationBuilder.DropTable(
                name: "StatusRessource");

            migrationBuilder.DropIndex(
                name: "IX_Ressources_StatusId",
                table: "Ressources");

            migrationBuilder.DropColumn(
                name: "StatusId",
                table: "Ressources");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Ressources",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
