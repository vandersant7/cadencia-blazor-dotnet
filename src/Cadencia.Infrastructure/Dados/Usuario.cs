using Cadencia.Domain;
using Microsoft.AspNetCore.Identity;

namespace Cadencia.Infrastructure.Dados;

/// <summary>Usuário do Cadência (Identity). Senha só como hash.</summary>
public sealed class Usuario : IdentityUser
{
    public string FusoHorario { get; set; } = RelogioDoUsuario.FusoPadrao;
    public DateTimeOffset CriadoEm { get; set; } = DateTimeOffset.UtcNow;
}
