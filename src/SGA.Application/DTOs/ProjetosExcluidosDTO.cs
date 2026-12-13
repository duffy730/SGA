using SGA.Domain.Enums;
using static SGA.Domain.Enums.Enumerators;

namespace SGA.Application.DTOs;

public class ProjetoExcluidoDTO
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public StatusProjeto Status { get; set; }
    public string? Stack { get; set; }
    public DateTime? ExcluidoEm { get; set; }
}

public class TarefaExcluidaDTO
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public PrioridadeTarefa Prioridade { get; set; }
    public int ProjetoId { get; set; }
    public string ProjetoNome { get; set; } = string.Empty;
    public bool ProjetoExcluido { get; set; }
    public DateTime? ExcluidoEm { get; set; }
}

public class LixeiraDTO
{
    public List<ProjetoExcluidoDTO> Projetos { get; set; } = new();
    public List<TarefaExcluidaDTO> Tarefas { get; set; } = new();
    public int Total => Projetos.Count + Tarefas.Count;
}