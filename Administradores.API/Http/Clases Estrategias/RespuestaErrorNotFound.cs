using Administradores.Models.Results;

namespace Administradores.API.Http.ClasesEstrategias
{
    /// Recurso inexistente: HTTP 404.
    public sealed class RespuestaErrorNotFound : IRespuestaErrorStrategy
    {
        // Qué tipo de error maneja esta estrategia
        public ErrorType Tipo
        {
            get { return ErrorType.NotFound; }
        }

        // Cómo arma la respuesta
        public IResult ConstruirRespuestaError(string? detalle)
        {
            return Results.Problem(
                title: "Recurso no encontrado",
                detail: detalle,
                statusCode: StatusCodes.Status404NotFound);
        }
    }
}