using Microsoft.AspNetCore.Mvc;
using SegurosAuto.Api.Exceptions;

namespace SegurosAuto.Api.Middleware;

/// <summary>
/// Converte exceções de negócio em respostas HTTP padronizadas (ProblemDetails),
/// evitando try/catch repetido nos controllers.
/// </summary>
public class TratamentoDeErrosMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TratamentoDeErrosMiddleware> _logger;

    public TratamentoDeErrosMiddleware(RequestDelegate next, ILogger<TratamentoDeErrosMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (RegraDeNegocioException ex)
        {
            await EscreverProblemaAsync(context, StatusCodes.Status400BadRequest, "Dados inválidos", ex.Message);
        }
        catch (RecursoNaoEncontradoException ex)
        {
            await EscreverProblemaAsync(context, StatusCodes.Status404NotFound, "Não encontrado", ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro não tratado ao processar {Metodo} {Caminho}",
                context.Request.Method, context.Request.Path);

            await EscreverProblemaAsync(context, StatusCodes.Status500InternalServerError,
                "Erro interno", "Ocorreu um erro inesperado. Tente novamente mais tarde.");
        }
    }

    private static Task EscreverProblemaAsync(HttpContext context, int statusCode, string titulo, string detalhe)
    {
        context.Response.StatusCode = statusCode;
        return context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = statusCode,
            Title = titulo,
            Detail = detalhe
        });
    }
}
