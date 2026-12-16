using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SGA.Application.DTOs;
using SGA.Application.Services;
using SGA.Domain.Enums;
using SGA.Domain.Exceptions;
using SGA.Web.Erros;
using static SGA.Domain.Enums.Enumerators;

namespace SGA.Web.Pages.Tarefas;

public class IndexModel : PageModel
{
    private readonly TarefaService _tarefas;
    private readonly ProjetoService _projetos;
    private readonly CatalogoErros _catalogo;

    public IndexModel(TarefaService tarefas, ProjetoService projetos, CatalogoErros catalogo)
    {
        _tarefas = tarefas;
        _projetos = projetos;
        _catalogo = catalogo;
    }

    // Filtros (query string)
    [BindProperty(SupportsGet = true)] public string? Aba { get; set; }          // desenvolvimento | pausados
    [BindProperty(SupportsGet = true)] public string? Situacao { get; set; }     // ativas (padrão) | todas | backlog | progresso | concluida
    [BindProperty(SupportsGet = true)] public string? Prioridade { get; set; }   // alta | media | baixa

    public List<IGrouping<int, TarefaListaDTO>> Grupos { get; private set; } = new();
    public List<ProjetoDTO> Projetos { get; private set; } = new();
    public int Total { get; private set; }

    [BindProperty]
    public CriarTarefaDTO Nova { get; set; } = new();

    public bool AbrirModal { get; private set; }

    [TempData]
    public string? Mensagem { get; set; }

    public async Task OnGetAsync() => await CarregarAsync();

    public async Task<IActionResult> OnPostCriarAsync()
    {
        if (Nova.ProjetoId <= 0)
            ModelState.AddModelError("Nova.ProjetoId", "Escolha um projeto.");

        if (!ModelState.IsValid)
        {
            AbrirModal = true;
            await CarregarAsync();
            return Page();
        }

        try
        {
            await _tarefas.CriarAsync(Nova);
            Mensagem = "Tarefa criada no Backlog.";
        }
        catch (SgaException ex)
        {
            Mensagem = _catalogo.Obter(ex.Codigo).Mensagem;
        }

        return Voltar();
    }

    public async Task<IActionResult> OnPostMoverAsync(int id, StatusTarefa status)
    {
        try { await _tarefas.MoverAsync(id, status); }
        catch (SgaException ex) { Mensagem = _catalogo.Obter(ex.Codigo).Mensagem; }

        return Voltar();
    }

    public async Task<IActionResult> OnPostExcluirAsync(int id)
    {
        try { await _tarefas.ExcluirAsync(id); }
        catch (SgaException ex) { Mensagem = _catalogo.Obter(ex.Codigo).Mensagem; }

        return Voltar();
    }

    private IActionResult Voltar() =>
        RedirectToPage(new { aba = Aba, situacao = Situacao, prioridade = Prioridade });

    private async Task CarregarAsync()
    {
        Projetos = await _projetos.ListarAsync();
        var todas = await _tarefas.ListarTodasAsync();

        IEnumerable<TarefaListaDTO> q = todas;

        q = Aba switch
        {
            "desenvolvimento" => q.Where(t => t.ProjetoStatus == StatusProjeto.EmAndamento),
            "pausados" => q.Where(t => t.ProjetoStatus == StatusProjeto.Pausado),
            _ => q
        };

        q = Situacao switch
        {
            "todas" => q,
            "backlog" => q.Where(t => t.Status == StatusTarefa.Backlog),
            "progresso" => q.Where(t => t.Status == StatusTarefa.EmAndamento),
            "concluida" => q.Where(t => t.Status == StatusTarefa.Concluida),
            _ => q.Where(t => t.Status != StatusTarefa.Concluida) // ativas
        };

        q = Prioridade switch
        {
            "alta" => q.Where(t => t.Prioridade == PrioridadeTarefa.Alta),
            "media" => q.Where(t => t.Prioridade == PrioridadeTarefa.Media),
            "baixa" => q.Where(t => t.Prioridade == PrioridadeTarefa.Baixa),
            _ => q
        };

        var lista = q.ToList();
        Total = lista.Count;

        // Dentro do projeto: em progresso, backlog, concluída; depois maior prioridade
        static int Ordem(StatusTarefa s) => s switch
        {
            StatusTarefa.EmAndamento => 0,
            StatusTarefa.Backlog => 1,
            _ => 2
        };

        Grupos = lista
            .OrderBy(t => t.ProjetoNome)
            .ThenBy(t => Ordem(t.Status))
            .ThenByDescending(t => t.Prioridade)
            .ThenBy(t => t.Id)
            .GroupBy(t => t.ProjetoId)
            .ToList();
    }
}