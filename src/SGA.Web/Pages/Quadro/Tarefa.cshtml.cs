using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SGA.Application.DTOs;
using SGA.Application.Services;
using SGA.Domain.Enums;
using SGA.Domain.Exceptions;
using SGA.Web.Erros;
using System.ComponentModel.DataAnnotations;
using static SGA.Domain.Enums.Enumerators;

namespace SGA.Web.Pages.Quadro;

public class TarefaModel : PageModel
{
    private readonly ProjetoService _projetos;
    private readonly TarefaService _tarefas;
    private readonly CatalogoErros _catalogo;

    public TarefaModel(ProjetoService projetos, TarefaService tarefas, CatalogoErros catalogo)
    {
        _projetos = projetos;
        _tarefas = tarefas;
        _catalogo = catalogo;
    }

    [BindProperty(SupportsGet = true)]
    public int ProjetoId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int Id { get; set; }

    public ProjetoDTO Projeto { get; private set; } = new();
    public TarefaDTO Tarefa { get; private set; } = new();

    [BindProperty]
    public EditarInput Editar { get; set; } = new();

    public bool EditandoComErro { get; private set; }

    [TempData]
    public string? Mensagem { get; set; }

    public class EditarInput
    {
        [Required(ErrorMessage = "O título é obrigatório.")]
        [StringLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Descricao { get; set; }

        public PrioridadeTarefa Prioridade { get; set; } = PrioridadeTarefa.Media;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        if (!await CarregarAsync()) return NotFound();

        Editar = new EditarInput
        {
            Titulo = Tarefa.Titulo,
            Descricao = Tarefa.Descricao,
            Prioridade = Tarefa.Prioridade
        };
        return Page();
    }

    public async Task<IActionResult> OnPostSalvarAsync()
    {
        if (!ModelState.IsValid)
        {
            EditandoComErro = true;
            return await CarregarAsync() ? Page() : NotFound();
        }

        try
        {
            await _tarefas.AtualizarAsync(Id, Editar.Titulo, Editar.Descricao, Editar.Prioridade);
            Mensagem = "Tarefa atualizada.";
        }
        catch (SgaException ex)
        {
            Mensagem = _catalogo.Obter(ex.Codigo).Mensagem;
        }

        return RedirectToPage(new { projetoId = ProjetoId, id = Id });
    }

    public async Task<IActionResult> OnPostMoverAsync(StatusTarefa status)
    {
        try
        {
            await _tarefas.MoverAsync(Id, status);
        }
        catch (SgaException ex)
        {
            Mensagem = _catalogo.Obter(ex.Codigo).Mensagem;
        }

        return RedirectToPage(new { projetoId = ProjetoId, id = Id });
    }

    public async Task<IActionResult> OnPostExcluirAsync()
    {
        try
        {
            await _tarefas.ExcluirAsync(Id);
        }
        catch (SgaException ex)
        {
            Mensagem = _catalogo.Obter(ex.Codigo).Mensagem;
            return RedirectToPage(new { projetoId = ProjetoId, id = Id });
        }

        return RedirectToPage("/Quadro/Index", new { projetoId = ProjetoId });
    }

    private async Task<bool> CarregarAsync()
    {
        var projeto = await _projetos.ObterPorIdAsync(ProjetoId);
        var tarefa = await _tarefas.ObterPorIdAsync(Id);

        if (projeto is null || tarefa is null || tarefa.ProjetoId != ProjetoId)
            return false;

        Projeto = projeto;
        Tarefa = tarefa;
        return true;
    }
}