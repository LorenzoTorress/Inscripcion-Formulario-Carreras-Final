using Administradores.Models.Results;
namespace Administradores.API.Http
{
    // Interfaz para resolver respuestas de error según el tipo de error
    public interface IRespuestaErrorResolvedor
    {
        IResult Resolver(ErrorType tipo, string? detalle);
    }
}