using Administradores.Models.Formularios.Models;

namespace Administradores.BR.Validadores.Reglas
{
    /// Datos necesarios para evaluar las reglas de alta de un formulario.
    public sealed record AltaFormulario(
        int Anio,
        IReadOnlyCollection<HabilitacionFormulario> Existentes);

    /// Datos necesarios para evaluar las reglas de edición de un formulario.
    public sealed record EdicionFormulario(
        int Id,
        string Estado,
        IReadOnlyCollection<HabilitacionFormulario> Existentes);

    /// Regla que exige que no exista otro formulario para el mismo año.
    public sealed class AnioUnicoRegla : IRegla<AltaFormulario>
    {
        /// <inheritdoc />
        public string? Validar(AltaFormulario datos)
        {
            if (datos.Existentes.Any(f => f.Hab_Form_Año == datos.Anio))
            {
                return "Ya existe un formulario para el año ingresado.";
            }

            return null;
        }
    }

    /// Regla que limita la cantidad máxima de formularios registrados.
    public sealed class LimiteDeFormulariosRegla : IRegla<AltaFormulario>
    {
        /// Cantidad máxima de formularios permitida.
        public const int Maximo = 2;

        /// <inheritdoc />
        public string? Validar(AltaFormulario datos)
        {
            if (datos.Existentes.Count >= Maximo)
            {
                return "No pueden existir más de dos formularios.";
            }

            return null;
        }
    }

    /// Regla que exige que, al habilitar un formulario, no haya otro ya habilitado.
    public sealed class OtroFormularioHabilitadoRegla : IRegla<EdicionFormulario>
    {
        private const string Habilitado = "HABILITADO";

        /// <inheritdoc />
        public string? Validar(EdicionFormulario datos)
        {
            var intentaHabilitar = datos.Estado == Habilitado;

            if (intentaHabilitar && datos.Existentes.Any(f => f.ID_Hab_Form != datos.Id && f.Hab_Form_Estado == Habilitado))
            {
                return "Ya existe otro formulario habilitado.";
            }

            return null;
        }
    }
}
