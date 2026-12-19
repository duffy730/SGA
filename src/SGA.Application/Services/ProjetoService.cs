using SGA.Application.DTOs;
using SGA.Application.Interfaces;
using SGA.Domain.Entities;
using SGA.Domain.Exceptions;
using static SGA.Domain.Enums.Enumerators;

namespace SGA.Application.Services;

public class ProjetoService
{
    readonly IProjetoRepository _projetoRepository;

    public ProjetoService(IProjetoRepository projetoRepository)
    {
        _projetoRepository = projetoRepository;
    }

    public async Task<List<ProjetoDTO>> ListarAsync()
    {
        var projetos = await _projetoRepository.ListarAsync();

        return projetos.Select(p => new ProjetoDTO
        {
            Id = p.Id,
            Nome = p.Nome,
            Descricao = p.Descricao,
            UrlRepositorio = p.UrlRepositorio,
            UrlNotion = p.UrlNotion,
            Stack = p.Stack,
            Status = p.Status,
            DataCriado = p.DataCriado
        }).ToList();
    }

    public async Task<ProjetoDTO?> ObterPorIdAsync(int id)
    {
        var projeto = await _projetoRepository.ObterPorIdAsync(id)
            ?? throw new SgaException(CodigosErro.ProjetoNaoEncontrado);

        return new ProjetoDTO
        {
            Id = projeto.Id,
            Nome = projeto.Nome,
            Descricao = projeto.Descricao,
            UrlRepositorio = projeto.UrlRepositorio,
            UrlNotion = projeto.UrlNotion,
            Stack = projeto.Stack,
            Status = projeto.Status,
            DataCriado = projeto.DataCriado
        };
    }

    public async Task CriarAsync(CriarProjetoDTO dto)
    {
        if (await _projetoRepository.ExisteNomeAsync(dto.Nome))
            throw new SgaException(CodigosErro.ProjetoNomeDuplicado);

        var projeto = new ProjetoEntitie(
            dto.Nome,
            dto.Descricao,
            dto.UrlRepositorio,
            dto.Stack,
            dto.UrlNotion);

        await _projetoRepository.AdicionarAsync(projeto);
        await _projetoRepository.SalvarAsync();
    }

    public async Task EditarAsync(int id, string nome, string? descricao,
                              string? urlRepositorio, string? stack,
                              string? urlNotion, StatusProjeto status)
    {
        var projeto = await _projetoRepository.ObterPorIdAsync(id)
            ?? throw new SgaException(CodigosErro.ProjetoNaoEncontrado);

        projeto.Atualizar(nome, descricao, urlRepositorio, stack, urlNotion);
        projeto.AlterarStatus(status);

        await _projetoRepository.SalvarAsync();
    }

    public async Task AlterarStatusAsync(int id, StatusProjeto novoStatus)
    {
        var projeto = await _projetoRepository.ObterPorIdAsync(id)
            ?? throw new SgaException(CodigosErro.ProjetoNaoEncontrado);

        projeto.AlterarStatus(novoStatus);
        await _projetoRepository.SalvarAsync();
    }

    public async Task ExcluirAsync(int id)
    {
        var projeto = await _projetoRepository.ObterPorIdAsync(id)
            ?? throw new SgaException(CodigosErro.ProjetoNaoEncontrado);

        projeto.Excluir();
        await _projetoRepository.SalvarAsync();
    }

    public async Task RestaurarAsync(int id)
    {
        var projeto = await _projetoRepository.ObterExcluidoPorIdAsync(id)
            ?? throw new SgaException(CodigosErro.ProjetoExcluidoNaoEncontrado);

        projeto.Restaurar();
        await _projetoRepository.SalvarAsync();
    }

    public async Task<List<ProjetoDTO>> ListarExcluidosAsync()
    {
        var projetos = await _projetoRepository.ListarExcluidosAsync();

        return projetos.Select(p => new ProjetoDTO
        {
            Id = p.Id,
            Nome = p.Nome,
            Descricao = p.Descricao,
            UrlRepositorio = p.UrlRepositorio,
            UrlNotion = p.UrlNotion,
            Stack = p.Stack,
            Status = p.Status,
            DataCriado = p.DataCriado
        }).ToList();
    }

    public async Task<ProjetoDTO?> ObterExcluidoPorIdAsync(int id)
    {
        var projeto = await _projetoRepository.ObterExcluidoPorIdAsync(id)
            ?? throw new SgaException(CodigosErro.ProjetoNaoEncontrado);

        return new ProjetoDTO
        {
            Id = projeto.Id,
            Nome = projeto.Nome,
            Descricao = projeto.Descricao,
            UrlRepositorio = projeto.UrlRepositorio,
            Stack = projeto.Stack,
            Status = projeto.Status,
            DataCriado = projeto.DataCriado
        };
    }
}
