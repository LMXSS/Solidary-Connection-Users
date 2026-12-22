using Microsoft.Extensions.DependencyInjection;
using Users.Domain.Accounts;

namespace Users.Domain;

public static class DependencyInjection
{
    public static IServiceCollection AddDomain(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        return services;
    }
}
