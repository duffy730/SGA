using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SGA.Application.DTOs;
using SGA.Application.Services;
using SGA.Domain.Enums;
using SGA.Domain.Exceptions;
using SGA.Web.Erros;
using static SGA.Domain.Enums.Enumerators;

namespace SGA.Web.Pages.Quadro;

public class ConcluidasModel : PageModel
{
    private readonly ProjetoService _projetos;
    private readonly TarefaService _tarefas;
    private readonly CatalogoErros _catalogo;

    public ConcluidasModel(ProjetoService projetos, TarefaService tarefas, CatalogoErros catalogo)
    {
        _projetos = projetos;
        _tarefas = tarefas;
        _catalogo = catalogo;
    }

    [BindProperty(SupportsGet = true)]
    public int ProjetoId { get; set; }

    public ProjetoDTO Projeto { get; private set; } = new();
    public List<TarefaDTO> Concluidas { get; private set; } = new();

    [TempData]
    public string? Mensagem { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var projeto = await _projetos.ObterPorIdAsync(ProjetoId);
        if (projeto is null) return NotFound();

        Projeto = projeto;

        var tarefas = await _tarefas.ListarPorProjetoAsync(ProjetoId);
        Concluidas = tarefas
            .Where(t => t.Status == StatusTarefa.Concluida)
            .OrderByDescending(t => t.DataConcluida)
            .ToList();

        return Page();
    }

    public async Task<IActionResult> OnPostReabrirAsync(int id, StatusTarefa status)
    {
        try
        {
            await _tarefas.MoverAsync(id, status);
            Mensagem = "Tarefa reaberta.";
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
}