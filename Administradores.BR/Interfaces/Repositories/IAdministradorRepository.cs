using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Administradores.Models.Administradores.DTOs;
using Administradores.Models.Administradores.Models;

namespace Administradores.BR.Interfaces.Repositories
{
    /// Define las operaciones de acceso a datos para la gestión de administradores
    /// y la consulta de estudiantes para exportación.
    public interface IAdministradorRepository
    {
        /// Obtiene la lista de administradores registrados en el sistema.
        /// Devuelve: Una colección de administradores registrados.
        Task<IEnumerable<Administrador>> ListarAsync();

        /// Obtiene los datos actuales de un administrador, incluida su versión de fila.
        /// Devuelve: El administrador, o <see langword="null"/> si no existe.
        Task<Administrador?> ObtenerPorIdAsync(int id);

        /// Registra un nuevo administrador en el sistema.
        /// Devuelve: Una tarea que representa la operación asíncrona.
        Task CrearAsync(Administrador admin);

        /// Actualiza los datos de un administrador existente.
        /// Devuelve: Una tarea que representa la operación asíncrona.
        Task EditarAsync(Administrador admin);

        /// Elimina un administrador del sistema mediante su identificador.
        /// Devuelve: Una tarea que representa la operación asíncrona.
        Task EliminarAsync(int id);

        /// Verifica las credenciales de un usuario para iniciar sesión.
        /// Devuelve: Una tarea cuyo resultado contiene el mensaje devuelto por la operación de inicio de sesión.
        Task<string> LoguearAsync(string usuario, string contrasena);

        /// Comprueba si existe un administrador con el DNI y tipo de documento indicados.
        /// Devuelve: <see langword="true"/> si existe un administrador con esos datos; de lo contrario, <see langword="false"/>.
        Task<bool> ExisteDniAsync(string dni, string tipoDni);

        /// Comprueba si existe otro administrador con el DNI y tipo de documento indicados,
        /// excluyendo al administrador especificado.
        /// Devuelve: <see langword="true"/> si existe otro administrador con esos datos; de lo contrario, <see langword="false"/>.
        Task<bool> ExisteDniAsync(string dni, string tipoDni, int idExcluir);

        /// Comprueba si un nombre de usuario ya está registrado.
        /// Devuelve: <see langword="true"/> si el nombre de usuario existe; de lo contrario, <see langword="false"/>.
        Task<bool> ExisteUsuarioAsync(string nombreUsuario);

        /// Comprueba si existe un administrador con el identificador indicado.
        /// Devuelve: <see langword="true"/> si el administrador existe; de lo contrario, <see langword="false"/>.
        Task<bool> ExistePorIdAsync(int id);

        /// Comprueba si un nombre de usuario pertenece a otro administrador,
        /// excluyendo al administrador especificado.
        /// Devuelve: <see langword="true"/> si otro administrador utiliza ese nombre de usuario; de lo contrario, <see langword="false"/>.
        Task<bool> ExisteUsuarioAsync(string nombreUsuario, int idExcluir);

        /// Comprueba si el administrador indicado es el superadministrador.
        /// Devuelve: <see langword="true"/> si el administrador es el superadministrador; de lo contrario, <see langword="false"/>.
        Task<bool> EsSuperAdminAsync(int id);

        /// Obtiene los datos de los estudiantes y sus carreras para la exportación.
        /// Devuelve: Una colección de estudiantes con la información académica necesaria para la exportación.
        Task<IEnumerable<EstudianteExportacionDto>> ListarEstudiantesCarrerasInfoAcaAsync();
    }
}