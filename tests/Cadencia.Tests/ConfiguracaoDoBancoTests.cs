using Cadencia.Application;
using Xunit;

namespace Cadencia.Tests;

public sealed class ConfiguracaoDoBancoTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ExigirConnectionString_SemValor_FalhaComOrientacao(string? valor)
    {
        var erro = Assert.Throws<InvalidOperationException>(
            () => ConfiguracaoDoBanco.ExigirConnectionString(valor));

        Assert.Contains("ConnectionStrings__DefaultConnection", erro.Message);
    }

    [Fact]
    public void ExigirConnectionString_ComValor_DevolveAparado()
    {
        var valor = "  Host=localhost;Database=cadencia  ";

        Assert.Equal(
            "Host=localhost;Database=cadencia",
            ConfiguracaoDoBanco.ExigirConnectionString(valor));
    }
}
