using Administradores.Models.Results;

namespace Administradores.API.Http
{
    /// Extensiones para convertir un <see cref="Result{T}"/> en una respuesta HTTP.
    public static class ResultExtensions
    {
        /// Si el resultado fue exitoso usa <paramref name="enExito"/>; si falló,
        /// delega en el resolvedor de estrategias de error.
        public static IResult ToHttpResult<T>(
            this Result<T> result,
            IRespuestaErrorResolvedor resolvedor,
            Func<T?, IResult> enExito)
        {
            if (result.Success)
            {
                return enExito(result.Data);
            }

            return resolvedor.Resolver(result.ErrorType, result.Error);
        }
    }
}
