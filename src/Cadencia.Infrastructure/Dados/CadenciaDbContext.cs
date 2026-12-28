using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Cadencia.Infrastructure.Dados;

public sealed class CadenciaDbContext(DbContextOptions<CadenciaDbContext> options)
    : IdentityDbContext<Usuario>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Usuario>(entidade =>
        {
            entidade.Property(u => u.FusoHorario)
                .HasMaxLength(64)
                .IsRequired();
            entidade.Property(u => u.CriadoEm)
                .IsRequired();
        });
    }
}
