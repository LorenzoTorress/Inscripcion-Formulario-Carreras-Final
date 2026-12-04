using Administradores.Models.Results;

namespace Administradores.API.Http
{
    /// <summary>
    /// Extensiones para convertir un <see cref="Result{T}"/> en una respuesta HTTP.
    /// </summary>
    public static class ResultExtensions
    {
        /// <summary>
        /// Si el resultado fue exitoso usa <paramref name="enExito"/>; si falló,
        /// delega en el resolvedor de estrategias de error.
        /// </summary>
        /// <param name="result">Resultado de la operación de negocio.</param>
        /// <param name="resolvedor">Resolvedor de estrategias de error.</param>
        /// <param name="enExito">Función que arma la respuesta cuando la operación fue exitosa.</param>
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
