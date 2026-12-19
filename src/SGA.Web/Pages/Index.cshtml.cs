using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SGA.Application.DTOs;
using SGA.Application.Services;
using SGA.Application.Validation;
using SGA.Domain.Exceptions;
using SGA.Web.Erros;
using System.ComponentModel.DataAnnotations;
using static SGA.Domain.Enums.Enumerators;

namespace SGA.Web.Pages;

public class IndexModel : PageModel
{
    private readonly ProjetoService _service;
    private readonly CatalogoErros _catalogo;

    public IndexModel(ProjetoService service, CatalogoErros catalogo)
    {
        _service = service;
        _catalogo = catalogo;
    }

    [BindProperty(SupportsGet = true)]
    public string? Filtro { get; set; }

    public int Total { get; private set; }
    public List<ProjetoDTO> Projetos { get; private set; } = new();

    [TempData]
    public string? Mensagem { get; set; }

    [BindProperty]
    public ProjetoInput Form { get; set; } = new();

    public bool AbrirModal { get; private set; }

    public class ProjetoInput
    {
        public int Id { get; set; }   

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, ErrorMessage = "Máximo de 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Máximo de 500 caracteres.")]
        public string? Descricao { get; set; }

        [Url(ErrorMessage = "Informe uma URL válida, começando com http:// ou https://.")]
        [StringLength(300)]
        public string? UrlRepositorio { get; set; }

        [StringLength(200, ErrorMessage = "Máximo de 200 caracteres.")]
        public string? Stack { get; set; }

        [NotionUrl]
        [StringLength(300, ErrorMessage = "Máximo de 300 caracteres.")]
        public string? UrlNotion { get; set; }

        public StatusProjeto Status { get; set; }
    }

    public async Task OnGetAsync() => await CarregarAsync();

    public async Task<IActionResult> OnPostSalvarAsync()
    {
        if (!ModelState.IsValid)
            return await ReabrirAsync();

        try
        {
            if (Form.Id == 0)
            {
                await _service.CriarAsync(new CriarProjetoDTO
                {
                    Nome = Form.Nome,
                    Descricao = Form.Descricao,
                    UrlRepositorio = Form.UrlRepositorio,
                    Stack = Form.Stack,
                    UrlNotion = Form.UrlNotion
                });
                Mensagem = "Projeto criado com sucesso.";
            }
            else
            {
                await _service.EditarAsync(Form.Id, Form.Nome, Form.Descricao,
                                           Form.UrlRepositorio, Form.Stack, 
                                           Form.UrlNotion, Form.Status);
                Mensagem = "Projeto atualizado.";
            }
        }
        catch (SgaException ex)
        {
            ModelState.AddModelError(string.Empty, _catalogo.Obter(ex.Codigo).Mensagem);
            return await ReabrirAsync();
        }

        return RedirectToPage(new { filtro = Filtro });
    }

    public async Task<IActionResult> OnPostExcluirAsync(int id)
    {
        try
        {
            await _service.ExcluirAsync(id);
            Mensagem = "Projeto movido para a lixeira.";
        }
        catch (SgaException ex)
        {
            Mensagem = _catalogo.Obter(ex.Codigo).Mensagem;
        }

        return RedirectToPage(new { filtro = Filtro });
    }

    private async Task<IActionResult> ReabrirAsync()
    {
        AbrirModal = true;
        await CarregarAsync();
        return Page();
    }

    private async Task CarregarAsync()
    {
        var todos = await _service.ListarAsync();
        Total = todos.Count;

        Projetos = Filtro switch
        {
            "andamento" => todos.Where(p => p.Status == StatusProjeto.EmAndamento).ToList(),
            "concluidos" => todos.Where(p => p.Status == StatusProjeto.Concluido).ToList(),
            "pausados" => todos.Where(p => p.Status == StatusProjeto.Pausado).ToList(),
            _ => todos
        };
    }
}