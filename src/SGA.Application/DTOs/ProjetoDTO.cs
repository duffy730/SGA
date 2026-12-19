using static SGA.Domain.Enums.Enumerators;

namespace SGA.Application.DTOs;

public class ProjetoDTO
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string? UrlRepositorio { get; set; }
    public string? UrlNotion { get; set; }
    public string? Stack { get; set; }
    public StatusProjeto Status { get; set; }
    public DateTime DataCriado { get; set; }
    public int TotalTarefas { get; set; }
}
