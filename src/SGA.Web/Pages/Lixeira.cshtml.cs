using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SGA.Application.DTOs;
using SGA.Application.Services;
using SGA.Domain.Exceptions;
using SGA.Web.Erros;

namespace SGA.Web.Pages;

public class LixeiraModel : PageModel
{
    private readonly LixeiraService _service;
    private readonly CatalogoErros _catalogo;

    public LixeiraModel(LixeiraService service, CatalogoErros catalogo)
    {
        _service = service;
        _catalogo = catalogo;
    }

    public LixeiraDTO Lixeira { get; private set; } = new();

    [TempData]
    public string? Mensagem { get; set; }

    public async Task OnGetAsync() => Lixeira = await _service.ObterAsync();

    public Task<IActionResult> OnPostRestaurarProjetoAsync(int id) =>
        Executar(() => _service.RestaurarProjetoAsync(id), "Projeto restaurado.");

    public Task<IActionResult> OnPostRestaurarTarefaAsync(int id) =>
        Executar(() => _service.RestaurarTarefaAsync(id), "Tarefa restaurada.");

    public Task<IActionResult> OnPostExcluirProjetoAsync(int id) =>
        Executar(() => _service.ExcluirProjetoDefinitivamenteAsync(id), "Projeto excluído definitivamente.");

    public Task<IActionResult> OnPostExcluirTarefaAsync(int id) =>
        Executar(() => _service.ExcluirTarefaDefinitivamenteAsync(id), "Tarefa excluída definitivamente.");

    public Task<IActionResult> OnPostEsvaziarAsync() =>
        Executar(() => _service.EsvaziarAsync(), "Lixeira esvaziada.");

    private async Task<IActionResult> Executar(Func<Task> acao, string sucesso)
    {
        try
        {
            await acao();
            Mensagem = sucesso;
        }
        catch (SgaException ex)
        {
            Mensagem = _catalogo.Obter(ex.Codigo).Mensagem;
        }

        return RedirectToPage();
    }
}