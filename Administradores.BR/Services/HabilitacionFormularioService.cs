using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Administradores.BR.Interfaces.Repositories;
using Administradores.BR.Interfaces.Services;
using Administradores.BR.Interfaces.Validators;
using Administradores.BR.Validadores.Reglas;
using Administradores.Models.Formularios.DTOs;
using Administradores.Models.Formularios.Models;
using Administradores.Models.Results;

namespace Administradores.BR.Services
{
    /// <summary>
    /// Implementa la lógica de negocio para gestionar los formularios,
    /// validar sus datos y consultar su disponibilidad.
    /// </summary>
    public class HabilitacionFormularioService : IHabilitacionFormularioService
    {
        /// <summary>
        /// Repositorio encargado de gestionas los formularios.
        /// </summary>
        private readonly IHabilitacionFormularioRepository _repository;
        /// <summary>
        /// Validador encargado de comprobar los datos de los formularios.
        /// </summary>
        private readonly IHabilitacionFormularioValidator _validador;

        // Cadenas de responsabilidad que dependen de los formularios ya registrados.
        private static readonly CadenaDeReglas<AltaFormulario> _reglasAlta = new(
            new AnioUnicoRegla(),
            new LimiteDeFormulariosRegla());

        private static readonly CadenaDeReglas<EdicionFormulario> _reglasEdicion = new(
            new OtroFormularioHabilitadoRegla());

        /// <summary>
        /// Inicializa una nueva instancia de
        /// <see cref="HabilitacionFormularioService"/>.
        /// </summary>
        /// <param name="repository">
        /// Repositorio encargado de gestionar los formularios.
        /// </param>
        /// <param name="validador">
        /// Validador encargado de comprobar los datos de los formularios.
        /// </param>
        public HabilitacionFormularioService(IHabilitacionFormularioRepository repository, IHabilitacionFormularioValidator validador)
        {
            _repository = repository;
            _validador = validador;
        }

        /// <inheritdoc />
        public Task<Result<IEnumerable<HabilitacionFormulario>>> GetAllAsync()
        {
            return OperacionSegura.EjecutarAsync(
                ObtenerListadoAsync,
                "No se pudieron obtener los formularios por un error de persistencia.");
        }

        /// <inheritdoc />
        public async Task<Result<HabilitacionFormulario>> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
            {
                return Result<HabilitacionFormulario>.Fail(
                    "El ID del formulario no es válido.",
                    ErrorType.Validation);
            }

            return await OperacionSegura.EjecutarAsync(
                () => ConsultarPorIdAsync(id),
                "No se pudo obtener el formulario por un error de persistencia.");
        }

        /// <inheritdoc />
        public async Task<Result<bool>> CrearAsync(CrearHabilitacionFormularioDto data)
        {
            var errorValidacion = _validador.ValidarCrear(data);

            if (errorValidacion is not null)
            {
                return Result<bool>.Fail(
                    errorValidacion,
                    ErrorType.Validation);
            }

            return await OperacionSegura.EjecutarAsync(
                () => RegistrarFormularioAsync(data),
                "No se pudo crear el formulario por un error de persistencia.");
        }

        /// <inheritdoc />
        public async Task<Result<bool>> EditarAsync(int id, EditarHabilitacionFormularioDto data)
        {
            if (id <= 0)
            {
                return Result<bool>.Fail(
                    "El ID del formulario no es válido.",
                    ErrorType.Validation);
            }

            var errorValidacion = _validador.ValidarEditar(data);

            if (errorValidacion is not null)
            {
                return Result<bool>.Fail(
                    errorValidacion,
                    ErrorType.Validation);
            }

            var estado = data.Hab_Form_Estado.Trim().ToUpperInvariant();

            return await OperacionSegura.EjecutarAsync(
                () => ModificarFormularioAsync(id, estado, data),
                "No se pudo modificar el formulario por un error de persistencia.");
        }

        /// <inheritdoc />
        public async Task<Result<bool>> EliminarAsync(int id)
        {
            if (id <= 0)
            {
                return Result<bool>.Fail(
                    "El ID del formulario no es válido.",
                    ErrorType.Validation);
            }

            return await OperacionSegura.EjecutarAsync(
                () => BorrarFormularioAsync(id),
                "No se pudo eliminar el formulario por un error de persistencia.");
        }

