using Administradores.BR.Interfaces.Repositories;
using Administradores.Models.Results;

namespace Administradores.BR.Validadores.Reglas
{
    /// Regla que exige que el administrador indicado exista en la base de datos.
    public sealed class AdministradorExisteRegla<T> : IReglaAsync<T>
    {
        private readonly IAdministradorRepository _repositorio;
        private readonly Func<T, int> _id;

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

    /// Regla que impide eliminar al superadministrador.
    public sealed class NoEsSuperAdminRegla<T> : IReglaAsync<T>
    {
        private readonly IAdministradorRepository _repositorio;
        private readonly Func<T, int> _id;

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

    /// Regla que consulta si el administrador editado es el superadministrador y
    /// aplica las restricciones sobre los valores reservados.
    public sealed class RestriccionesSuperAdminRegla : IReglaAsync<EdicionAdministrador>
    {
        private readonly IAdministradorRepository _repositorio;
        private readonly CadenaDeReglas<RestriccionAdministrador> _restricciones;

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

    /// Regla que exige que el DNI y su tipo no estén registrados al dar de alta.
    public sealed class DniUnicoEnAltaRegla : IReglaAsync<AltaAdministrador>
    {
        private readonly IAdministradorRepository _repositorio;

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

    /// Regla que exige que el nombre de usuario no esté registrado al dar de alta.
    public sealed class UsuarioUnicoEnAltaRegla : IReglaAsync<AltaAdministrador>
    {
        private readonly IAdministradorRepository _repositorio;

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

    /// Regla que exige que el DNI y su tipo no pertenezcan a otro administrador al editar.
    public sealed class DniUnicoEnEdicionRegla : IReglaAsync<EdicionAdministrador>
    {
        private readonly IAdministradorRepository _repositorio;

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

    /// Regla que exige que el nombre de usuario no pertenezca a otro administrador al editar.
    public sealed class UsuarioUnicoEnEdicionRegla : IReglaAsync<EdicionAdministrador>
    {
        private readonly IAdministradorRepository _repositorio;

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
