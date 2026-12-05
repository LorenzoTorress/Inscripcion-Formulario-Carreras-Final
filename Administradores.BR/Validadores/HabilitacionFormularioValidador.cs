using Administradores.BR.Interfaces.Validators;
using Administradores.BR.Validadores.Reglas;
using Administradores.Models.Formularios.DTOs;

namespace Administradores.BR.Validadores
{
    /// <summary>
    /// Implementa las validaciones de los datos de los formularios de habilitación.
    /// Las reglas se componen en cadenas independientes para la creación y la edición,
    /// reutilizando las reglas de fechas y de estado.
    /// </summary>
    public class HabilitacionFormularioValidador : IHabilitacionFormularioValidator
    {
        private static readonly string[] EstadosPermitidos = { "HABILITADO", "DESHABILITADO" };

        private readonly CadenaDeReglas<CrearHabilitacionFormularioDto> _reglasCrear;
        private readonly CadenaDeReglas<EditarHabilitacionFormularioDto> _reglasEditar;

        /// <summary>
        /// Inicializa el validador con las reglas de creación y de edición de un formulario.
        /// </summary>
        public HabilitacionFormularioValidador()
        {
            _reglasCrear = new CadenaDeReglas<CrearHabilitacionFormularioDto>(
                new ValorPositivoRegla<CrearHabilitacionFormularioDto>(d => d.Hab_Form_Año, "El año del formulario no es válido."),
                new FechaObligatoriaRegla<CrearHabilitacionFormularioDto>(d => d.Hab_Form_Fecha_Inicio, "La fecha de inicio es obligatoria."),
                new FechaObligatoriaRegla<CrearHabilitacionFormularioDto>(d => d.Hab_Form_Fecha_Cierre, "La fecha de cierre es obligatoria."),
                new InicioAnteriorACierreRegla<CrearHabilitacionFormularioDto>(
                    d => d.Hab_Form_Fecha_Inicio,
                    d => d.Hab_Form_Fecha_Cierre,
                    "La fecha de inicio debe ser anterior a la fecha de cierre."));

            _reglasEditar = new CadenaDeReglas<EditarHabilitacionFormularioDto>(
                new FechaObligatoriaRegla<EditarHabilitacionFormularioDto>(d => d.Hab_Form_Fecha_Inicio, "La fecha de inicio es obligatoria."),
                new FechaObligatoriaRegla<EditarHabilitacionFormularioDto>(d => d.Hab_Form_Fecha_Cierre, "La fecha de cierre es obligatoria."),
                new InicioAnteriorACierreRegla<EditarHabilitacionFormularioDto>(
                    d => d.Hab_Form_Fecha_Inicio,
                    d => d.Hab_Form_Fecha_Cierre,
                    "La fecha de inicio debe ser anterior a la fecha de cierre."),
                new CampoObligatorioRegla<EditarHabilitacionFormularioDto>(d => d.Hab_Form_Estado, "El estado del formulario es obligatorio."),
                new ValorPermitidoRegla<EditarHabilitacionFormularioDto>(
                    d => d.Hab_Form_Estado,
                    EstadosPermitidos,
                    "El estado debe ser HABILITADO o DESHABILITADO."),
                new VersionObligatoriaRegla<EditarHabilitacionFormularioDto>(
                    d => d.Row_Version,
                    "La versión del registro es obligatoria. Recargá la página para obtener los datos actuales."));
        }

        /// <inheritdoc />
        public string? ValidarCrear(CrearHabilitacionFormularioDto? data)
        {
            if (data is null)
            {
                return "Los datos del formulario son obligatorios.";
            }

            return _reglasCrear.Validar(data);
        }

        /// <inheritdoc />
        public string? ValidarEditar(EditarHabilitacionFormularioDto? data)
        {
            if (data is null)
            {
                return "Los datos del formulario son obligatorios.";
            }

            return _reglasEditar.Validar(data);
        }
    }
}
