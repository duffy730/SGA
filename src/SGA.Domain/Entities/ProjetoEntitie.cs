using SGA.Domain.Enums;
using SGA.Domain.Exceptions;
using SGA.Domain.Validation;
using static SGA.Domain.Enums.Enumerators;

namespace SGA.Domain.Entities;

public class ProjetoEntitie
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; private set; }
    public string? UrlRepositorio { get; private set; }
    public string? Stack { get; private set; }
    public string? UrlNotion { get; private set; }
    public Enumerators.StatusProjeto Status { get; set; }
    public DateTime DataCriado { get; private set; }
    public DateTime? DataExcluido { get; private set; }
    public bool Excluido => DataExcluido.HasValue;

    public ICollection<TarefaEntitie> Tarefas { get; private set; } = new List<TarefaEntitie>();


    private ProjetoEntitie() {
    }

    public ProjetoEntitie(string nome, string? descricao = null,
                          string? urlRepositorio = null, string? stack = null,
                          string? urlNotion = null)
    {
        DefinirNome(nome);
        Descricao = descricao;
        UrlRepositorio = urlRepositorio;
        Stack = stack;
        DefinirUrlNotion(urlNotion);
        Status = StatusProjeto.EmAndamento;
        DataCriado = DateTime.UtcNow;
    }

    public void Atualizar(string nome, string? descricao,
                          string? urlRepositorio, string? stack, 
                          string? urlNotion)
    {
        DefinirNome(nome);
        Descricao = descricao;
        UrlRepositorio = urlRepositorio;
        Stack = stack;
        DefinirUrlNotion(urlNotion);
    }

    private void DefinirUrlNotion(string? url)
    {
        if (!LinkNotion.TentarNormalizar(url, out var normalizado))
            throw new SgaException(CodigosErro.ProjetoNotionUrlInvalida);

        if (normalizado is { Length: > 300 })
            throw new SgaException(CodigosErro.ProjetoNotionUrlMuitoLonga);

        UrlNotion = normalizado;
    }

    public void AlterarStatus(StatusProjeto novoStatus) => Status = novoStatus;

    private void DefinirNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new SgaException(CodigosErro.ProjetoNomeObrigatorio);

        if (nome.Trim().Length > 100)
            throw new SgaException(CodigosErro.ProjetoNomeMuitoLongo);

        Nome = nome.Trim();
    }

    public void Excluir()
    {
        if (Excluido)
            throw new SgaException(CodigosErro.ProjetoJaExcluido);

        DataExcluido = DateTime.UtcNow;
    }

    public void Restaurar()
    {
        if (!Excluido)
            throw new SgaException(CodigosErro.ProjetoNaoEstaExcluido);

        DataExcluido = null;
    }
}
