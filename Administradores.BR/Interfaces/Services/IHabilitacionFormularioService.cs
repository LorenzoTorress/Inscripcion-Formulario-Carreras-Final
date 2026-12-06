using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Administradores.Models.Formularios.DTOs;
using Administradores.Models.Formularios.Models;
using Administradores.Models.Results;

namespace Administradores.BR.Interfaces.Services
{

    /// Define las operaciones de negocio para gestionar la habilitación de formularios,
    /// incluyendo su creación, modificación, eliminación y consulta de disponibilidad.
    public interface IHabilitacionFormularioService
    {
        /// Obtiene todos los formularios registrados.
        /// Devuelve:
        /// Un resultado que contiene la colección de formularios si la operación
        /// es exitosa, o un error si ocurre un problema durante la consulta.
        Task<Result<IEnumerable<HabilitacionFormulario>>> GetAllAsync();

        /// Obtiene los datos actuales de un formulario desde la base de datos.
        Task<Result<HabilitacionFormulario>> ObtenerPorIdAsync(int id);

        /// Crea un nuevo formulario después de validar sus datos y comprobar
        /// las restricciones de cantidad y año.
        /// Devuelve:
        /// Un resultado que indica si la creación fue exitosa o contiene
        /// el error producido durante la operación.
        Task<Result<bool>> CrearAsync(CrearHabilitacionFormularioDto data);

        /// Modifica las fechas y el estado de un formulario existente,
        /// validando los datos y las restricciones de habilitación.
        /// Devuelve:
        /// Un resultado que indica si la modificación fue exitosa o contiene
        /// el error producido durante la operación.
        Task<Result<bool>> EditarAsync(int id, EditarHabilitacionFormularioDto data);

        /// Elimina un formulario existente.
        /// Devuelve:
        /// Un resultado que indica si la eliminación fue exitosa o contiene
        /// el error producido durante la operación.
        Task<Result<bool>> EliminarAsync(int id);

        /// Consulta el formulario que se encuentra disponible según su estado
        /// y sus fechas de inicio y cierre.
        /// Devuelve:
        /// Un resultado que contiene el formulario disponible, o un valor nulo
        /// si no se encuentra ninguno, o un error si ocurre un problema durante
        /// la consulta.
        Task<Result<HabilitacionFormulario>> EstaDisponibleAsync();
    }
}