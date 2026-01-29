using Microsoft.Extensions.DependencyInjection;
using pratin_backend.Modules.Users.UseCases.CreateUser;

namespace pratin_backend.Modules.Users;

using Microsoft.EntityFrameworkCore;
using pratin_backend.Shared.Infrastructure.Database;

public static class UsersModule
{
    public static IServiceCollection AddUsersModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IUsersRepository, UsersRepository>();
        services.AddScoped<CreateUserUseCase>();
        
        return services;
    }
}
