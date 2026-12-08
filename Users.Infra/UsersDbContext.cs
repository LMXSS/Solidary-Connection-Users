using Microsoft.EntityFrameworkCore;
using Users.Domain.Usuarios;

namespace Users.Infra;

public sealed class UsersDbContext(DbContextOptions<UsersDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.ApplyConfigurationsFromAssembly(typeof(UsersDbContext).Assembly);
}