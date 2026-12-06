using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Administradores.Models.Formularios.Models;

namespace Administradores.BR.Interfaces.Repositories
{
    /// Define las operaciones de acceso a datos para gestionar los formularios
    /// de habilitación.
    public interface IHabilitacionFormularioRepository
    {
        /// Obtiene todos los formularios de habilitación registrados.
        /// Devuelve:
        /// Una colección de formularios registrados en el sistema.
        Task<IEnumerable<HabilitacionFormulario>> ListarAsync();

        /// Obtiene los datos actuales de un formulario, incluida su versión de fila.
        /// Devuelve: El formulario, o <see langword="null"/> si no existe.
        Task<HabilitacionFormulario?> ObtenerPorIdAsync(int id);

        /// Registra un nuevo formulario de habilitación.
        /// Devuelve:
        /// Una tarea que representa la operación asíncrona.
        Task CrearAsync(HabilitacionFormulario formulario);

        /// Actualiza los datos de un formulario de habilitación existente.
        /// Devuelve:
        /// Una tarea que representa la operación asíncrona.
        Task EditarAsync(HabilitacionFormulario formulario);

        /// Elimina un formulario de habilitación por su identificador.
        /// Devuelve:
        /// Una tarea que representa la operación asíncrona.
        Task EliminarAsync(int id);
    }
}