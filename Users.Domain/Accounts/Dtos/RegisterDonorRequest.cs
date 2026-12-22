using System.ComponentModel.DataAnnotations;

namespace Users.Domain.Accounts.Dtos;

public sealed record RegisterDonorRequest(
    [property: Required] string FullName,
    [property: Required, EmailAddress] string Email,
    [property: Required] string Cpf,
    [property: Required, MinLength(8)] string Password);
