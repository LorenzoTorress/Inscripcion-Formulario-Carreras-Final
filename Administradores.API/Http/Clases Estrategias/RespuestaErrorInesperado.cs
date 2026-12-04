using Administradores.Models.Results;

namespace Administradores.API.Http.ClasesEstrategias
{
    /// <summary>Recurso inexistente: HTTP 404.</summary>
    public sealed class RespuestaErrorInesperado : IRespuestaErrorStrategy
    {
        // Qué tipo de error maneja esta estrategia
        public ErrorType Tipo
        {
            get { return ErrorType.Unexpected; }
        }

        // Cómo arma la respuesta
        public IResult ConstruirRespuestaError(string? detalle)
        {
            return Results.Problem(
                title: "Ocurrio un error inesperado al procesar la solicitud",
                detail: detalle,
                statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}