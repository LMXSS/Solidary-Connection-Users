using Users.Domain.Common;

namespace Users.Domain.Usuarios;

public sealed record Cpf
{
    public string Numero { get; }

    private Cpf(string numero) => Numero = numero;

    public static Cpf Criar(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new DomainException("CPF é obrigatório.");

        if (valor.Any(c => !char.IsAsciiDigit(c) && c is not '.' and not '-' and not ' '))
            throw new DomainException("CPF contém caracteres inválidos.");

        var digitos = new string(valor.Where(char.IsAsciiDigit).ToArray());

        if (digitos.Length != 11)
            throw new DomainException("CPF deve ter 11 dígitos.");

        if (digitos.Distinct().Count() == 1)
            throw new DomainException("CPF inválido.");

        if (CalcularDigito(digitos, 9) != digitos[9] - '0' ||
            CalcularDigito(digitos, 10) != digitos[10] - '0')
            throw new DomainException("CPF inválido.");

        return new Cpf(digitos);
    }

    private static int CalcularDigito(string digitos, int quantidade)
    {
        var soma = 0;
        for (var i = 0; i < quantidade; i++)
            soma += (digitos[i] - '0') * (quantidade + 1 - i);

        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }

    public override string ToString() => Numero;
}
