namespace Oficina.Domain.Exceptions;

/// <summary>Lançada quando uma regra de negócio é violada.</summary>
public class RegraNegocioException : Exception
{
    public RegraNegocioException(string mensagem) : base(mensagem) { }
}
