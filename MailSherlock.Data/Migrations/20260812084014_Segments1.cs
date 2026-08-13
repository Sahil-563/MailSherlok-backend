using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MailSherlock.Data.Migrations
{
    /// <inheritdoc />
    public partial class Segments1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "BrazeSegmentId",
                table: "BrazeSegments",
                newName: "SegmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BrazeSegments_SegmentId",
                table: "BrazeSegments",
                column: "SegmentId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BrazeSegments_SegmentId",
                table: "BrazeSegments");

            migrationBuilder.RenameColumn(
                name: "SegmentId",
                table: "BrazeSegments",
                newName: "BrazeSegmentId");
        }
    }
}
