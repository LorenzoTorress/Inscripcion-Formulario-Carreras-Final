using Administradores.Models.Exceptions;
using Administradores.Models.Results;

namespace Administradores.BR.Services
{
    /// Ejecuta una operación de negocio y traduce las excepciones de la capa de datos
    /// a un <see cref="Result{T}"/>, evitando repetir los mismos bloques try/catch en cada método.
    internal static class OperacionSegura
    {
        private const string MensajeConcurrencia =
            "El registro fue modificado por otro usuario mientras se editaba. Recargá la página para ver los datos actuales y volvé a intentar.";

        /// Ejecuta la operación y convierte sus excepciones conocidas en resultados fallidos.
        /// Devuelve:
        /// El resultado de la operación; <see cref="ErrorType.Conflict"/> si otro usuario modificó el registro
        /// o <see cref="ErrorType.Unexpected"/> si falló el acceso a datos.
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
