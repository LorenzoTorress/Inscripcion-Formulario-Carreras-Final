using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Administradores.Models.Administradores.DTOs
{
    /// <summary>
    /// Representa los datos necesarios para modificar la información de un administrador existente en el sistema.
    /// </summary>
    public class EditarAdminDto
    {
        /// <summary>
        /// Nombre y apellido del administrador.
        /// </summary>
        public string? Admin_Nom_Ape { get; set; }
        /// <summary>
        /// Número de documento de identidad del administrador.
        /// </summary>
        public string? Admin_DNI { get; set; }
        /// <summary>
        /// Tipo de documento de identidad del administrador.
        /// </summary>
        public string? Admin_Tipo_DNI { get; set; }
        /// <summary>
        /// Nombre de usuario utilizado para iniciar sesión.
        /// </summary>
        public string? Admin_Nom_Usuario { get; set; }
        /// <summary>
        /// Contraseña del administrador.
        /// </summary>
        public string? Admin_Contra { get; set; }
        /// <summary>
        /// Versión del registro tal como la recibió el cliente al consultarlo.
        /// Se utiliza para detectar si otro usuario lo modificó mientras se editaba.
        /// </summary>
        public byte[]? Row_Version { get; set; }
    }
}