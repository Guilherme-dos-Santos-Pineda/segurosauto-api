namespace SegurosAuto.Api.Validation;

/// <summary>
/// Validação de CPF e CNPJ pelos dígitos verificadores.
/// </summary>
public static class ValidadorCpfCnpj
{
    /// <summary>
    /// Remove máscara (pontos, traços e barra), mantendo apenas os dígitos.
    /// </summary>
    public static string Normalizar(string documento) =>
        new(documento.Where(char.IsDigit).ToArray());

    public static bool EhValido(string documento)
    {
        var digitos = Normalizar(documento);
        return digitos.Length switch
        {
            11 => CpfValido(digitos),
            14 => CnpjValido(digitos),
            _ => false
        };
    }

    private static bool CpfValido(string cpf)
    {
        // CPFs com todos os dígitos iguais passam no cálculo, mas são inválidos.
        if (cpf.Distinct().Count() == 1)
            return false;

        var dv1 = CalcularDigito(cpf[..9], pesoInicial: 10);
        var dv2 = CalcularDigito(cpf[..10], pesoInicial: 11);

        return cpf[9] - '0' == dv1 && cpf[10] - '0' == dv2;
    }

    private static bool CnpjValido(string cnpj)
    {
        if (cnpj.Distinct().Count() == 1)
            return false;

        int[] pesos1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
        int[] pesos2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

        var dv1 = CalcularDigitoCnpj(cnpj, pesos1);
        var dv2 = CalcularDigitoCnpj(cnpj, pesos2);

        return cnpj[12] - '0' == dv1 && cnpj[13] - '0' == dv2;
    }

    private static int CalcularDigito(string parcial, int pesoInicial)
    {
        var soma = parcial.Select((c, i) => (c - '0') * (pesoInicial - i)).Sum();
        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }

    private static int CalcularDigitoCnpj(string cnpj, int[] pesos)
    {
        var soma = pesos.Select((peso, i) => (cnpj[i] - '0') * peso).Sum();
        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }
}
