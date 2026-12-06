using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Administradores.Models.Formularios.DTOs;

namespace Administradores.BR.Interfaces.Validators
{
    /// Define las validaciones de los datos necesarios para crear y editar
    /// formularios de habilitación.
    public interface IHabilitacionFormularioValidator
    {
        /// Valida los datos necesarios para crear un formulario.
        /// Devuelve:
        /// Un mensaje de error si los datos no son válidos;
        /// null si la validación es exitosa.
        string? ValidarCrear(CrearHabilitacionFormularioDto? data);

        /// Valida los datos necesarios para editar un formulario.
        /// Devuelve:
        /// Un mensaje de error si los datos no son válidos;
        /// null si la validación es exitosa.
        string? ValidarEditar(EditarHabilitacionFormularioDto? data);
    }
}