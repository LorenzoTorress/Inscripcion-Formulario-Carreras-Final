using Administradores.BR.Interfaces.Repositories;
using Administradores.BR.Validadores.Reglas;
using Administradores.Models.Results;
using Moq;

namespace AdministradoresTest.BR
{
    /// <summary>
    /// Pruebas unitarias de la cadena de responsabilidad asíncrona y de las reglas
    /// de administradores que consultan el repositorio.
    /// </summary>
    [TestClass]
    public class CadenaDeReglasAsyncTest
    {
        private Mock<IAdministradorRepository> _repo = null!;

        [TestInitialize]
        public void Inicializar()
        {
            _repo = new Mock<IAdministradorRepository>();
        }

        private sealed class ReglaFija : IReglaAsync<int>
        {
            private readonly Falla? _falla;

            public int Llamadas { get; private set; }

            public ReglaFija(Falla? falla) => _falla = falla;

            public Task<Falla?> ValidarAsync(int datos)
            {
                Llamadas++;
                return Task.FromResult(_falla);
            }
        }

        private static EdicionAdministrador Edicion(
            int id = 1, string dni = "12345678", string tipo = "DNI", string usuario = "juan")
            => new(id, "Juan Pérez", dni, tipo, usuario, "clave", new byte[] { 1 });

        #region Cadena

        [TestMethod]
        public async Task Cadena_SeDetieneEnLaPrimeraFalla_YNoEvaluaLasSiguientes()
        {
            var primera = new ReglaFija(null);
            var segunda = new ReglaFija(new Falla("segunda", ErrorType.Conflict));
            var tercera = new ReglaFija(new Falla("tercera", ErrorType.NotFound));

            var falla = await new CadenaDeReglasAsync<int>(primera, segunda, tercera).ValidarAsync(1);

            Assert.IsNotNull(falla);
            Assert.AreEqual("segunda", falla.Mensaje);
            Assert.AreEqual(ErrorType.Conflict, falla.Tipo);
            Assert.AreEqual(1, primera.Llamadas);
            Assert.AreEqual(1, segunda.Llamadas);
            Assert.AreEqual(0, tercera.Llamadas);
        }

        [TestMethod]
        public async Task Cadena_ConTodasLasReglasCumplidas_DevuelveNull()
        {
            var cadena = new CadenaDeReglasAsync<int>(new ReglaFija(null), new ReglaFija(null));

            Assert.IsNull(await cadena.ValidarAsync(1));
        }

        [TestMethod]
        public async Task Adaptador_ConvierteElMensajeSincronoEnUnaFalla()
        {
            var sincrona = new CadenaDeReglas<int>(new ValorPositivoRegla<int>(n => n, "positivo"));
            var adaptada = new ReglaSincronaAdaptada<int, int>(sincrona, n => n, ErrorType.Validation);

            var falla = await adaptada.ValidarAsync(0);

            Assert.IsNotNull(falla);
            Assert.AreEqual("positivo", falla.Mensaje);
            Assert.AreEqual(ErrorType.Validation, falla.Tipo);
            Assert.IsNull(await adaptada.ValidarAsync(5));
        }

        #endregion

        #region Reglas con repositorio

        [TestMethod]
        public async Task AdministradorExiste_CuandoNoExiste_DevuelveNotFound()
        {
            _repo.Setup(r => r.ExistePorIdAsync(7)).ReturnsAsync(false);
            var regla = new AdministradorExisteRegla<int>(_repo.Object, id => id);

            var falla = await regla.ValidarAsync(7);

            Assert.IsNotNull(falla);
            Assert.AreEqual(ErrorType.NotFound, falla.Tipo);
        }

        [TestMethod]
        public async Task AdministradorExiste_CuandoExiste_DevuelveNull()
        {
            _repo.Setup(r => r.ExistePorIdAsync(7)).ReturnsAsync(true);

            Assert.IsNull(await new AdministradorExisteRegla<int>(_repo.Object, id => id).ValidarAsync(7));
        }

        [TestMethod]
        public async Task NoEsSuperAdmin_ConElSuperAdmin_DevuelveConflict()
        {
            _repo.Setup(r => r.EsSuperAdminAsync(1)).ReturnsAsync(true);

            var falla = await new NoEsSuperAdminRegla<int>(_repo.Object, id => id).ValidarAsync(1);

            Assert.IsNotNull(falla);
            Assert.AreEqual(ErrorType.Conflict, falla.Tipo);
            Assert.AreEqual("El superadministrador no puede ser eliminado.", falla.Mensaje);
        }

