namespace SGA.Domain.Enums;

public class Enumerators
{
    public enum StatusProjeto
    {
        NaoIniciado = 0,
        EmAndamento = 1,
        Concluido = 2,
        Pausado = 3
    }

    public enum StatusTarefa
    {
        Backlog = 0,
        EmAndamento = 1,
        Concluida = 2
    }

    public enum PrioridadeTarefa
    {
        Baixa = 0,
        Media = 1,
        Alta = 2,
        Urgente = 3
    }
}
