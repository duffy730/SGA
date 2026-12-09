namespace SGA.Domain.Exceptions;

public class SgaException : Exception
{
    public string Codigo { get; }

    public SgaException(string codigo) : base(codigo)
    {
        Codigo = codigo;
    }
}