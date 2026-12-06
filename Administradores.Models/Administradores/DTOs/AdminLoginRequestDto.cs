using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Administradores.Models.Administradores.DTOs
{
    /// Representa los datos necesarios para realizar la autenticación de un administrador en el sistema.
    public class AdminLoginRequestDto
    {
        /// Nombre de usuario del administrador.
        public string? Usuario { get; set; }
        /// Contraseña del administrador.
        public string? Contrasena { get; set; }
    }
}