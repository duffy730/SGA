using static SGA.Domain.Enums.Enumerators;

namespace SGA.Domain.Entities;

public class TarefaEntitie
{
    public int Id { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }
    public StatusTarefa Status { get; private set; }
    public PrioridadeTarefa Prioridade { get; private set; }
    public DateTime DataCriado { get; private set; }
    public DateTime? DataConcluida { get; private set; }
    public int ProjetoId { get; private set; }
    public ProjetoEntitie Projeto { get; private set; } = null!;
    public DateTime? DataExcluido { get; private set; }
    public bool Excluido => DataExcluido.HasValue;

    private TarefaEntitie() { 
    }

    public TarefaEntitie(int projetoId, string titulo, string? descricao = null,
                  PrioridadeTarefa prioridade = PrioridadeTarefa.Media)
    {
        ProjetoId = projetoId;
        DefinirTitulo(titulo);
        Descricao = descricao;
        Prioridade = prioridade;
        Status = StatusTarefa.Backlog;
        DataCriado = DateTime.UtcNow;
    }

    public void Atualizar(string titulo, string? descricao, PrioridadeTarefa prioridade)
    {
        DefinirTitulo(titulo);
        Descricao = descricao;
        Prioridade = prioridade;
    }

    public void MoverPara(StatusTarefa novoStatus)
    {
        if (Status == novoStatus) return;

        Status = novoStatus;
        DataConcluida = novoStatus == StatusTarefa.Concluida ? DateTime.UtcNow : null;
    }

    private void DefinirTitulo(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("O título da tarefa é obrigatório.", nameof(titulo));

        Titulo = titulo.Trim();
    }

    public void Excluir()
    {
        if (Excluido) return;
        DataExcluido = DateTime.UtcNow;
    }

    public void Restaurar() => DataExcluido = null;
}