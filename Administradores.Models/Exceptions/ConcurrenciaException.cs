using System;
namespace Administradores.Models.Exceptions
{
    /// Se produce cuando se intenta modificar un registro que fue cambiado (o eliminado)
    /// por otro usuario después de haber sido consultado.
    public class ConcurrenciaException : Exception
    {
        /// Inicializa una nueva instancia de la excepción de concurrencia.
        public ConcurrenciaException(string message)
            : base(message)
        {
        }
    }
}
