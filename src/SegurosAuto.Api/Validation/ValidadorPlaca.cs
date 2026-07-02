using System.Text.RegularExpressions;

namespace SegurosAuto.Api.Validation;

/// <summary>
/// Validação de placa de veículo nos formatos antigo (ABC1234) e Mercosul (ABC1D23).
/// </summary>
public static partial class ValidadorPlaca
{
    [GeneratedRegex("^[A-Z]{3}[0-9]{4}$")]
    private static partial Regex FormatoAntigo();

    [GeneratedRegex("^[A-Z]{3}[0-9][A-Z][0-9]{2}$")]
    private static partial Regex FormatoMercosul();

    /// <summary>
    /// Remove hífen e espaços e converte para maiúsculas (ex.: "abc-1234" vira "ABC1234").
    /// </summary>
    public static string Normalizar(string placa) =>
        placa.Replace("-", "").Replace(" ", "").ToUpperInvariant();

    public static bool EhValida(string placa)
    {
        var normalizada = Normalizar(placa);
        return FormatoAntigo().IsMatch(normalizada) || FormatoMercosul().IsMatch(normalizada);
    }
}
