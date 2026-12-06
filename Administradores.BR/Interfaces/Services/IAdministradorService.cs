using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Administradores.Models.Administradores.DTOs;
using Administradores.Models.Administradores.Models;
using Administradores.Models.Results;

namespace Administradores.BR.Interfaces.Services
{
    /// Define las operaciones de negocio disponibles para gestionar administradores,
    /// autenticar usuarios y consultar datos de estudiantes para su exportación.
    public interface IAdministradorService
    {
        /// Obtiene la lista de administradores registrados en el sistema.
        /// Devuelve:
        /// Un resultado que contiene la colección de administradores si la operación
        /// es exitosa, o información del error si ocurre un problema de persistencia.
        Task<Result<IEnumerable<Administrador>>> ListarAsync();

        /// Obtiene los datos actuales de un administrador desde la base de datos.
        Task<Result<Administrador>> ObtenerPorIdAsync(int id);

        /// Crea un nuevo administrador después de validar sus datos y comprobar
        /// que su DNI y nombre de usuario no estén registrados ni reservados.
        /// Devuelve:
        /// Un resultado que indica si la creación fue exitosa o contiene información
        /// del error producido por validaciones, conflictos o problemas de persistencia.
        Task<Result<bool>> CrearAsync(CrearAdminDto admin);

        /// Modifica los datos de un administrador existente, validando la información,
        /// verificando que el DNI y el nombre de usuario sean únicos y respetando
        /// las restricciones del superadministrador.
        /// Devuelve:
        /// Un resultado que indica si la modificación fue exitosa o contiene información
        /// del error producido por validaciones, un administrador inexistente,
        /// conflictos con los datos o problemas de persistencia.
        Task<Result<bool>> EditarAsync(int id, EditarAdminDto admin);

        /// Elimina un administrador existente, verificando que el identificador sea válido,
        /// que el administrador exista y que no sea el superadministrador.
        /// Devuelve:
        /// Un resultado que indica si la eliminación fue exitosa o contiene información
        /// del error producido por validaciones, un administrador inexistente,
        /// restricciones de eliminación o problemas de persistencia.
        Task<Result<bool>> EliminarAsync(int id);

        /// Verifica las credenciales de un administrador para permitirle iniciar sesión.
        /// Devuelve:
        /// Un resultado que contiene el mensaje de inicio de sesión exitoso si las
        /// credenciales son correctas, o información del error producido por datos
        /// inválidos, credenciales incorrectas o problemas de persistencia.
        Task<Result<string>> LoguearAsync(string usuario, string contrasena);

        /// Obtiene los datos de los estudiantes inscriptos para su exportación a Excel.
        /// Devuelve:
        /// Un resultado que contiene la colección de estudiantes para exportar si existen
        /// inscripciones, o información del error producido si no hay inscripciones
        /// o ocurre un problema de persistencia.
        Task<Result<IEnumerable<EstudianteExportacionDto>>> ExportarEstudiantesExcelAsync();
    }
}