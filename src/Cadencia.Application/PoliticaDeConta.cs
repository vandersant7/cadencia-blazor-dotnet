namespace Cadencia.Application;

/// <summary>
/// Política de conta do Cadência, em valores puros para ser testável
/// sem Identity: senha, bloqueio por tentativas e mensagens genéricas
/// que não revelam se o e-mail existe.
/// </summary>
public static class PoliticaDeConta
{
    public const int TamanhoMinimoSenha = 10;
    public const int MaximoTentativasLogin = 5;
    public static readonly TimeSpan DuracaoBloqueio = TimeSpan.FromMinutes(15);

    public const string MensagemLoginInvalido =
        "E-mail ou senha inválidos. Confira os dados e tente de novo.";

    public const string MensagemContaBloqueada =
        "Muitas tentativas de login. Aguarde alguns minutos e tente de novo.";

    public const string MensagemCadastroInvalido =
        "Não foi possível concluir o cadastro. Confira os dados e tente de novo.";

    public static bool SenhaAtendePolitica(string? senha) =>
        !string.IsNullOrEmpty(senha)
        && senha.Length >= TamanhoMinimoSenha
        && senha.Any(char.IsLetter)
        && senha.Any(char.IsDigit);
}
