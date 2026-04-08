using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MentorUpp.Migrations
{
    /// <inheritdoc />
    public partial class AddMentorExperienceLevel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ExperienceLevel",
                table: "Mentors",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExperienceLevel",
                table: "Mentors");
        }
    }
}
