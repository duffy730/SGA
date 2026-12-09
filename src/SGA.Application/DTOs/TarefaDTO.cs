using static SGA.Domain.Enums.Enumerators;

namespace SGA.Application.DTOs;

public class TarefaDTO
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public StatusTarefa Status { get; set; }
    public PrioridadeTarefa Prioridade { get; set; }
    public DateTime DataCriado { get; set; }
    public DateTime? DataConcluida { get; set; }
    public int ProjetoId { get; set; }
}
