using Administradores.Models.Results;

namespace Administradores.API.Http.ClasesEstrategias
{
    /// <summary>Recurso inexistente: HTTP 404.</summary>
    public sealed class RespuestaErrorConflict : IRespuestaErrorStrategy
    {
        // Qué tipo de error maneja esta estrategia
        public ErrorType Tipo
        {
            get { return ErrorType.Conflict; }
        }

        // Cómo arma la respuesta
        public IResult ConstruirRespuestaError(string? detalle)
        {
            return Results.Problem(
                title: "Conflicto de recursos",
                detail: detalle,
                statusCode: StatusCodes.Status409Conflict);
        }
    }
}