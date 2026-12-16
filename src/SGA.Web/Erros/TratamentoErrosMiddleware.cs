using Microsoft.EntityFrameworkCore;
using SGA.Domain.Exceptions;

namespace SGA.Web.Erros;

public class TratamentoErrosMiddleware
{
    private readonly RequestDelegate _next;

    public TratamentoErrosMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, CatalogoErros catalogo)
    {
        try
        {
            await _next(context);
        }
        catch (SgaException ex)
        {
            await Responder(context, catalogo, ex.Codigo);
        }
        catch (DbUpdateConcurrencyException)
        {
            await Responder(context, catalogo, CodigosErro.BancoConflitoConcorrencia);
        }
        catch (DbUpdateException)
        {
            await Responder(context, catalogo, CodigosErro.BancoErroAoSalvar);
        }
    }

    private static async Task Responder(HttpContext context, CatalogoErros catalogo, string codigo)
    {
        var erro = catalogo.Obter(codigo);

        context.Response.StatusCode = erro.Status;
        await context.Response.WriteAsJsonAsync(new { codigo, mensagem = erro.Mensagem });
    }
}