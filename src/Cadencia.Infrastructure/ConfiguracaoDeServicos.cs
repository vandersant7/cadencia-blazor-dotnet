using Cadencia.Application;
using Cadencia.Infrastructure.Dados;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Cadencia.Infrastructure;

public static class ConfiguracaoDeServicos
{
    public static IServiceCollection AdicionarInfraestrutura(
        this IServiceCollection services, string? connectionString)
    {
        var conexao = ConfiguracaoDoBanco.ExigirConnectionString(connectionString);

        services.AddDbContext<CadenciaDbContext>(options =>
            options.UseNpgsql(conexao));

        services.AddIdentityCore<Usuario>(options =>
            {
                options.Password.RequiredLength = PoliticaDeConta.TamanhoMinimoSenha;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Lockout.MaxFailedAccessAttempts = PoliticaDeConta.MaximoTentativasLogin;
                options.Lockout.DefaultLockoutTimeSpan = PoliticaDeConta.DuracaoBloqueio;
                options.Lockout.AllowedForNewUsers = true;
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedAccount = false;
            })
            .AddEntityFrameworkStores<CadenciaDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();

        return services;
    }
}
