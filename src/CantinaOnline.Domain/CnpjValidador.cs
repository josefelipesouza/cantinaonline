namespace CantinaOnline.Domain.ValueObjects;

public static class CnpjValidador
{
    private static readonly int[] Peso1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
    private static readonly int[] Peso2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

    public static string Normalizar(string? cnpj)
        => new string((cnpj ?? string.Empty).Where(char.IsDigit).ToArray());

    public static bool EhValido(string? cnpj)
    {
        var digitos = Normalizar(cnpj);

        if (digitos.Length != 14) return false;

        // 00000000000000, 11111111111111 etc. passam na conta, mas não são válidos
        if (digitos.Distinct().Count() == 1) return false;

        var dv1 = CalcularDigito(digitos, Peso1);
        var dv2 = CalcularDigito(digitos.Substring(0, 12) + dv1, Peso2);

        return digitos[12] - '0' == dv1 && digitos[13] - '0' == dv2;
    }

    private static int CalcularDigito(string digitos, int[] pesos)
    {
        var soma = 0;
        for (var i = 0; i < pesos.Length; i++)
            soma += (digitos[i] - '0') * pesos[i];

        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }
}