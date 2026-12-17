using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SGA.Application.DTOs;
using SGA.Application.Services;
using SGA.Domain.Exceptions;
using SGA.Web.Erros;

namespace SGA.Web.Pages.Projetos;

public class CriarModel : PageModel
{
    private readonly ProjetoService _service;
    private readonly CatalogoErros _catalogo;

    public CriarModel(ProjetoService service, CatalogoErros catalogo)
    {
        _service = service;
        _catalogo = catalogo;
    }

    [BindProperty]
    public CriarProjetoDTO Input { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        try
        {
            await _service.CriarAsync(Input);
            TempData["Mensagem"] = "Projeto criado com sucesso.";
            return RedirectToPage("/Index");
        }
        catch (SgaException ex)
        {
            ModelState.AddModelError(string.Empty, _catalogo.Obter(ex.Codigo).Mensagem);
            return Page();
        }
    }
}