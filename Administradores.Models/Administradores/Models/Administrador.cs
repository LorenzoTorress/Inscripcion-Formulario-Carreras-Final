using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Administradores.Models.Administradores.Models
{
    /// Representa la entidad de un administrador registrado en el sistema.
    public class Administrador
    {
        /// Identificador único del administrador.
        public int ID_Admin { get; set; }
        /// Nombre y apellido del administrador.
        public string Admin_Nom_Ape { get; set; } = string.Empty;
        /// Número de documento de identidad del administrador.
        public string Admin_DNI { get; set; } = string.Empty;
        /// Tipo de documento de identidad del administrador.
        public string Admin_Tipo_DNI { get; set; } = string.Empty;
        /// Nombre de usuario utilizado para iniciar sesión.
        public string Admin_Nom_Usuario { get; set; } = string.Empty;
        /// Contraseña asociada a la cuenta del administrador.
        public string Admin_Contra { get; set; } = string.Empty;
        /// Versión del registro generada por la base de datos (ROWVERSION). Cambia en cada
        /// modificación y permite detectar ediciones concurrentes.
        public byte[]? Row_Version { get; set; }
    }
}