using System.Net.Mail;
using Users.Domain.Common;

namespace Users.Domain.Accounts;

public sealed class User
{
    public Guid Id { get; private set; }
    public string FullName { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public Cpf Cpf { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public Role Role { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private User() { }

    public static User CreateDonor(string fullName, string email, Cpf cpf, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("Nome completo é obrigatório.");

        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("E-mail é obrigatório.");

        var normalizedEmail = email.Trim().ToLowerInvariant();
        if (!MailAddress.TryCreate(normalizedEmail, out _))
            throw new DomainException("E-mail inválido.");

        ArgumentNullException.ThrowIfNull(cpf);

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("Senha é obrigatória.");

        return new User
        {
            Id = Guid.CreateVersion7(),
            FullName = fullName.Trim(),
            Email = normalizedEmail,
            Cpf = cpf,
            PasswordHash = passwordHash,
            Role = Role.Doador,
            CreatedAtUtc = DateTime.UtcNow
        };
    }
}
