namespace Users.Domain.Accounts;

public sealed record AccessToken(string Token, DateTime ExpiresAtUtc);
