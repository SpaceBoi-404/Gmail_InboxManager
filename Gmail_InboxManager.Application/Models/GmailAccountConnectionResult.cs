namespace Gmail_InboxManager.Application.Models;

public sealed record GmailAccountConnectionResult(
    Guid AccountId,
    string GmailAddress);
