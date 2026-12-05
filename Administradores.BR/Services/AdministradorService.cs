using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Administradores.BR.Interfaces.Repositories;
using Administradores.BR.Interfaces.Services;
using Administradores.BR.Interfaces.Validators;
using Administradores.BR.Validadores.Reglas;
using Administradores.Models.Administradores.DTOs;
using Administradores.Models.Administradores.Models;
using Administradores.Models.Results;

namespace Administradores.BR.Services
{
    /// <summary>
    /// Implementa la lógica de negocio para gestionar administradores,
    /// autenticar usuarios y obtener datos de estudiantes para su exportación.
    /// </summary>
    public class AdministradorService : IAdministradorService
    {
        /// <summary>
        /// Encargado de comprobar los datos de los administradores.
        /// </summary>
        private readonly IAdministradorValidator _validador;
        /// <summary>
        /// Repositorio encargado de acceder y gestionar los datos de los administradores.
        /// </summary>
        private readonly IAdministradorRepository _adminRepository;

        // Restricciones al dar de alta: ningún administrador nuevo puede usar los valores reservados.
        private static readonly CadenaDeReglas<RestriccionAdministrador> _restriccionesAlta = new(
            new UsuarioReservadoRegla("El nombre de usuario \"admin\" está reservado para el super administrador."),
            new DniReservadoRegla("El DNI 00000000 está reservado para el super administrador."));

        // Restricciones al editar: valores reservados para los comunes e inmutabilidad del superadmin.
        private static readonly CadenaDeReglas<RestriccionAdministrador> _restriccionesEdicion = new(
            new UsuarioReservadoRegla("El nombre de usuario admin está reservado."),
            new DniReservadoRegla("El DNI 00000000 está reservado."),
            new DniSuperAdminInmutableRegla(),
            new UsuarioSuperAdminInmutableRegla());

        // Cadenas de responsabilidad: cada regla corta el proceso en la primera que no se cumple.
        private readonly CadenaDeReglasAsync<AltaAdministrador> _reglasAlta;
        private readonly CadenaDeReglasAsync<EdicionAdministrador> _reglasEdicion;
        private readonly CadenaDeReglasAsync<EliminacionAdministrador> _reglasEliminacion;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="AdministradorService"/>.
        /// </summary>
        /// <param name="validador">
        /// Validador encargado de comprobar los datos de los administradores.
        /// </param>
        /// <param name="administradorRepository">
        /// Repositorio encargado de acceder y gestionar los datos de los administradores.
        /// </param>
        public AdministradorService(IAdministradorValidator validador, IAdministradorRepository administradorRepository)
        {
            _validador = validador;
            _adminRepository = administradorRepository;

            _reglasAlta = new CadenaDeReglasAsync<AltaAdministrador>(
                new ReglaSincronaAdaptada<AltaAdministrador, RestriccionAdministrador>(
                    _restriccionesAlta,
                    a => new RestriccionAdministrador(false, a.Dni, a.TipoDni, a.Usuario),
                    ErrorType.Conflict),
                new DniUnicoEnAltaRegla(administradorRepository),
                new UsuarioUnicoEnAltaRegla(administradorRepository));

            _reglasEdicion = new CadenaDeReglasAsync<EdicionAdministrador>(
                new AdministradorExisteRegla<EdicionAdministrador>(administradorRepository, d => d.Id),
                new RestriccionesSuperAdminRegla(administradorRepository, _restriccionesEdicion),
                new DniUnicoEnEdicionRegla(administradorRepository),
                new UsuarioUnicoEnEdicionRegla(administradorRepository));

            _reglasEliminacion = new CadenaDeReglasAsync<EliminacionAdministrador>(
                new AdministradorExisteRegla<EliminacionAdministrador>(administradorRepository, d => d.Id),
                new NoEsSuperAdminRegla<EliminacionAdministrador>(administradorRepository, d => d.Id));
        }

        /// <inheritdoc />
        public Task<Result<IEnumerable<Administrador>>> ListarAsync()
        {
            return OperacionSegura.EjecutarAsync(
                ObtenerListadoAsync,
                "No se pudieron obtener los administradores por un error de persistencia.");
        }

        /// <inheritdoc />
        public async Task<Result<Administrador>> ObtenerPorIdAsync(int id)
        {
            if (id <= 0)
            {
                return Result<Administrador>.Fail(
                    "El ID del administrador no es válido.",
                    ErrorType.Validation);
            }

            return await OperacionSegura.EjecutarAsync(
                () => ConsultarPorIdAsync(id),
                "No se pudo obtener el administrador por un error de persistencia.");
        }

        /// <inheritdoc />
        public async Task<Result<bool>> CrearAsync(CrearAdminDto admin)
        {
            var errorValidacion = _validador.ValidarCrear(admin);

            if (errorValidacion is not null)
            {
                return Result<bool>.Fail(
                    errorValidacion,
                    ErrorType.Validation);
            }

            var datos = new AltaAdministrador(
                admin.Admin_Nom_Ape!.Trim(),
                admin.Admin_DNI!.Trim(),
                admin.Admin_Tipo_DNI!.Trim(),
                admin.Admin_Nom_Usuario!.Trim(),
                admin.Admin_Contra!.Trim());

            return await OperacionSegura.EjecutarAsync(
                () => RegistrarAdministradorAsync(datos),
                "No se pudo crear el administrador por un error de base de datos.");
        }

