using SGA.Application.DTOs;
using SGA.Application.Interfaces;
using SGA.Domain.Exceptions;

namespace SGA.Application.Services;

public class LixeiraService
{
    private readonly IProjetoRepository _projetos;
    private readonly ITarefaRepository _tarefas;

    public LixeiraService(IProjetoRepository projetos, ITarefaRepository tarefas)
    {
        _projetos = projetos;
        _tarefas = tarefas;
    }

    public async Task<LixeiraDTO> ObterAsync()
    {
        var projetos = await _projetos.ListarExcluidosAsync();
        var tarefas = await _tarefas.ListarExcluidasAsync();

        return new LixeiraDTO
        {
            Projetos = projetos.Select(p => new ProjetoExcluidoDTO
            {
                Id = p.Id,
                Nome = p.Nome,
                Status = p.Status,
                Stack = p.Stack,
                ExcluidoEm = p.DataExcluido
            }).ToList(),

            Tarefas = tarefas.Select(t => new TarefaExcluidaDTO
            {
                Id = t.Id,
                Titulo = t.Titulo,
                Prioridade = t.Prioridade,
                ProjetoId = t.ProjetoId,
                ProjetoNome = t.Projeto.Nome,
                ProjetoExcluido = t.Projeto.Excluido,
                ExcluidoEm = t.DataExcluido
            }).ToList()
        };
    }

    public async Task RestaurarProjetoAsync(int id)
    {
        var projeto = await _projetos.ObterExcluidoPorIdAsync(id)
            ?? throw new SgaException(CodigosErro.ProjetoExcluidoNaoEncontrado);

        projeto.Restaurar();
        await _projetos.SalvarAsync();
    }

    public async Task RestaurarTarefaAsync(int id)
    {
        var tarefa = await _tarefas.ObterExcluidaPorIdAsync(id)
            ?? throw new SgaException(CodigosErro.TarefaExcluidaNaoEncontrada);

        if (tarefa.Projeto.Excluido)
            throw new SgaException(CodigosErro.TarefaProjetoExcluido);

        tarefa.Restaurar();
        await _tarefas.SalvarAsync();
    }

    public async Task ExcluirProjetoDefinitivamenteAsync(int id)
    {
        var projeto = await _projetos.ObterExcluidoPorIdAsync(id)
            ?? throw new SgaException(CodigosErro.ProjetoExcluidoNaoEncontrado);

        _projetos.Remover(projeto);
        await _projetos.SalvarAsync();
    }

    public async Task ExcluirTarefaDefinitivamenteAsync(int id)
    {
        var tarefa = await _tarefas.ObterExcluidaPorIdAsync(id)
            ?? throw new SgaException(CodigosErro.TarefaExcluidaNaoEncontrada);

        _tarefas.Remover(tarefa);
        await _tarefas.SalvarAsync();
    }

    public async Task EsvaziarAsync()
    {
        foreach (var t in await _tarefas.ListarExcluidasAsync())
            _tarefas.Remover(t);

        foreach (var p in await _projetos.ListarExcluidosAsync())
            _projetos.Remover(p);

        await _projetos.SalvarAsync();
    }
}