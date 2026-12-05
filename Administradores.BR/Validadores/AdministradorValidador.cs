using Administradores.BR.Interfaces.Validators;
using Administradores.BR.Validadores.Reglas;
using Administradores.Models.Administradores.DTOs;

namespace Administradores.BR.Validadores
{
    /// <summary>
    /// Implementa las validaciones de los datos de los administradores,
    /// incluyendo campos obligatorios, formato del DNI y longitudes máximas.
    /// Las reglas se componen en una <see cref="CadenaDeReglas{T}"/> que se
    /// evalúa en orden y devuelve el primer error encontrado.
    /// </summary>
    public class AdministradorValidador : IAdministradorValidator
    {
        /// <summary>
        /// Datos comunes de un administrador, independientes de si se crea o se edita.
        /// Los textos se guardan ya sin espacios en los extremos, salvo la contraseña,
        /// para que las reglas no tengan que normalizarlos una por una.
        /// </summary>
        private sealed record DatosAdministrador(
            string? Nombre,
            string? Dni,
            string? TipoDni,
            string? Usuario,
            string? Contrasena)
        {
            /// <summary>
            /// Crea los datos quitando los espacios de los extremos de cada texto.
            /// La contraseña se conserva tal como fue ingresada.
            /// </summary>
            public static DatosAdministrador Normalizar(
                string? nombre,
                string? dni,
                string? tipoDni,
                string? usuario,
                string? contrasena)
            {
                return new DatosAdministrador(
                    Recortar(nombre),
                    Recortar(dni),
                    Recortar(tipoDni),
                    Recortar(usuario),
                    contrasena);
            }

            private static string? Recortar(string? valor)
            {
                return valor?.Trim();
            }
        }

        private readonly CadenaDeReglas<DatosAdministrador> _reglas;
        private readonly VersionObligatoriaRegla<EditarAdminDto> _reglaVersion = new(
            a => a.Row_Version,
            "La versión del registro es obligatoria. Recargá la página para obtener los datos actuales.");

        /// <summary>
        /// Inicializa el validador con el conjunto de reglas de un administrador.
        /// El orden de las reglas determina qué error se informa primero:
        /// primero los campos obligatorios, luego el formato del DNI y por último las longitudes.
        /// </summary>
        public AdministradorValidador()
        {
            _reglas = new CadenaDeReglas<DatosAdministrador>(
                ReglasObligatorias()
                    .Concat(ReglasFormatoDni())
                    .Concat(ReglasLongitud())
                    .ToArray());
        }

        private static IRegla<DatosAdministrador>[] ReglasObligatorias()
        {
            return new IRegla<DatosAdministrador>[]
            {
                new CampoObligatorioRegla<DatosAdministrador>(d => d.Nombre, "El nombre y apellido son obligatorios."),
                new CampoObligatorioRegla<DatosAdministrador>(d => d.Dni, "El DNI es obligatorio."),
                new CampoObligatorioRegla<DatosAdministrador>(d => d.TipoDni, "El tipo de DNI es obligatorio."),
                new CampoObligatorioRegla<DatosAdministrador>(d => d.Usuario, "El nombre de usuario es obligatorio."),
                new CampoObligatorioRegla<DatosAdministrador>(d => d.Contrasena, "La contraseña es obligatoria.")
            };
        }

        private static IRegla<DatosAdministrador>[] ReglasFormatoDni()
        {
            return new IRegla<DatosAdministrador>[]
            {
                new SoloDigitosRegla<DatosAdministrador>(d => d.Dni, "El DNI solo puede contener números."),
                new LongitudExactaRegla<DatosAdministrador>(d => d.Dni, 8, "El DNI tiene que contener 8 caracteres.")
            };
        }

        private static IRegla<DatosAdministrador>[] ReglasLongitud()
        {
            return new IRegla<DatosAdministrador>[]
            {
                new LongitudMaximaRegla<DatosAdministrador>(d => d.Nombre, 100, "El nombre y apellido no pueden superar los 100 caracteres."),
                new LongitudMaximaRegla<DatosAdministrador>(d => d.TipoDni, 40, "El tipo de DNI no puede superar los 40 caracteres."),
                new LongitudMaximaRegla<DatosAdministrador>(d => d.Usuario, 30, "El nombre de usuario no puede superar los 30 caracteres."),
                new LongitudMaximaRegla<DatosAdministrador>(d => d.Contrasena, 255, "La contraseña no puede superar los 255 caracteres.")
            };
        }

        /// <inheritdoc />
        public string? ValidarCrear(CrearAdminDto? admin)
        {
            if (admin is null)
                return "Los datos del administrador son obligatorios.";

            return _reglas.Validar(DatosAdministrador.Normalizar(
                admin.Admin_Nom_Ape,
                admin.Admin_DNI,
                admin.Admin_Tipo_DNI,
                admin.Admin_Nom_Usuario,
                admin.Admin_Contra));
        }

        /// <inheritdoc />
        public string? ValidarEditar(EditarAdminDto? admin)
        {
            if (admin is null)
                return "Los datos del administrador son obligatorios.";

            var errorDatos = _reglas.Validar(DatosAdministrador.Normalizar(
                admin.Admin_Nom_Ape,
                admin.Admin_DNI,
                admin.Admin_Tipo_DNI,
                admin.Admin_Nom_Usuario,
                admin.Admin_Contra));

            return errorDatos ?? _reglaVersion.Validar(admin);
        }
    }
}
