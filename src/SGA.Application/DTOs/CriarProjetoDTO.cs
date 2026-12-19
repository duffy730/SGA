using SGA.Application.Validation;
using System.ComponentModel.DataAnnotations;

namespace SGA.Application.DTOs;

public class CriarProjetoDTO
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Descricao { get; set; }

    [Url(ErrorMessage = "Informe uma URL válida.")]
    public string? UrlRepositorio { get; set; }

    [StringLength(200)]
    public string? Stack { get; set; }

    [NotionUrl]
    [StringLength(300)]
    public string? UrlNotion { get; set; }
}
