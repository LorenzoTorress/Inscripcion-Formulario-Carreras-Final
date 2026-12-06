using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Administradores.Models.Exceptions
{
    /// Representa una excepción producida durante una operación de acceso a datos.
    /// Permite conservar la excepción original que provocó el error.
    public class DataAccessException : Exception
    {
        /// Inicializa una nueva instancia de la excepción de acceso a datos.
        public DataAccessException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}