namespace SegurosAuto.Api.Exceptions;

/// <summary>
/// Violação de regra de negócio ou dado inválido. Convertida em HTTP 400 pelo middleware.
/// </summary>
public class RegraDeNegocioException : Exception
{
    public RegraDeNegocioException(string mensagem) : base(mensagem)
    {
    }
}
