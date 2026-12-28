using Cadencia.Application;
using Xunit;

namespace Cadencia.Tests;

public sealed class PoliticaDeContaTests
{
    [Theory]
    [InlineData("abc1234567", true)]
    [InlineData("senha12345", true)]
    [InlineData("curta1", false)]
    [InlineData("somentesemnumero", false)]
    [InlineData("1234567890", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void SenhaAtendePolitica_ExigeTamanhoLetraENumero(string? senha, bool esperado)
    {
        Assert.Equal(esperado, PoliticaDeConta.SenhaAtendePolitica(senha));
    }

    [Fact]
    public void Bloqueio_TemLimiteEDuracaoDefinidos()
    {
        Assert.Equal(5, PoliticaDeConta.MaximoTentativasLogin);
        Assert.Equal(TimeSpan.FromMinutes(15), PoliticaDeConta.DuracaoBloqueio);
    }

    [Fact]
    public void MensagensDeErro_NaoRevelamSeEmailExiste()
    {
        Assert.DoesNotContain("não cadastrado", PoliticaDeConta.MensagemLoginInvalido);
        Assert.DoesNotContain("não existe", PoliticaDeConta.MensagemLoginInvalido);
        Assert.DoesNotContain("já existe", PoliticaDeConta.MensagemCadastroInvalido);
        Assert.DoesNotContain("já cadastrado", PoliticaDeConta.MensagemCadastroInvalido);
    }
}
