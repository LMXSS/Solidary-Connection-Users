namespace Users.Domain.Usuarios;

public sealed class Usuario
{
    public Guid Id { get; private set; }
    public string NomeCompleto { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public Cpf Cpf { get; private set; } = null!;
    public string SenhaHash { get; private set; } = null!;
    public Role Role { get; private set; }
    public DateTime CriadoEmUtc { get; private set; }

    private Usuario() { } // EF

    public static Usuario CriarDoador(string nomeCompleto, string email, Cpf cpf, string senhaHash)
    {
        // TODO 1: validar nome (obrigatório, tamanho máximo)
        // TODO 2: validar e normalizar email (trim + lower)
        // TODO 3: senhaHash obrigatório (aqui já chega o hash, nunca a senha)
        // TODO 4: montar com Id novo, Role.Doador e CriadoEmUtc = DateTime.UtcNow
        throw new NotImplementedException();
    }
}
