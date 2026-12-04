using Administradores.Models.Results;

namespace Administradores.API.Http.ClasesEstrategias
{
    /// <summary>Errores de validación: HTTP 400.</summary>
    public sealed class RespuestaErrorValidacion : IRespuestaErrorStrategy
    {
        // Qué tipo de error maneja esta estrategia
        public ErrorType Tipo
        {
            get { return ErrorType.Validation; }
        }

        // Cómo arma la respuesta
        public IResult ConstruirRespuestaError(string? detalle)
        {
            return Results.Problem(
                title: "Error de validación",
                detail: detalle,
                statusCode: StatusCodes.Status400BadRequest);
        }
    }

}