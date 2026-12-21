namespace Users.Domain.Usuarios;

public sealed class EmailJaCadastradoException(string email)
    : Exception($"O e-mail {email} já está cadastrado.");
