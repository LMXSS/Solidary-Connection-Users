using System.ComponentModel.DataAnnotations;

namespace Users.Domain.Accounts.Dtos;

public sealed record LoginRequest(
    [property: Required, EmailAddress] string Email,
    [property: Required] string Password);
