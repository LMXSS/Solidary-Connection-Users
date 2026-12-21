using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Users.Domain.Usuarios;

namespace Users.Infra.Usuarios;

public sealed class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.NomeCompleto)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(254);
        builder.HasIndex(u => u.Email)
            .IsUnique();

        builder.Property(u => u.Cpf)
            .HasConversion(cpf => cpf.Numero, valor => Cpf.Criar(valor))
            .IsRequired()
            .HasMaxLength(11);

        builder.Property(u => u.SenhaHash)
            .IsRequired();

        builder.Property(u => u.Role)
            .HasConversion<string>()
            .HasMaxLength(20);
    }
}