        [TestMethod]
        public async Task RestriccionesSuperAdmin_ComunConUsuarioReservado_DevuelveConflict()
        {
            _repo.Setup(r => r.EsSuperAdminAsync(2)).ReturnsAsync(false);
            var restricciones = new CadenaDeReglas<RestriccionAdministrador>(
                new UsuarioReservadoRegla("reservado"));

            var falla = await new RestriccionesSuperAdminRegla(_repo.Object, restricciones)
                .ValidarAsync(Edicion(id: 2, usuario: "admin"));

            Assert.IsNotNull(falla);
            Assert.AreEqual("reservado", falla.Mensaje);
            Assert.AreEqual(ErrorType.Conflict, falla.Tipo);
        }

        [TestMethod]
        public async Task RestriccionesSuperAdmin_SuperAdminSinCambiosProhibidos_DevuelveNull()
        {
            _repo.Setup(r => r.EsSuperAdminAsync(1)).ReturnsAsync(true);
            var restricciones = new CadenaDeReglas<RestriccionAdministrador>(
                new DniSuperAdminInmutableRegla(),
                new UsuarioSuperAdminInmutableRegla());

            var falla = await new RestriccionesSuperAdminRegla(_repo.Object, restricciones)
                .ValidarAsync(Edicion(id: 1, dni: "00000000", usuario: "admin"));

            Assert.IsNull(falla);
        }

        [TestMethod]
        public async Task DniUnicoEnAlta_ConDniExistente_DevuelveConflict()
        {
            _repo.Setup(r => r.ExisteDniAsync("12345678", "DNI")).ReturnsAsync(true);
            var datos = new AltaAdministrador("Juan", "12345678", "DNI", "juan", "clave");

            var falla = await new DniUnicoEnAltaRegla(_repo.Object).ValidarAsync(datos);

            Assert.IsNotNull(falla);
            Assert.AreEqual("Ya existe un administrador con ese DNI y tipo de DNI.", falla.Mensaje);
        }

        [TestMethod]
        public async Task UsuarioUnicoEnAlta_ConUsuarioExistente_DevuelveConflict()
        {
            _repo.Setup(r => r.ExisteUsuarioAsync("juan")).ReturnsAsync(true);
            var datos = new AltaAdministrador("Juan", "12345678", "DNI", "juan", "clave");

            var falla = await new UsuarioUnicoEnAltaRegla(_repo.Object).ValidarAsync(datos);

            Assert.IsNotNull(falla);
            Assert.AreEqual("El nombre de usuario ingresado ya existe.", falla.Mensaje);
        }

        [TestMethod]
        public async Task DniUnicoEnEdicion_ConDniDeOtroAdmin_DevuelveConflict()
        {
            _repo.Setup(r => r.ExisteDniAsync("12345678", "DNI", 3)).ReturnsAsync(true);

            var falla = await new DniUnicoEnEdicionRegla(_repo.Object).ValidarAsync(Edicion(id: 3));

            Assert.IsNotNull(falla);
            Assert.AreEqual(ErrorType.Conflict, falla.Tipo);
        }

        [TestMethod]
        public async Task UsuarioUnicoEnEdicion_ConUsuarioDeOtroAdmin_DevuelveConflict()
        {
            _repo.Setup(r => r.ExisteUsuarioAsync("juan", 3)).ReturnsAsync(true);

            var falla = await new UsuarioUnicoEnEdicionRegla(_repo.Object).ValidarAsync(Edicion(id: 3));

            Assert.IsNotNull(falla);
            Assert.AreEqual("El nombre de usuario ya pertenece a otro administrador.", falla.Mensaje);
        }

        [TestMethod]
        public async Task CadenaDeEdicion_SiElAdministradorNoExiste_NoConsultaLasReglasSiguientes()
        {
            _repo.Setup(r => r.ExistePorIdAsync(9)).ReturnsAsync(false);
            var cadena = new CadenaDeReglasAsync<EdicionAdministrador>(
                new AdministradorExisteRegla<EdicionAdministrador>(_repo.Object, d => d.Id),
                new DniUnicoEnEdicionRegla(_repo.Object),
                new UsuarioUnicoEnEdicionRegla(_repo.Object));

            var falla = await cadena.ValidarAsync(Edicion(id: 9));

            Assert.IsNotNull(falla);
            Assert.AreEqual(ErrorType.NotFound, falla.Tipo);
            _repo.Verify(r => r.ExisteDniAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()), Times.Never);
            _repo.Verify(r => r.ExisteUsuarioAsync(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
        }

        #endregion
    }
}
