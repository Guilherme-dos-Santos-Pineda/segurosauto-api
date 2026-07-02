namespace SegurosAuto.Api.Exceptions;

/// <summary>
/// Recurso inexistente. Convertida em HTTP 404 pelo middleware.
/// </summary>
public class RecursoNaoEncontradoException : Exception
{
    public RecursoNaoEncontradoException(string mensagem) : base(mensagem)
    {
    }
}
