using System.ComponentModel.DataAnnotations;
using static SGA.Domain.Enums.Enumerators;

namespace SGA.Application.DTOs;

public class CriarTarefaDTO
{
    public int ProjetoId { get; set; }

    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(150)]
    public string Titulo { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Descricao { get; set; }

    public PrioridadeTarefa Prioridade { get; set; } = PrioridadeTarefa.Media;
}
