using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Cadencia.Infrastructure.Dados;

/// <summary>
/// Fábrica para as ferramentas do EF Core (migrations). Lê a connection
/// string do ambiente; o valor de reserva abaixo é apenas um formato
/// válido para gerar migration sem banco, sem credencial real.
/// </summary>
public sealed class CadenciaDbContextFactory : IDesignTimeDbContextFactory<CadenciaDbContext>
{
    public CadenciaDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Host=localhost;Port=5432;Database=cadencia;Username=cadencia;Password=troque-esta-senha";

        var options = new DbContextOptionsBuilder<CadenciaDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new CadenciaDbContext(options);
    }
}
