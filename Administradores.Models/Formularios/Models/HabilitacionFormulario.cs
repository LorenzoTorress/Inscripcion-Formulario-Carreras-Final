using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Administradores.Models.Formularios.Models
{
    /// Representa una habilitación de formulario de inscripción del sistema.
    public class HabilitacionFormulario
    {
        /// Identificador único del formulario.
        public int ID_Hab_Form { get; set; }
        /// Año correspondiente al período de inscripción.
        public int Hab_Form_Año { get; set; }
        /// Fecha de la cual se habilita el formulario de inscripción.
        public DateTime Hab_Form_Fecha_Inicio { get; set; }
        /// Fecha en la que finaliza el período de inscripción.
        public DateTime Hab_Form_Fecha_Cierre { get; set; }
        /// Estado de la habilitación del formulario, que indica si se encuentra habilitado o deshabilitado.
        public string? Hab_Form_Estado { get; set; }
        /// Versión del registro generada por la base de datos (ROWVERSION). Cambia en cada
        /// modificación y permite detectar ediciones concurrentes.
        public byte[]? Row_Version { get; set; }
    }
}