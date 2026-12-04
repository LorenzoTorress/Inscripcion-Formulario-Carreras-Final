using Administradores.Models.Results;
namespace Administradores.API.Http;
public interface IRespuestaErrorStrategy
{
    // Interfaz para construir respuestas de error según el tipo de error
    ErrorType Tipo { get; }
    IResult ConstruirRespuestaError(string? detalle);
}