        /// <inheritdoc />
        public Task<Result<HabilitacionFormulario>> EstaDisponibleAsync()
        {
            return OperacionSegura.EjecutarAsync(
                BuscarFormularioDisponibleAsync,
                "No se pudo consultar la disponibilidad del formulario por un error de persistencia.");
        }

        private async Task<Result<IEnumerable<HabilitacionFormulario>>> ObtenerListadoAsync()
        {
            var formularios = await _repository.ListarAsync();

            return Result<IEnumerable<HabilitacionFormulario>>.Ok(formularios);
        }

        private async Task<Result<HabilitacionFormulario>> ConsultarPorIdAsync(int id)
        {
            var formulario = await _repository.ObtenerPorIdAsync(id);

            if (formulario is null)
            {
                return Result<HabilitacionFormulario>.Fail(
                    "No existe un formulario con el ID indicado.",
                    ErrorType.NotFound);
            }

            return Result<HabilitacionFormulario>.Ok(formulario);
        }

        private async Task<Result<bool>> RegistrarFormularioAsync(CrearHabilitacionFormularioDto data)
        {
            var formularios = (await _repository.ListarAsync()).ToList();

            var errorReglas = _reglasAlta.Validar(
                new AltaFormulario(data.Hab_Form_Año, formularios));

            if (errorReglas is not null)
            {
                return Result<bool>.Fail(
                    errorReglas,
                    ErrorType.Conflict);
            }

            await _repository.CrearAsync(new HabilitacionFormulario
            {
                Hab_Form_Año = data.Hab_Form_Año,
                Hab_Form_Fecha_Inicio = data.Hab_Form_Fecha_Inicio,
                Hab_Form_Fecha_Cierre = data.Hab_Form_Fecha_Cierre,
                Hab_Form_Estado = "DESHABILITADO"
            });

            return Result<bool>.Ok(true);
        }

        private async Task<Result<bool>> ModificarFormularioAsync(
            int id,
            string estado,
            EditarHabilitacionFormularioDto data)
        {
            var formularios = (await _repository.ListarAsync()).ToList();

            var formularioActual = formularios.FirstOrDefault(f => f.ID_Hab_Form == id);

            if (formularioActual is null)
            {
                return Result<bool>.Fail(
                    "No existe un formulario con el ID indicado.",
                    ErrorType.NotFound);
            }

            var errorReglas = _reglasEdicion.Validar(
                new EdicionFormulario(id, estado, formularios));

            if (errorReglas is not null)
            {
                return Result<bool>.Fail(
                    errorReglas,
                    ErrorType.Conflict);
            }

            await _repository.EditarAsync(new HabilitacionFormulario
            {
                ID_Hab_Form = id,
                Hab_Form_Año = formularioActual.Hab_Form_Año,
                Hab_Form_Fecha_Inicio = data.Hab_Form_Fecha_Inicio,
                Hab_Form_Fecha_Cierre = data.Hab_Form_Fecha_Cierre,
                Hab_Form_Estado = estado,
                Row_Version = data.Row_Version
            });

            return Result<bool>.Ok(true);
        }

        private async Task<Result<bool>> BorrarFormularioAsync(int id)
        {
            var formularios = await _repository.ListarAsync();

            if (!formularios.Any(f => f.ID_Hab_Form == id))
            {
                return Result<bool>.Fail(
                    "No existe un formulario con el ID indicado.",
                    ErrorType.NotFound);
            }

            await _repository.EliminarAsync(id);

            return Result<bool>.Ok(true);
        }

        private async Task<Result<HabilitacionFormulario>> BuscarFormularioDisponibleAsync()
        {
            var formularios = await _repository.ListarAsync();

            var hoy = DateTime.Today;

            var formulario = formularios
                .Where(f => EstaHabilitado(f) || EstaVigente(f, hoy))
                .OrderByDescending(EstaHabilitado)
                .FirstOrDefault();

            // Si no hay ninguno disponible se devuelve un resultado exitoso sin datos.
            return Result<HabilitacionFormulario>.Ok(formulario!);
        }

        private static bool EstaHabilitado(HabilitacionFormulario formulario)
        {
            return string.Equals(formulario.Hab_Form_Estado, "HABILITADO", StringComparison.OrdinalIgnoreCase);
        }

        private static bool EstaVigente(HabilitacionFormulario formulario, DateTime hoy)
        {
            return formulario.Hab_Form_Fecha_Inicio.Date <= hoy && formulario.Hab_Form_Fecha_Cierre.Date >= hoy;
        }
    }
}
