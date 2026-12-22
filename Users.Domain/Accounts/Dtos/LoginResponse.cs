namespace Users.Domain.Accounts.Dtos;

public sealed record LoginResponse(string AccessToken, DateTime ExpiresAtUtc);
