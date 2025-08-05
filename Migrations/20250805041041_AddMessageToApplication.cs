using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobBoardPlatform.Migrations
{
    /// <inheritdoc />
    public partial class AddMessageToApplication : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Applications_Users_JobSeekerId",
                table: "Applications");

            migrationBuilder.RenameColumn(
                name: "JobSeekerId",
                table: "Applications",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "CoverLetter",
                table: "Applications",
                newName: "Message");

            migrationBuilder.RenameColumn(
                name: "AppliedOn",
                table: "Applications",
                newName: "AppliedDate");

            migrationBuilder.RenameIndex(
                name: "IX_Applications_JobSeekerId",
                table: "Applications",
                newName: "IX_Applications_UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Applications_Users_UserId",
                table: "Applications",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Applications_Users_UserId",
                table: "Applications");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Applications",
                newName: "JobSeekerId");

            migrationBuilder.RenameColumn(
                name: "Message",
                table: "Applications",
                newName: "CoverLetter");

            migrationBuilder.RenameColumn(
                name: "AppliedDate",
                table: "Applications",
                newName: "AppliedOn");

            migrationBuilder.RenameIndex(
                name: "IX_Applications_UserId",
                table: "Applications",
                newName: "IX_Applications_JobSeekerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Applications_Users_JobSeekerId",
                table: "Applications",
                column: "JobSeekerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
