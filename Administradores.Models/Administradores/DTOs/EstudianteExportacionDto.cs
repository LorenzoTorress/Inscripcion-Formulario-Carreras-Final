using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Administradores.Models.Administradores.DTOs
{
    /// Representa los datos de un estudiante que se incluyen en la exportación de inscripciones.
    public class EstudianteExportacionDto
    {
        /// Fecha en la que se realizó la inscripción.
        public DateTime FechaInscripcion { get; set; }
        /// Correo electrónico del estudiante.
        public string? CorreoElectronico { get; set; }
        /// Carrera en la que se inscribió el estudiante.
        public string? CarreraInscripta { get; set; }
        /// Nombre y apellido del estudiante.
        public string? NombreApellido { get; set; }
        /// Número de documento de identidad del estudiante.
        public int DNI { get; set; }
        /// Número de teléfono del estudiante.
        public string? Telefono { get; set; }
        /// Fecha de nacimiento del estudiante.
        public DateTime FechaNacimiento { get; set; }
        /// Edad actual del estudiante, calculada al 30 de junio del año en curso.
        public int EdadActual { get; set; }
        /// Dirección de residencia del estudiante.
        public string? Direccion { get; set; }
        /// Información sobre si el estudiante posee titulo o no.
        public string? Posee { get; set; }
        /// Información sobre el título secundario del estudiante.
        public string? TituloSecundario { get; set; }
        /// Año en el que el estudiante egresó del nivel secundario.
        public DateTime AñoEgreso { get; set; }
    }
}