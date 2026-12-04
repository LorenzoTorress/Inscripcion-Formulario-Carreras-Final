using Administradores.Models.Results;

namespace Administradores.API.Http.ClasesEstrategias
{
    /// <summary>Recurso inexistente: HTTP 404.</summary>
    public sealed class RespuestaErrorNoAutorizada : IRespuestaErrorStrategy
    {
        // Qué tipo de error maneja esta estrategia
        public ErrorType Tipo
        {
            get { return ErrorType.Unauthorized; }
        }

        // Cómo arma la respuesta
        public IResult ConstruirRespuestaError(string? detalle)
        {
            return Results.Problem(
                title: "Acceso no autorizado",
                detail: detalle,
                statusCode: StatusCodes.Status401Unauthorized);
        }
    }
}