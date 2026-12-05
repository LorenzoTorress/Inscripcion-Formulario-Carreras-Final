using Administradores.BR.Interfaces.Repositories;
using Administradores.Models.Results;

namespace Administradores.BR.Validadores.Reglas
{
    /// <summary>
    /// Regla que exige que el administrador indicado exista en la base de datos.
    /// </summary>
    /// <typeparam name="T">Tipo de dato que contiene el identificador.</typeparam>
    public sealed class AdministradorExisteRegla<T> : IReglaAsync<T>
    {
        private readonly IAdministradorRepository _repositorio;
        private readonly Func<T, int> _id;

        /// <param name="repositorio">Repositorio de administradores.</param>
        /// <param name="id">Función que obtiene el identificador a comprobar.</param>
        public AdministradorExisteRegla(IAdministradorRepository repositorio, Func<T, int> id)
        {
            _repositorio = repositorio;
            _id = id;
        }

        /// <inheritdoc />
        public async Task<Falla?> ValidarAsync(T datos)
        {
            if (await _repositorio.ExistePorIdAsync(_id(datos)))
            {
                return null;
            }

            return new Falla("No existe un administrador con el ID indicado.", ErrorType.NotFound);
        }
    }

    /// <summary>
    /// Regla que impide eliminar al superadministrador.
    /// </summary>
    /// <typeparam name="T">Tipo de dato que contiene el identificador.</typeparam>
    public sealed class NoEsSuperAdminRegla<T> : IReglaAsync<T>
    {
        private readonly IAdministradorRepository _repositorio;
        private readonly Func<T, int> _id;

        /// <param name="repositorio">Repositorio de administradores.</param>
        /// <param name="id">Función que obtiene el identificador a comprobar.</param>
        public NoEsSuperAdminRegla(IAdministradorRepository repositorio, Func<T, int> id)
        {
            _repositorio = repositorio;
            _id = id;
        }

        /// <inheritdoc />
        public async Task<Falla?> ValidarAsync(T datos)
        {
            if (await _repositorio.EsSuperAdminAsync(_id(datos)))
            {
                return new Falla("El superadministrador no puede ser eliminado.", ErrorType.Conflict);
            }

            return null;
        }
    }

    /// <summary>
    /// Regla que consulta si el administrador editado es el superadministrador y
    /// aplica las restricciones sobre los valores reservados.
    /// </summary>
    public sealed class RestriccionesSuperAdminRegla : IReglaAsync<EdicionAdministrador>
    {
        private readonly IAdministradorRepository _repositorio;
        private readonly CadenaDeReglas<RestriccionAdministrador> _restricciones;

        /// <param name="repositorio">Repositorio de administradores.</param>
        /// <param name="restricciones">Cadena síncrona con las restricciones a aplicar.</param>
        public RestriccionesSuperAdminRegla(
            IAdministradorRepository repositorio,
            CadenaDeReglas<RestriccionAdministrador> restricciones)
        {
            _repositorio = repositorio;
            _restricciones = restricciones;
        }

        /// <inheritdoc />
        public async Task<Falla?> ValidarAsync(EdicionAdministrador datos)
        {
            var esSuperAdmin = await _repositorio.EsSuperAdminAsync(datos.Id);

            var mensaje = _restricciones.Validar(
                new RestriccionAdministrador(esSuperAdmin, datos.Dni, datos.TipoDni, datos.Usuario));

            if (mensaje is null)
            {
                return null;
            }

            return new Falla(mensaje, ErrorType.Conflict);
        }
    }

    /// <summary>
    /// Regla que exige que el DNI y su tipo no estén registrados al dar de alta.
    /// </summary>
    public sealed class DniUnicoEnAltaRegla : IReglaAsync<AltaAdministrador>
    {
        private readonly IAdministradorRepository _repositorio;

        /// <param name="repositorio">Repositorio de administradores.</param>
        public DniUnicoEnAltaRegla(IAdministradorRepository repositorio)
        {
            _repositorio = repositorio;
        }

        /// <inheritdoc />
        public async Task<Falla?> ValidarAsync(AltaAdministrador datos)
        {
            if (await _repositorio.ExisteDniAsync(datos.Dni, datos.TipoDni))
            {
                return new Falla("Ya existe un administrador con ese DNI y tipo de DNI.", ErrorType.Conflict);
            }

            return null;
        }
    }

    /// <summary>
    /// Regla que exige que el nombre de usuario no esté registrado al dar de alta.
    /// </summary>
    public sealed class UsuarioUnicoEnAltaRegla : IReglaAsync<AltaAdministrador>
    {
        private readonly IAdministradorRepository _repositorio;

        /// <param name="repositorio">Repositorio de administradores.</param>
        public UsuarioUnicoEnAltaRegla(IAdministradorRepository repositorio)
        {
            _repositorio = repositorio;
        }

        /// <inheritdoc />
        public async Task<Falla?> ValidarAsync(AltaAdministrador datos)
        {
            if (await _repositorio.ExisteUsuarioAsync(datos.Usuario))
            {
                return new Falla("El nombre de usuario ingresado ya existe.", ErrorType.Conflict);
            }

            return null;
        }
    }

    /// <summary>
    /// Regla que exige que el DNI y su tipo no pertenezcan a otro administrador al editar.
    /// </summary>
    public sealed class DniUnicoEnEdicionRegla : IReglaAsync<EdicionAdministrador>
    {
        private readonly IAdministradorRepository _repositorio;

        /// <param name="repositorio">Repositorio de administradores.</param>
        public DniUnicoEnEdicionRegla(IAdministradorRepository repositorio)
        {
            _repositorio = repositorio;
        }

        /// <inheritdoc />
        public async Task<Falla?> ValidarAsync(EdicionAdministrador datos)
        {
            if (await _repositorio.ExisteDniAsync(datos.Dni, datos.TipoDni, datos.Id))
            {
                return new Falla("Ya existe otro administrador con ese DNI y tipo de DNI.", ErrorType.Conflict);
            }

            return null;
        }
    }

    /// <summary>
    /// Regla que exige que el nombre de usuario no pertenezca a otro administrador al editar.
    /// </summary>
    public sealed class UsuarioUnicoEnEdicionRegla : IReglaAsync<EdicionAdministrador>
    {
        private readonly IAdministradorRepository _repositorio;

        /// <param name="repositorio">Repositorio de administradores.</param>
        public UsuarioUnicoEnEdicionRegla(IAdministradorRepository repositorio)
        {
            _repositorio = repositorio;
        }

        /// <inheritdoc />
        public async Task<Falla?> ValidarAsync(EdicionAdministrador datos)
        {
            if (await _repositorio.ExisteUsuarioAsync(datos.Usuario, datos.Id))
            {
                return new Falla("El nombre de usuario ya pertenece a otro administrador.", ErrorType.Conflict);
            }

            return null;
        }
    }
}
