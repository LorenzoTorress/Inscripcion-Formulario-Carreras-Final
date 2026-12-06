using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Administradores.Models.Administradores.DTOs;

namespace Administradores.BR.Interfaces.Validators
{
    /// Define las operaciones de validación de los datos de los administradores
    /// para su creación y modificación.
    public interface IAdministradorValidator
    {
        /// Valida los datos necesarios para crear un administrador.
        /// Devuelve:
        /// Un mensaje descriptivo del error si los datos no son válidos;
        /// null si todas las validaciones son satisfactorias.
        public string? ValidarCrear(CrearAdminDto? admin);
        /// Valida los datos necesarios para modificar un administrador existente.
        /// Devuelve:
        /// Un mensaje descriptivo del error si los datos no son válidos;
        /// null si todas las validaciones son satisfactorias.
        public string? ValidarEditar(EditarAdminDto? admin);
    }
}