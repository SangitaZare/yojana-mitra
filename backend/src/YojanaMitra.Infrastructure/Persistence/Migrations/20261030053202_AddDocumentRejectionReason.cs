using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YojanaMitra.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDocumentRejectionReason : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                table: "PersonDocuments",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PersonDocuments_Status_CreatedAtUtc",
                table: "PersonDocuments",
                columns: new[] { "Status", "CreatedAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PersonDocuments_Status_CreatedAtUtc",
                table: "PersonDocuments");

            migrationBuilder.DropColumn(
                name: "RejectionReason",
                table: "PersonDocuments");
        }
    }
}
