using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Administradores.Models.Formularios.DTOs
{
    /// Representa los datos necesarios para modificar una habilitación de formulario de inscripción existente.
    public class EditarHabilitacionFormularioDto
    {
        /// Fecha de la cual se habilita el formulario de inscripción.
        public DateTime Hab_Form_Fecha_Inicio { get; set; }
        /// Fecha en la que finaliza el período de inscripción.
        public DateTime Hab_Form_Fecha_Cierre { get; set; }
        /// Estado actual de la habilitación del formulario, que indica si se encuentra habilitado o deshabilitado.
        public string Hab_Form_Estado { get; set; } = string.Empty;
        /// Versión del registro tal como la recibió el cliente al consultarlo.
        /// Se utiliza para detectar si otro usuario lo modificó mientras se editaba.
        public byte[]? Row_Version { get; set; }
    }
}