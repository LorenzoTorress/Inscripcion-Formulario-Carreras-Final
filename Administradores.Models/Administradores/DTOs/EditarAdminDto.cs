using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Administradores.Models.Administradores.DTOs
{
    /// Representa los datos necesarios para modificar la información de un administrador existente en el sistema.
    public class EditarAdminDto
    {
        /// Nombre y apellido del administrador.
        public string? Admin_Nom_Ape { get; set; }
        /// Número de documento de identidad del administrador.
        public string? Admin_DNI { get; set; }
        /// Tipo de documento de identidad del administrador.
        public string? Admin_Tipo_DNI { get; set; }
        /// Nombre de usuario utilizado para iniciar sesión.
        public string? Admin_Nom_Usuario { get; set; }
        /// Contraseña del administrador.
        public string? Admin_Contra { get; set; }
        /// Versión del registro tal como la recibió el cliente al consultarlo.
        /// Se utiliza para detectar si otro usuario lo modificó mientras se editaba.
        public byte[]? Row_Version { get; set; }
    }
}