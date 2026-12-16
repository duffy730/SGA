using System.Text.Json;

namespace SGA.Web.Erros;

public class ErroInfo
{
    public string Mensagem { get; set; } = string.Empty;
    public int Status { get; set; } = 400;
}

public class CatalogoErros
{
    private readonly Dictionary<string, ErroInfo> _erros;

    private static readonly JsonSerializerOptions Opcoes = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    public CatalogoErros(IWebHostEnvironment env)
    {
        var caminho = Path.Combine(env.ContentRootPath, "erros.json");
        var json = File.ReadAllText(caminho);

        _erros = JsonSerializer.Deserialize<Dictionary<string, ErroInfo>>(json, Opcoes) ?? new();
    }

    public ErroInfo Obter(string codigo) =>
        _erros.TryGetValue(codigo, out var erro)
            ? erro
            : new ErroInfo { Mensagem = "Ocorreu um erro inesperado.", Status = 500 };
}