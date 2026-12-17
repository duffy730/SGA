using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SGA.Application.DTOs;
using SGA.Application.Services;
using SGA.Domain.Enums;
using SGA.Domain.Exceptions;
using SGA.Web.Erros;
using static SGA.Domain.Enums.Enumerators;

namespace SGA.Web.Pages.Quadro;

public class IndexModel : PageModel
{
    private readonly ProjetoService _projetos;
    private readonly TarefaService _tarefas;
    private readonly CatalogoErros _catalogo;

    public IndexModel(ProjetoService projetos, TarefaService tarefas, CatalogoErros catalogo)
    {
        _projetos = projetos;
        _tarefas = tarefas;
        _catalogo = catalogo;
    }

    [BindProperty(SupportsGet = true)]
    public int ProjetoId { get; set; }

    public ProjetoDTO Projeto { get; private set; } = new();
    public List<TarefaDTO> Tarefas { get; private set; } = new();

    [BindProperty]
    public CriarTarefaDTO Nova { get; set; } = new();

    public bool AbrirModal { get; private set; }

    [TempData]
    public string? Mensagem { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        return await CarregarAsync() ? Page() : NotFound();
    }

    public async Task<IActionResult> OnPostCriarAsync()
    {
        Nova.ProjetoId = ProjetoId;

        if (!ModelState.IsValid)
        {
            AbrirModal = true;
            return await CarregarAsync() ? Page() : NotFound();
        }

        try
        {
            await _tarefas.CriarAsync(Nova);
        }
        catch (SgaException ex)
        {
            Mensagem = _catalogo.Obter(ex.Codigo).Mensagem;
        }

        return RedirectToPage(new { projetoId = ProjetoId });
    }

    public async Task<IActionResult> OnPostMoverAsync(int id, StatusTarefa status)
    {
        try
        {
            await _tarefas.MoverAsync(id, status);
        }
        catch (SgaException ex)
        {
            Mensagem = _catalogo.Obter(ex.Codigo).Mensagem;
        }

        return RedirectToPage(new { projetoId = ProjetoId });
    }

    public async Task<IActionResult> OnPostExcluirAsync(int id)
    {
        try
        {
            await _tarefas.ExcluirAsync(id);
        }
        catch (SgaException ex)
        {
            Mensagem = _catalogo.Obter(ex.Codigo).Mensagem;
        }

        return RedirectToPage(new { projetoId = ProjetoId });
    }

    private async Task<bool> CarregarAsync()
    {
        var projeto = await _projetos.ObterPorIdAsync(ProjetoId);
        if (projeto is null) return false;

        Projeto = projeto;
        Tarefas = await _tarefas.ListarPorProjetoAsync(ProjetoId);
        return true;
    }
}