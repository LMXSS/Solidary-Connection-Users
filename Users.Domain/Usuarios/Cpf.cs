namespace Users.Domain.Usuarios;

public sealed record Cpf
{
    public string Numero { get; }   // só os 11 dígitos

    private Cpf(string numero) => Numero = numero;

    public static Cpf Criar(string valor)
    {
        // TODO: tirar máscara, exigir 11 dígitos, rejeitar todos iguais,
        //       conferir os 2 dígitos verificadores (módulo 11, está na trilha do metrô)
        throw new NotImplementedException();
    }
}
