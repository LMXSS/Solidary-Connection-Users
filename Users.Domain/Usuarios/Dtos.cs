using System.ComponentModel.DataAnnotations;

namespace Users.Domain.Usuarios;

public sealed record CadastrarDoadorRequest(
    [property: Required] string NomeCompleto,
    [property: Required, EmailAddress] string Email,
    [property: Required] string Cpf,
    [property: Required, MinLength(8)] string Senha);

public sealed record DoadorResponse(Guid Id, string NomeCompleto, string Email);
