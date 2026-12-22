using Microsoft.EntityFrameworkCore;
using Users.Domain.Accounts;

namespace Users.Infra;

public sealed class UsersDbContext(DbContextOptions<UsersDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.ApplyConfigurationsFromAssembly(typeof(UsersDbContext).Assembly);
}
