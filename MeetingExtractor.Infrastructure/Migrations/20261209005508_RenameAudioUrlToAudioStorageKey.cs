using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MeetingExtractor.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameAudioUrlToAudioStorageKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AudioUrl",
                table: "Meetings",
                newName: "AudioStorageKey");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AudioStorageKey",
                table: "Meetings",
                newName: "AudioUrl");
        }
    }
}