        /// <inheritdoc />
        public async Task<Result<bool>> EditarAsync(int id, EditarAdminDto admin)
        {
            if (id <= 0)
            {
                return Result<bool>.Fail(
                    "El ID del administrador no es válido.",
                    ErrorType.Validation);
            }

            var errorValidacion = _validador.ValidarEditar(admin);

            if (errorValidacion is not null)
            {
                return Result<bool>.Fail(
                    errorValidacion,
                    ErrorType.Validation);
            }

            var datos = new EdicionAdministrador(
                id,
                admin.Admin_Nom_Ape!.Trim(),
                admin.Admin_DNI!.Trim(),
                admin.Admin_Tipo_DNI!.Trim(),
                admin.Admin_Nom_Usuario!.Trim(),
                admin.Admin_Contra!.Trim(),
                admin.Row_Version);

            return await OperacionSegura.EjecutarAsync(
                () => ModificarAdministradorAsync(datos),
                "No se pudo modificar el administrador por un error de persistencia.");
        }

        /// <inheritdoc />
        public async Task<Result<bool>> EliminarAsync(int id)
        {
            if (id <= 0)
            {
                return Result<bool>.Fail(
                    "El ID del administrador no es válido.",
                    ErrorType.Validation);
            }

            return await OperacionSegura.EjecutarAsync(
                () => BorrarAdministradorAsync(new EliminacionAdministrador(id)),
                "No se pudo eliminar el administrador por un error de persistencia.");
        }

        /// <inheritdoc />
        public async Task<Result<string>> LoguearAsync(string usuario, string contrasena)
        {
            if (string.IsNullOrWhiteSpace(usuario))
            {
                return Result<string>.Fail(
                    "El nombre de usuario es obligatorio.",
                    ErrorType.Validation);
            }

            if (string.IsNullOrWhiteSpace(contrasena))
            {
                return Result<string>.Fail(
                    "La contraseña es obligatoria.",
                    ErrorType.Validation);
            }

            return await OperacionSegura.EjecutarAsync(
                () => VerificarCredencialesAsync(usuario.Trim(), contrasena),
                "No se pudo verificar el acceso por un error de persistencia.");
        }

        /// <inheritdoc />
        public Task<Result<IEnumerable<EstudianteExportacionDto>>> ExportarEstudiantesExcelAsync()
        {
            return OperacionSegura.EjecutarAsync(
                ObtenerEstudiantesParaExportarAsync,
                "No se pudieron obtener los estudiantes para la exportación por un error de persistencia.");
        }

        private async Task<Result<IEnumerable<Administrador>>> ObtenerListadoAsync()
        {
            var administradores = await _adminRepository.ListarAsync();

            return Result<IEnumerable<Administrador>>.Ok(administradores);
        }

        private async Task<Result<Administrador>> ConsultarPorIdAsync(int id)
        {
            var administrador = await _adminRepository.ObtenerPorIdAsync(id);

            if (administrador is null)
            {
                return Result<Administrador>.Fail(
                    "No existe un administrador con el ID indicado.",
                    ErrorType.NotFound);
            }

            return Result<Administrador>.Ok(administrador);
        }

        private async Task<Result<bool>> RegistrarAdministradorAsync(AltaAdministrador datos)
        {
            var falla = await _reglasAlta.ValidarAsync(datos);

            if (falla is not null)
            {
                return Result<bool>.Fail(falla.Mensaje, falla.Tipo);
            }

            await _adminRepository.CrearAsync(new Administrador
            {
                Admin_Nom_Ape = datos.Nombre,
                Admin_DNI = datos.Dni,
                Admin_Tipo_DNI = datos.TipoDni,
                Admin_Nom_Usuario = datos.Usuario,
                Admin_Contra = datos.Contrasena
            });

            return Result<bool>.Ok(true);
        }

        private async Task<Result<bool>> ModificarAdministradorAsync(EdicionAdministrador datos)
        {
            var falla = await _reglasEdicion.ValidarAsync(datos);

            if (falla is not null)
            {
                return Result<bool>.Fail(falla.Mensaje, falla.Tipo);
            }

            await _adminRepository.EditarAsync(new Administrador
            {
                ID_Admin = datos.Id,
                Admin_Nom_Ape = datos.Nombre,
                Admin_DNI = datos.Dni,
                Admin_Tipo_DNI = datos.TipoDni,
                Admin_Nom_Usuario = datos.Usuario,
                Admin_Contra = datos.Contrasena,
                Row_Version = datos.Version
            });

            return Result<bool>.Ok(true);
        }

        private async Task<Result<bool>> BorrarAdministradorAsync(EliminacionAdministrador datos)
        {
            var falla = await _reglasEliminacion.ValidarAsync(datos);

            if (falla is not null)
            {
                return Result<bool>.Fail(falla.Mensaje, falla.Tipo);
            }

            await _adminRepository.EliminarAsync(datos.Id);

            return Result<bool>.Ok(true);
        }

        private async Task<Result<string>> VerificarCredencialesAsync(string usuario, string contrasena)
        {
            var mensaje = await _adminRepository.LoguearAsync(usuario, contrasena);

            if (mensaje.Contains("Logueo exitoso", StringComparison.OrdinalIgnoreCase))
            {
                return Result<string>.Ok(mensaje);
            }

            return Result<string>.Fail("Nombre de usuario o contraseña incorrectos.", ErrorType.Unauthorized);
        }

        private async Task<Result<IEnumerable<EstudianteExportacionDto>>> ObtenerEstudiantesParaExportarAsync()
        {
            var estudiantes = (await _adminRepository.ListarEstudiantesCarrerasInfoAcaAsync()).ToList();

            if (!estudiantes.Any())
            {
                return Result<IEnumerable<EstudianteExportacionDto>>.Fail("No hay inscripciones hechas.", ErrorType.NotFound);
            }

            return Result<IEnumerable<EstudianteExportacionDto>>.Ok(estudiantes);
        }
    }
}
