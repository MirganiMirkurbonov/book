using Application.Interfaces.Auth;
using Application.Interfaces.Books;
using Infrastructure.Data;
using Infrastructure.Repositories.Auth;
using Infrastructure.Repositories.Books;
using Infrastructure.Services.Auth;
using Infrastructure.Services.Books;
using Infrastructure.Services.Books.Parsers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        // Auth repositories and services
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtService, JwtService>();

        // Book repositories
        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<IBookPageRepository, BookPageRepository>();

        // Book parsers
        services.AddSingleton<IBookParser, PdfBookParser>();
        services.AddSingleton<IBookParser, EpubBookParser>();
        services.AddSingleton<IBookParser, Fb2BookParser>();
        services.AddSingleton<IBookParser, TxtBookParser>();
        services.AddSingleton<IBookParserFactory, BookParserFactory>();

        return services;
    }
}
