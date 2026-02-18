using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DashboardApp.Migrations
{
    public partial class EnforceElementCoordinateRelation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ElementCoordinate_ElementId",
                table: "ElementCoordinate",
                column: "ElementId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ElementCoordinate_Elements_ElementId",
                table: "ElementCoordinate",
                column: "ElementId",
                principalTable: "Elements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ElementCoordinate_Elements_ElementId",
                table: "ElementCoordinate");

            migrationBuilder.DropIndex(
                name: "IX_ElementCoordinate_ElementId",
                table: "ElementCoordinate");
        }
    }
}
