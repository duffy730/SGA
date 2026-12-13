using SGA.Domain.Enums;
using static SGA.Domain.Enums.Enumerators;

namespace SGA.Application.DTOs;

public class TarefaListaDTO
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public StatusTarefa Status { get; set; }
    public PrioridadeTarefa Prioridade { get; set; }
    public int ProjetoId { get; set; }
    public string ProjetoNome { get; set; } = string.Empty;
    public StatusProjeto ProjetoStatus { get; set; }
}