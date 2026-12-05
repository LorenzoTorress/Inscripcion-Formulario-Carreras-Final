using Administradores.Models.Exceptions;
using Administradores.Models.Results;

namespace Administradores.BR.Services
{
    /// <summary>
    /// Ejecuta una operación de negocio y traduce las excepciones de la capa de datos
    /// a un <see cref="Result{T}"/>, evitando repetir los mismos bloques try/catch en cada método.
    /// </summary>
    internal static class OperacionSegura
    {
        private const string MensajeConcurrencia =
            "El registro fue modificado por otro usuario mientras se editaba. Recargá la página para ver los datos actuales y volvé a intentar.";

        /// <summary>
        /// Ejecuta la operación y convierte sus excepciones conocidas en resultados fallidos.
        /// </summary>
        /// <typeparam name="T">Tipo de dato del resultado.</typeparam>
        /// <param name="operacion">Operación de negocio a ejecutar.</param>
        /// <param name="mensajePersistencia">Mensaje a informar si falla el acceso a datos.</param>
        /// <returns>
        /// El resultado de la operación; <see cref="ErrorType.Conflict"/> si otro usuario modificó el registro
        /// o <see cref="ErrorType.Unexpected"/> si falló el acceso a datos.
        /// </returns>
        public static async Task<Result<T>> EjecutarAsync<T>(
            Func<Task<Result<T>>> operacion,
            string mensajePersistencia)
        {
            try
            {
                return await operacion();
            }
            catch (ConcurrenciaException)
            {
                return Result<T>.Fail(MensajeConcurrencia, ErrorType.Conflict);
            }
            catch (DataAccessException)
            {
                return Result<T>.Fail(mensajePersistencia, ErrorType.Unexpected);
            }
        }
    }
}
