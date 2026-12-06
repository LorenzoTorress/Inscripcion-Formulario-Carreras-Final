using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Administradores.Models.Results
{
    /// Representa el resultado de una operación del sistema, indicando si fue exitosa
    /// y proporcionando los datos obtenidos o la información del error producido.
    public class Result<T>
    {
        /// Indica si la operación se completó correctamente.
        public bool Success { get; }
        /// Datos obtenidos como resultado de una operación exitosa.
        public T? Data { get; }
        /// Mensaje descriptivo del error, en caso de que la operación haya fallado.
        public string? Error { get; }
        /// Tipo de error producido durante la operación.
        public ErrorType ErrorType { get; }
        /// Inicializa una nueva instancia del resultado con su estado, datos y posible información de error.
        private Result(
            bool success,
            T? data,
            string? error,
            ErrorType errorType)
        {
            Success = success;
            Data = data;
            Error = error;
            ErrorType = errorType;
        }
        /// Crea un resultado que representa una operación exitosa.
        /// Devuelve: Una instancia de <see cref="Result{T}"/> con estado exitoso.
        public static Result<T> Ok(T data)
            => new(true, data, null, ErrorType.None);
        /// Crea un resultado que representa una operación fallida.
        /// Devuelve: Una instancia de <see cref="Result{T}"/> con estado fallido.
        public static Result<T> Fail(
            string error,
            ErrorType errorType)
            => new(false, default, error, errorType);
    }
}