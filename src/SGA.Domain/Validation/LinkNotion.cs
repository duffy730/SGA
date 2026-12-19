namespace SGA.Domain.Validation;

public static class LinkNotion
{
    private static readonly string[] Dominios = { "notion.so", "notion.site", "notion.com" };

    public static bool TentarNormalizar(string? texto, out string? normalizado)
    {
        normalizado = null;

        if (string.IsNullOrWhiteSpace(texto))
            return true;

        var valor = texto.Trim();
        if (!valor.Contains("://"))
            valor = "https://" + valor;

        if (!Uri.TryCreate(valor, UriKind.Absolute, out var uri)) return false;
        if (uri.Scheme != Uri.UriSchemeHttps) return false;
        if (!string.IsNullOrEmpty(uri.UserInfo)) return false;

        var host = uri.Host.ToLowerInvariant();
        var dominioOk = Dominios.Any(d => host == d || host.EndsWith("." + d));
        if (!dominioOk) return false;

        normalizado = valor;
        return true;
    }
}