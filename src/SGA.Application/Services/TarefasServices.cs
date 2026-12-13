using SGA.Application.DTOs;
using SGA.Application.Interfaces;
using SGA.Domain.Entities;
using SGA.Domain.Exceptions;
using static SGA.Domain.Enums.Enumerators;

namespace SGA.Application.Services;

public class TarefaService
{
    private readonly ITarefaRepository tarefasRepository;
    private readonly IProjetoRepository projetoRepository;

    public TarefaService(ITarefaRepository _tarefasRepository, IProjetoRepository _projetoRepository)
    {
        tarefasRepository = _tarefasRepository;
        projetoRepository = _projetoRepository;
    }

    public async Task<List<TarefaListaDTO>> ListarTodasAsync()
    {
        var tarefas = await tarefasRepository.ListarTodasAsync();

        return tarefas.Select(t => new TarefaListaDTO
        {
            Id = t.Id,
            Titulo = t.Titulo,
            Status = t.Status,
            Prioridade = t.Prioridade,
            ProjetoId = t.ProjetoId,
            ProjetoNome = t.Projeto.Nome,
            ProjetoStatus = t.Projeto.Status
        }).ToList();
    }

    public async Task<List<TarefaDTO>> ListarPorProjetoAsync(int projetoId)
    {
        var tarefas = await tarefasRepository.ListarPorProjetoAsync(projetoId);

        return tarefas.Select(t => new TarefaDTO
        {
            Id = t.Id,
            Titulo = t.Titulo,
            Descricao = t.Descricao,
            Status = t.Status,
            Prioridade = t.Prioridade,
            DataCriado = t.DataCriado,
            DataConcluida = t.DataConcluida,
            ProjetoId = t.ProjetoId
        }).ToList();
    }

    public async Task<TarefaDTO?> ObterPorIdAsync(int id)
    {
        var tarefa = await tarefasRepository.ObterPorIdAsync(id)
            ?? throw new SgaException(CodigosErro.TarefaNaoEncontrada);

        return new TarefaDTO
        {
            Id = tarefa.Id,
            Titulo = tarefa.Titulo,
            Descricao = tarefa.Descricao,
            Status = tarefa.Status,
            Prioridade = tarefa.Prioridade,
            DataCriado = tarefa.DataCriado,
            DataConcluida = tarefa.DataConcluida,
            ProjetoId = tarefa.ProjetoId
        };
    }

    public async Task<int> CriarAsync(CriarTarefaDTO dto)
    {
        _ = await projetoRepository.ObterPorIdAsync(dto.ProjetoId)
            ?? throw new SgaException(CodigosErro.ProjetoNaoEncontrado);

        var tarefa = new TarefaEntitie(
            dto.ProjetoId, 
            dto.Titulo, 
            dto.Descricao, 
            dto.Prioridade);

        await tarefasRepository.AdicionarAsync(tarefa);
        await tarefasRepository.SalvarAsync();

        return tarefa.Id;
    }

    public async Task AtualizarAsync(int id, string titulo, string? descricao, PrioridadeTarefa prioridade)
    {
        var tarefa = await tarefasRepository.ObterPorIdAsync(id)
            ?? throw new SgaException(CodigosErro.TarefaNaoEncontrada);

        tarefa.Atualizar(titulo, descricao, prioridade);
        await tarefasRepository.SalvarAsync();
    }

    public async Task MoverAsync(int id, StatusTarefa novoStatus)
    {
        var tarefa = await tarefasRepository.ObterPorIdAsync(id)
            ?? throw new SgaException(CodigosErro.TarefaNaoEncontrada);

        tarefa.MoverPara(novoStatus);
        await tarefasRepository.SalvarAsync();
    }

    public async Task ExcluirAsync(int id)
    {
        var tarefa = await tarefasRepository.ObterPorIdAsync(id)
            ?? throw new SgaException(CodigosErro.TarefaNaoEncontrada);

        tarefa.Excluir();
        await tarefasRepository.SalvarAsync();
    }
}