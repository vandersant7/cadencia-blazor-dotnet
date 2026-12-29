using Cadencia.Domain;
using Xunit;

namespace Cadencia.Tests;

public sealed class RelogioDoUsuarioTests
{
    [Fact]
    public void Hoje_UsaFusoDoUsuario_NaoOUtcDoServidor()
    {
        // 02h30 UTC de 28/12 ainda é 23h30 de 27/12 em São Paulo.
        var instante = new DateTimeOffset(2026, 12, 28, 2, 30, 0, TimeSpan.Zero);

        var hoje = RelogioDoUsuario.Hoje(instante, "America/Sao_Paulo");

        Assert.Equal(new DateOnly(2026, 12, 27), hoje);
    }

    [Fact]
    public void Hoje_SemFusoInformado_UsaPadraoSaoPaulo()
    {
        var instante = new DateTimeOffset(2026, 12, 28, 2, 30, 0, TimeSpan.Zero);

        Assert.Equal(new DateOnly(2026, 12, 27), RelogioDoUsuario.Hoje(instante, null));
        Assert.Equal(new DateOnly(2026, 12, 27), RelogioDoUsuario.Hoje(instante, "  "));
    }

    [Fact]
    public void Hoje_FusoInvalido_CaiParaPadraoSemQuebrar()
    {
        var instante = new DateTimeOffset(2026, 12, 28, 2, 30, 0, TimeSpan.Zero);

        Assert.Equal(new DateOnly(2026, 12, 27), RelogioDoUsuario.Hoje(instante, "Fuso/Inexistente"));
    }

    [Fact]
    public void Hoje_OutroFuso_RespeitaDataLocal()
    {
        var instante = new DateTimeOffset(2026, 12, 28, 2, 30, 0, TimeSpan.Zero);

        Assert.Equal(new DateOnly(2026, 12, 28), RelogioDoUsuario.Hoje(instante, "UTC"));
    }
}
