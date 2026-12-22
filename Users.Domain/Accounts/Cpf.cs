using Users.Domain.Common;

namespace Users.Domain.Accounts;

public sealed record Cpf
{
    public string Number { get; }

    private Cpf(string number) => Number = number;

    public static Cpf Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("CPF é obrigatório.");

        if (value.Any(c => !char.IsAsciiDigit(c) && c is not '.' and not '-' and not ' '))
            throw new DomainException("CPF contém caracteres inválidos.");

        var digits = new string(value.Where(char.IsAsciiDigit).ToArray());

        if (digits.Length != 11)
            throw new DomainException("CPF deve ter 11 dígitos.");

        if (digits.Distinct().Count() == 1)
            throw new DomainException("CPF inválido.");

        if (CalculateCheckDigit(digits, 9) != digits[9] - '0' ||
            CalculateCheckDigit(digits, 10) != digits[10] - '0')
            throw new DomainException("CPF inválido.");

        return new Cpf(digits);
    }

    private static int CalculateCheckDigit(string digits, int length)
    {
        var sum = 0;
        for (var i = 0; i < length; i++)
            sum += (digits[i] - '0') * (length + 1 - i);

        var remainder = sum % 11;
        return remainder < 2 ? 0 : 11 - remainder;
    }

    public override string ToString() => Number;
}
