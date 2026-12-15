using System.Net.Mail;
using Users.Domain.Common;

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

    private Usuario() { }

    public static Usuario CriarDoador(string nomeCompleto, string email, Cpf cpf, string senhaHash)
    {
        if (string.IsNullOrWhiteSpace(nomeCompleto))
            throw new DomainException("Nome completo é obrigatório.");

        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("E-mail é obrigatório.");

        var emailNormalizado = email.Trim().ToLowerInvariant();
        if (!MailAddress.TryCreate(emailNormalizado, out _))
            throw new DomainException("E-mail inválido.");

        ArgumentNullException.ThrowIfNull(cpf);

        if (string.IsNullOrWhiteSpace(senhaHash))
            throw new DomainException("Senha é obrigatória.");

        return new Usuario
        {
            Id = Guid.CreateVersion7(),
            NomeCompleto = nomeCompleto.Trim(),
            Email = emailNormalizado,
            Cpf = cpf,
            SenhaHash = senhaHash,
            Role = Role.Doador,
            CriadoEmUtc = DateTime.UtcNow
        };
    }
}
