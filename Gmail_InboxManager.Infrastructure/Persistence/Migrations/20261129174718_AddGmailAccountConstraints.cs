using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gmail_InboxManager.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddGmailAccountConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "GoogleSubjectId",
                table: "GmailAccounts",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "GmailAddress",
                table: "GmailAccounts",
                type: "character varying(320)",
                maxLength: 320,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.CreateIndex(
                name: "IX_GmailAccounts_GoogleSubjectId",
                table: "GmailAccounts",
                column: "GoogleSubjectId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_GmailAccounts_GoogleSubjectId",
                table: "GmailAccounts");

            migrationBuilder.AlterColumn<string>(
                name: "GoogleSubjectId",
                table: "GmailAccounts",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "GmailAddress",
                table: "GmailAccounts",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(320)",
                oldMaxLength: 320);
        }
    }
}
