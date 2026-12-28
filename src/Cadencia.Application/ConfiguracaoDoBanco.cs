namespace Cadencia.Application;

/// <summary>
/// A connection string vem só do ambiente (variável
/// ConnectionStrings__DefaultConnection ou segredo de desenvolvimento).
/// Nenhum valor real é versionado no repositório.
/// </summary>
public static class ConfiguracaoDoBanco
{
    public const string NomeConnectionString = "DefaultConnection";

    public static string ExigirConnectionString(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            throw new InvalidOperationException(
                "Connection string não configurada. Defina a variável de ambiente " +
                "ConnectionStrings__DefaultConnection (veja .env.example).");
        }

        return valor.Trim();
    }
}
