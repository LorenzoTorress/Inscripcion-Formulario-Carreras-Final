namespace Administradores.BR.Validadores.Reglas
{
    /// <summary>
    /// Datos necesarios para evaluar las restricciones sobre el superadministrador
    /// y los valores reservados (usuario "admin" y DNI 00000000).
    /// </summary>
    /// <param name="EsSuperAdmin">Indica si el administrador afectado es el superadministrador.</param>
    /// <param name="Dni">Número de documento, ya normalizado.</param>
    /// <param name="TipoDni">Tipo de documento, ya normalizado.</param>
    /// <param name="Usuario">Nombre de usuario, ya normalizado.</param>
    public sealed record RestriccionAdministrador(
        bool EsSuperAdmin,
        string Dni,
        string TipoDni,
        string Usuario);

    /// <summary>
    /// Constantes de los valores reservados para el superadministrador.
    /// </summary>
    internal static class ValoresReservados
    {
        public const string Usuario = "admin";
        public const string Dni = "00000000";
        public const string TipoDni = "DNI";

        public static bool EsUsuarioReservado(string usuario)
            => string.Equals(usuario, Usuario, StringComparison.OrdinalIgnoreCase);

        public static bool EsDniReservado(string dni, string tipoDni)
            => dni == Dni && string.Equals(tipoDni, TipoDni, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Regla que impide que un administrador común use el nombre de usuario reservado.
    /// </summary>
    public sealed class UsuarioReservadoRegla : IRegla<RestriccionAdministrador>
    {
        private readonly string _mensaje;

        /// <param name="mensaje">Mensaje devuelto cuando se usa el usuario reservado.</param>
        public UsuarioReservadoRegla(string mensaje)
        {
            _mensaje = mensaje;
        }

        /// <inheritdoc />
        public string? Validar(RestriccionAdministrador datos)
        {
            if (!datos.EsSuperAdmin && ValoresReservados.EsUsuarioReservado(datos.Usuario))
            {
                return _mensaje;
            }

            return null;
        }
    }

    /// <summary>
    /// Regla que impide que un administrador común use el DNI reservado.
    /// </summary>
    public sealed class DniReservadoRegla : IRegla<RestriccionAdministrador>
    {
        private readonly string _mensaje;

        /// <param name="mensaje">Mensaje devuelto cuando se usa el DNI reservado.</param>
        public DniReservadoRegla(string mensaje)
        {
            _mensaje = mensaje;
        }

        /// <inheritdoc />
        public string? Validar(RestriccionAdministrador datos)
        {
            if (!datos.EsSuperAdmin && ValoresReservados.EsDniReservado(datos.Dni, datos.TipoDni))
            {
                return _mensaje;
            }

            return null;
        }
    }

    /// <summary>
    /// Regla que impide modificar el DNI y el tipo de DNI del superadministrador.
    /// </summary>
    public sealed class DniSuperAdminInmutableRegla : IRegla<RestriccionAdministrador>
    {
        /// <inheritdoc />
        public string? Validar(RestriccionAdministrador datos)
        {
            if (datos.EsSuperAdmin && !ValoresReservados.EsDniReservado(datos.Dni, datos.TipoDni))
            {
                return "No se puede modificar el DNI ni el tipo de DNI del super administrador.";
            }

            return null;
        }
    }

    /// <summary>
    /// Regla que impide modificar el nombre de usuario del superadministrador.
    /// </summary>
    public sealed class UsuarioSuperAdminInmutableRegla : IRegla<RestriccionAdministrador>
    {
        /// <inheritdoc />
        public string? Validar(RestriccionAdministrador datos)
        {
            if (datos.EsSuperAdmin && !ValoresReservados.EsUsuarioReservado(datos.Usuario))
            {
                return "No se puede modificar el nombre de usuario del super administrador.";
            }

            return null;
        }
    }
}
