namespace FinanceAPI.Application.UseCases.Auth;

public sealed class InvalidCredentialsException : Exception
{
    public InvalidCredentialsException() : base("Credenciais inválidas.") { }
}
