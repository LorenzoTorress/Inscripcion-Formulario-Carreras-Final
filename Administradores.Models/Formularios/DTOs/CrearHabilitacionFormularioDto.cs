using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Administradores.Models.Formularios.DTOs
{
    /// Representa los datos necesarios para crear una nueva habilitación de formulario de inscripción.
    public class CrearHabilitacionFormularioDto
    {
        /// Año correspondiente al período de inscripción.
        public int Hab_Form_Año { get; set; }
        /// Fecha de la cual se habilita el formulario de inscripción.
        public DateTime Hab_Form_Fecha_Inicio { get; set; }
        /// Fecha en la que finaliza el período de inscripción.
        public DateTime Hab_Form_Fecha_Cierre { get; set; }
    }
}