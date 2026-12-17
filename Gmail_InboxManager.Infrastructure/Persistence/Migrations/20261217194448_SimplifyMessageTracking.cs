using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gmail_InboxManager.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SimplifyMessageTracking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MessageClassifications_GmailAccounts_GmailAccountId",
                table: "MessageClassifications");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageEngagements_GmailAccounts_GmailAccountId",
                table: "MessageEngagements");

            migrationBuilder.DropForeignKey(
                name: "FK_ScheduledCleanups_GmailAccounts_GmailAccountId",
                table: "ScheduledCleanups");

            migrationBuilder.DropTable(
                name: "SenderEngagementDailies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ScheduledCleanups",
                table: "ScheduledCleanups");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MessageEngagements",
                table: "MessageEngagements");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MessageClassifications",
                table: "MessageClassifications");

            migrationBuilder.DropColumn(
                name: "GmailMessageId",
                table: "ScheduledCleanups");

            migrationBuilder.DropColumn(
                name: "GmailMessageId",
                table: "MessageEngagements");

            migrationBuilder.DropColumn(
                name: "EvaluateAfterUtc",
                table: "MessageEngagements");

            migrationBuilder.DropColumn(
                name: "ReadAtUtc",
                table: "MessageEngagements");

            migrationBuilder.DropColumn(
                name: "ReceivedAtUtc",
                table: "MessageEngagements");

            migrationBuilder.DropColumn(
                name: "SenderAddress",
                table: "MessageEngagements");

            migrationBuilder.DropColumn(
                name: "GmailMessageId",
                table: "MessageClassifications");

            migrationBuilder.DropColumn(
                name: "ReasonCode",
                table: "MessageClassifications");

            migrationBuilder.RenameColumn(
                name: "GmailAccountId",
                table: "ScheduledCleanups",
                newName: "TrackedGmailMessageId");

            migrationBuilder.RenameColumn(
                name: "GmailAccountId",
                table: "MessageEngagements",
                newName: "TrackedGmailMessageId");

            migrationBuilder.RenameColumn(
                name: "GmailAccountId",
                table: "MessageClassifications",
                newName: "TrackedGmailMessageId");

            migrationBuilder.AlterColumn<string>(
                name: "SenderEmailAddress",
                table: "SenderRules",
                type: "character varying(320)",
                maxLength: 320,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ScheduledCleanups",
                table: "ScheduledCleanups",
                column: "TrackedGmailMessageId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MessageEngagements",
                table: "MessageEngagements",
                column: "TrackedGmailMessageId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MessageClassifications",
                table: "MessageClassifications",
                column: "TrackedGmailMessageId");

            migrationBuilder.CreateTable(
                name: "TrackedGmailMessages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    GmailAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    GmailMessageId = table.Column<string>(type: "text", nullable: false),
                    SenderAddress = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: false),
                    ReceivedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrackedGmailMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrackedGmailMessages_GmailAccounts_GmailAccountId",
                        column: x => x.GmailAccountId,
                        principalTable: "GmailAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ClassificationWorkItems",
                columns: table => new
                {
                    TrackedGmailMessageId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    AttemptCount = table.Column<int>(type: "integer", nullable: false),
                    NextAttemptAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    FinishedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LastErrorCode = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassificationWorkItems", x => x.TrackedGmailMessageId);
                    table.ForeignKey(
                        name: "FK_ClassificationWorkItems_TrackedGmailMessages_TrackedGmailMe~",
                        column: x => x.TrackedGmailMessageId,
                        principalTable: "TrackedGmailMessages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClassificationWorkItems_Status_NextAttemptAtUtc",
                table: "ClassificationWorkItems",
                columns: new[] { "Status", "NextAttemptAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_TrackedGmailMessages_GmailAccountId_GmailMessageId",
                table: "TrackedGmailMessages",
                columns: new[] { "GmailAccountId", "GmailMessageId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MessageClassifications_TrackedGmailMessages_TrackedGmailMes~",
                table: "MessageClassifications",
                column: "TrackedGmailMessageId",
                principalTable: "TrackedGmailMessages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MessageEngagements_TrackedGmailMessages_TrackedGmailMessage~",
                table: "MessageEngagements",
                column: "TrackedGmailMessageId",
                principalTable: "TrackedGmailMessages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ScheduledCleanups_TrackedGmailMessages_TrackedGmailMessageId",
                table: "ScheduledCleanups",
                column: "TrackedGmailMessageId",
                principalTable: "TrackedGmailMessages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MessageClassifications_TrackedGmailMessages_TrackedGmailMes~",
                table: "MessageClassifications");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageEngagements_TrackedGmailMessages_TrackedGmailMessage~",
                table: "MessageEngagements");

            migrationBuilder.DropForeignKey(
                name: "FK_ScheduledCleanups_TrackedGmailMessages_TrackedGmailMessageId",
                table: "ScheduledCleanups");

            migrationBuilder.DropTable(
                name: "ClassificationWorkItems");

            migrationBuilder.DropTable(
                name: "TrackedGmailMessages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ScheduledCleanups",
                table: "ScheduledCleanups");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MessageEngagements",
                table: "MessageEngagements");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MessageClassifications",
                table: "MessageClassifications");

            migrationBuilder.RenameColumn(
                name: "TrackedGmailMessageId",
                table: "ScheduledCleanups",
                newName: "GmailAccountId");

            migrationBuilder.RenameColumn(
                name: "TrackedGmailMessageId",
                table: "MessageEngagements",
                newName: "GmailAccountId");

            migrationBuilder.RenameColumn(
                name: "TrackedGmailMessageId",
                table: "MessageClassifications",
                newName: "GmailAccountId");

            migrationBuilder.AlterColumn<string>(
                name: "SenderEmailAddress",
                table: "SenderRules",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(320)",
                oldMaxLength: 320);

            migrationBuilder.AddColumn<string>(
                name: "GmailMessageId",
                table: "ScheduledCleanups",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "GmailMessageId",
                table: "MessageEngagements",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "EvaluateAfterUtc",
                table: "MessageEngagements",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ReadAtUtc",
                table: "MessageEngagements",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ReceivedAtUtc",
                table: "MessageEngagements",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<string>(
                name: "SenderAddress",
                table: "MessageEngagements",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "GmailMessageId",
                table: "MessageClassifications",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReasonCode",
                table: "MessageClassifications",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ScheduledCleanups",
                table: "ScheduledCleanups",
                columns: new[] { "GmailAccountId", "GmailMessageId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_MessageEngagements",
                table: "MessageEngagements",
                columns: new[] { "GmailAccountId", "GmailMessageId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_MessageClassifications",
                table: "MessageClassifications",
                columns: new[] { "GmailAccountId", "GmailMessageId" });

            migrationBuilder.CreateTable(
                name: "SenderEngagementDailies",
                columns: table => new
                {
                    GmailAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    SenderEmailAddress = table.Column<string>(type: "text", nullable: false),
                    ReceivedDay = table.Column<DateOnly>(type: "date", nullable: false),
                    EvaluatedMessagesCount = table.Column<int>(type: "integer", nullable: false),
                    MessagesIgnoredCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SenderEngagementDailies", x => new { x.GmailAccountId, x.SenderEmailAddress, x.ReceivedDay });
                    table.CheckConstraint("CK_SenderEngagementDaily_Counts", "\"EvaluatedMessagesCount\" >= 0 AND \"MessagesIgnoredCount\" >= 0 AND \"MessagesIgnoredCount\" <= \"EvaluatedMessagesCount\"");
                    table.ForeignKey(
                        name: "FK_SenderEngagementDailies_GmailAccounts_GmailAccountId",
                        column: x => x.GmailAccountId,
                        principalTable: "GmailAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SenderEngagementDailies_GmailAccountId_ReceivedDay",
                table: "SenderEngagementDailies",
                columns: new[] { "GmailAccountId", "ReceivedDay" });

            migrationBuilder.AddForeignKey(
                name: "FK_MessageClassifications_GmailAccounts_GmailAccountId",
                table: "MessageClassifications",
                column: "GmailAccountId",
                principalTable: "GmailAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MessageEngagements_GmailAccounts_GmailAccountId",
                table: "MessageEngagements",
                column: "GmailAccountId",
                principalTable: "GmailAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ScheduledCleanups_GmailAccounts_GmailAccountId",
                table: "ScheduledCleanups",
                column: "GmailAccountId",
                principalTable: "GmailAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
