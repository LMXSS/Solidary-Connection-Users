using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Users.Domain.Accounts;
using Users.Domain.Common;
using Users.Infra.Accounts;
using Users.Infra.Security;

namespace Users.Infra;

public static class DependencyInjection
{
    public static IServiceCollection AddInfra(this IServiceCollection services, string connectionString, JwtOptions jwtOptions)
    {
        if (Encoding.UTF8.GetByteCount(jwtOptions.Key) < 32)
            throw new InvalidOperationException("Jwt:Key ausente ou com menos de 32 caracteres. Configure via user-secrets ou variável de ambiente Jwt__Key.");

        services.AddDbContext<UsersDbContext>(options => options.UseNpgsql(connectionString));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();

        services.AddSingleton(jwtOptions);
        services.AddSingleton<ITokenGenerator, JwtTokenGenerator>();

        return services;
    }
}
