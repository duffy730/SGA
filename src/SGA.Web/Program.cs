using System.Diagnostics;
using System.Net;
using Microsoft.EntityFrameworkCore;
using SGA.Application;
using SGA.Infrastructure;
using SGA.Infrastructure.Data;
using SGA.Web.Erros;

namespace SGA.Web;

public class Program
{
    private const string Url = "http://127.0.0.1:5080";

    private static readonly string PastaDados = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SGA");

    public static void Main(string[] args)
    {
        var desenvolvimento = string.Equals(
            Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"),
            "Development", StringComparison.OrdinalIgnoreCase);

        Mutex? mutex = null;

        try
        {
            if (!desenvolvimento)
            {
                // Atalho iniciado de qualquer pasta: usa os arquivos da instalação
                Directory.SetCurrentDirectory(AppContext.BaseDirectory);
                Directory.CreateDirectory(PastaDados);

                mutex = new Mutex(true, @"Local\SGA.Pessoal", out var primeira);
                if (!primeira)
                {
                    AbrirNavegador(); // já está rodando
                    return;
                }
            }

            Executar(args, desenvolvimento);
        }
        catch (Exception ex)
        {
            if (desenvolvimento) throw;

            var log = Path.Combine(PastaDados, "erro.log");
            File.AppendAllText(log, $"{DateTime.Now:u}{Environment.NewLine}{ex}{Environment.NewLine}{Environment.NewLine}");
            Process.Start(new ProcessStartInfo("notepad.exe", $"\"{log}\"") { UseShellExecute = true });
        }
        finally
        {
            mutex?.Dispose();
        }
    }

    private static void Executar(string[] args, bool desenvolvimento)
    {
        var builder = WebApplication.CreateBuilder(args);

        Directory.CreateDirectory(PastaDados);

        if (!desenvolvimento)
        {
            builder.WebHost.UseUrls(Url);

            builder.Configuration.AddJsonFile(
                Path.Combine(PastaDados, "appsettings.user.json"),
                optional: true, reloadOnChange: false);
        }

        // SQLite: configuração com prioridade sobre os demais arquivos.
        builder.Configuration.AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                ["ConnectionStrings:Sga"] =
                    $"Data Source={Path.Combine(PastaDados, "SGA.db")}"
            });


        builder.Services.AddRazorPages();
        builder.Services.AddApplication();
        builder.Services.AddInfrastructure(builder.Configuration);
        builder.Services.AddSingleton<CatalogoErros>();

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            scope.ServiceProvider.GetRequiredService<SgaDbContext>().Database.Migrate();
        }

        if (desenvolvimento)
        {
            app.UseHttpsRedirection();
        }
        else
        {
            app.UseExceptionHandler("/Error");
            app.Lifetime.ApplicationStarted.Register(AbrirNavegador);
        }

        app.UseStaticFiles();
        app.UseRouting();
        app.UseMiddleware<TratamentoErrosMiddleware>();
        app.UseAuthorization();
        app.MapRazorPages();

        // Encerrar o programa pelo botão "Sair" (só da própria máquina, com cabeçalho próprio)
        app.MapPost("/sistema/encerrar", (HttpContext ctx, IHostApplicationLifetime vida) =>
        {
            var local = ctx.Connection.RemoteIpAddress is { } ip && IPAddress.IsLoopback(ip);
            if (!local || !ctx.Request.Headers.ContainsKey("X-SGA"))
                return Results.StatusCode(403);

            vida.StopApplication();
            return Results.Ok();
        });

        app.Run();
    }

    private static void AbrirNavegador()
    {
        try { Process.Start(new ProcessStartInfo(Url) { UseShellExecute = true }); }
        catch { /* sem navegador padrão: o usuário abre o endereço manualmente */ }
    }
}