using System;
namespace Administradores.Models.Exceptions
{
    /// <summary>
    /// Se produce cuando se intenta modificar un registro que fue cambiado (o eliminado)
    /// por otro usuario después de haber sido consultado.
    /// </summary>
    public class ConcurrenciaException : Exception
    {
        /// <summary>
        /// Inicializa una nueva instancia de la excepción de concurrencia.
        /// </summary>
        /// <param name="message">Mensaje que describe el conflicto detectado.</param>
        public ConcurrenciaException(string message)
            : base(message)
        {
        }
    }
}
