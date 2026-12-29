namespace Cadencia.Domain;

/// <summary>
/// Calcula a data corrente ("hoje") no fuso do usuário. Prazos e
/// recorrência são datas sem hora; o instante atual entra como
/// parâmetro para a regra ser pura e testável.
/// </summary>
public static class RelogioDoUsuario
{
    public const string FusoPadrao = "America/Sao_Paulo";

    public static DateOnly Hoje(DateTimeOffset instanteUtc, string? fusoHorario)
    {
        var fuso = ResolverFuso(fusoHorario);
        var local = TimeZoneInfo.ConvertTime(instanteUtc, fuso);
        return DateOnly.FromDateTime(local.DateTime);
    }

    public static TimeZoneInfo ResolverFuso(string? fusoHorario)
    {
        if (string.IsNullOrWhiteSpace(fusoHorario))
        {
            return TimeZoneInfo.FindSystemTimeZoneById(FusoPadrao);
        }

        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(fusoHorario.Trim());
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById(FusoPadrao);
        }
        catch (InvalidTimeZoneException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById(FusoPadrao);
        }
    }
}
