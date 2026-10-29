using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YojanaMitra.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddYojanaPatraSequence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence<int>(
                name: "YojanaPatraNumbers",
                startValue: 422L);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropSequence(
                name: "YojanaPatraNumbers");
        }
    }
}
