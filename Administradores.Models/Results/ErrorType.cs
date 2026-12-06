namespace Administradores.Models.Results
{
    /// Define los tipos de errores que pueden producirse durante el procesamiento de las operaciones del sistema.
    public enum ErrorType
    {
        /// Indica que no se produjo ningún error.
        None,
        /// Indica que los datos proporcionados no cumplen con las reglas de validación.
        Validation,
        /// Indica que el recurso solicitado no existe o no fue encontrado.
        NotFound,
        /// Indica que la operación no puede realizarse debido a un conflicto con reglas de negocio del sistema.
        Conflict,
        /// Indica que la solicitud requiere autenticación o que las credenciales proporcionadas no son válidas.
        Unauthorized,
        /// Indica que el usuario autenticado no tiene permisos para realizar la operación solicitada.
        Forbidden,
        /// Indica que se produjo un error inesperado durante el procesamiento de la operación.
        Unexpected
    }
}