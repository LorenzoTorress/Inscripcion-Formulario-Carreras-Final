namespace Administradores.BR.Validadores.Reglas
{
    /// Datos necesarios para evaluar las restricciones sobre el superadministrador
    /// y los valores reservados (usuario "admin" y DNI 00000000).
    public sealed record RestriccionAdministrador(
        bool EsSuperAdmin,
        string Dni,
        string TipoDni,
        string Usuario);

    /// Constantes de los valores reservados para el superadministrador.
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

    /// Regla que impide que un administrador común use el nombre de usuario reservado.
    public sealed class UsuarioReservadoRegla : IRegla<RestriccionAdministrador>
    {
        private readonly string _mensaje;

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

    /// Regla que impide que un administrador común use el DNI reservado.
    public sealed class DniReservadoRegla : IRegla<RestriccionAdministrador>
    {
        private readonly string _mensaje;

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

    /// Regla que impide modificar el DNI y el tipo de DNI del superadministrador.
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

    /// Regla que impide modificar el nombre de usuario del superadministrador.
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
