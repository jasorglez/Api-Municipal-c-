using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MunicipalIncidentReporting.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddTempAddressToChatSessions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TempAddress",
                table: "ChatSessions",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TempAddress",
                table: "ChatSessions");
        }
    }
}
