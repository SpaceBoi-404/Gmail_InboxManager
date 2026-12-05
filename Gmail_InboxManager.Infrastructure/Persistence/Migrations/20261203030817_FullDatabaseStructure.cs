using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gmail_InboxManager.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FullDatabaseStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MessageClassifications",
                columns: table => new
                {
                    GmailAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    GmailMessageId = table.Column<string>(type: "text", nullable: false),
                    Category = table.Column<int>(type: "integer", nullable: false),
                    Confidence = table.Column<decimal>(type: "numeric(4,3)", precision: 4, scale: 3, nullable: false),
                    ReasonCode = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    ClassifiedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ReviewStatus = table.Column<int>(type: "integer", nullable: false),
                    ReviewedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessageClassifications", x => new { x.GmailAccountId, x.GmailMessageId });
                    table.CheckConstraint("CK_MessageClassification_Confidence", "\"Confidence\" >= 0 AND \"Confidence\" <= 1");
                    table.ForeignKey(
                        name: "FK_MessageClassifications_GmailAccounts_GmailAccountId",
                        column: x => x.GmailAccountId,
                        principalTable: "GmailAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MessageEngagements",
                columns: table => new
                {
                    GmailAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    GmailMessageId = table.Column<string>(type: "text", nullable: false),
                    SenderAddress = table.Column<string>(type: "text", nullable: false),
                    ReceivedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    EvaluateAfterUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ReadAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    State = table.Column<int>(type: "integer", nullable: false),
                    EvaluatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessageEngagements", x => new { x.GmailAccountId, x.GmailMessageId });
                    table.ForeignKey(
                        name: "FK_MessageEngagements_GmailAccounts_GmailAccountId",
                        column: x => x.GmailAccountId,
                        principalTable: "GmailAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ScheduledCleanups",
                columns: table => new
                {
                    GmailAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    GmailMessageId = table.Column<string>(type: "text", nullable: false),
                    ScheduledAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ExecuteAfterUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CompletedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScheduledCleanups", x => new { x.GmailAccountId, x.GmailMessageId });
                    table.ForeignKey(
                        name: "FK_ScheduledCleanups_GmailAccounts_GmailAccountId",
                        column: x => x.GmailAccountId,
                        principalTable: "GmailAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.CreateTable(
                name: "SenderRules",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    GmailAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    SenderEmailAddress = table.Column<string>(type: "text", nullable: false),
                    GmailFilterId = table.Column<string>(type: "text", nullable: true),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    DestinationLabelId = table.Column<string>(type: "text", nullable: true),
                    State = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SenderRules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SenderRules_GmailAccounts_GmailAccountId",
                        column: x => x.GmailAccountId,
                        principalTable: "GmailAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SenderEngagementDailies_GmailAccountId_ReceivedDay",
                table: "SenderEngagementDailies",
                columns: new[] { "GmailAccountId", "ReceivedDay" });

            migrationBuilder.CreateIndex(
                name: "IX_SenderRules_GmailAccountId",
                table: "SenderRules",
                column: "GmailAccountId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MessageClassifications");

            migrationBuilder.DropTable(
                name: "MessageEngagements");

            migrationBuilder.DropTable(
                name: "ScheduledCleanups");

            migrationBuilder.DropTable(
                name: "SenderEngagementDailies");

            migrationBuilder.DropTable(
                name: "SenderRules");
        }
    }
}
