using Administradores.BR.Interfaces.Repositories;
using Administradores.BR.Interfaces.Validators;
using Administradores.BR.Services;
using Administradores.BR.Validadores;
using Administradores.Models.Administradores.DTOs;
using Administradores.Models.Administradores.Models;
using Administradores.Models.Exceptions;
using Administradores.Models.Formularios.DTOs;
using Administradores.Models.Formularios.Models;
using Administradores.Models.Results;
using Moq;

namespace AdministradoresTest.BR
{
    /// <summary>
    /// Pruebas unitarias de la concurrencia optimista: consulta de datos actuales por ID,
    /// envío de la versión al editar y detección de modificaciones hechas por otro usuario.
    /// </summary>
    [TestClass]
    public class ConcurrenciaTest
    {
        private static readonly byte[] VersionFila = { 0, 0, 0, 0, 0, 0, 0, 7 };

        private Mock<IAdministradorRepository> _adminRepo = null!;
        private Mock<IAdministradorValidator> _adminValidador = null!;
        private AdministradorService _adminService = null!;

        private Mock<IHabilitacionFormularioRepository> _formRepo = null!;
        private Mock<IHabilitacionFormularioValidator> _formValidador = null!;
        private HabilitacionFormularioService _formService = null!;

        [TestInitialize]
        public void Inicializar()
        {
            _adminRepo = new Mock<IAdministradorRepository>();
            _adminValidador = new Mock<IAdministradorValidator>();
            _adminService = new AdministradorService(_adminValidador.Object, _adminRepo.Object);

            _formRepo = new Mock<IHabilitacionFormularioRepository>();
            _formValidador = new Mock<IHabilitacionFormularioValidator>();
            _formService = new HabilitacionFormularioService(_formRepo.Object, _formValidador.Object);
        }

        private static EditarAdminDto CrearEditarAdminDto() => new()
        {
            Admin_Nom_Ape = "Juan Pérez",
            Admin_DNI = "12345678",
            Admin_Tipo_DNI = "DNI",
            Admin_Nom_Usuario = "juanperez",
            Admin_Contra = "ClaveSegura123",
            Row_Version = VersionFila
        };

        private static EditarHabilitacionFormularioDto CrearEditarFormularioDto() => new()
        {
            Hab_Form_Fecha_Inicio = new DateTime(2026, 11, 1),
            Hab_Form_Fecha_Cierre = new DateTime(2026, 12, 31),
            Hab_Form_Estado = "DESHABILITADO",
            Row_Version = VersionFila
        };

        private void PrepararEdicionAdminValida(int id)
        {
            _adminValidador
                .Setup(v => v.ValidarEditar(It.IsAny<EditarAdminDto>()))
                .Returns((string?)null);
            _adminRepo.Setup(r => r.ExistePorIdAsync(id)).ReturnsAsync(true);
            _adminRepo.Setup(r => r.EsSuperAdminAsync(id)).ReturnsAsync(false);
            _adminRepo
                .Setup(r => r.ExisteDniAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()))
                .ReturnsAsync(false);
            _adminRepo
                .Setup(r => r.ExisteUsuarioAsync(It.IsAny<string>(), It.IsAny<int>()))
                .ReturnsAsync(false);
        }

        private void PrepararEdicionFormularioValida(int id)
        {
            _formValidador
                .Setup(v => v.ValidarEditar(It.IsAny<EditarHabilitacionFormularioDto>()))
                .Returns((string?)null);
            _formRepo
                .Setup(r => r.ListarAsync())
                .ReturnsAsync(new List<HabilitacionFormulario>
                {
                    new() { ID_Hab_Form = id, Hab_Form_Año = 2026, Hab_Form_Estado = "HABILITADO" }
                });
        }

        #region Administradores

        [TestMethod]
        public async Task Admin_EditarAsync_EnviaLaVersionAlRepositorio()
        {
            PrepararEdicionAdminValida(1);

            var resultado = await _adminService.EditarAsync(1, CrearEditarAdminDto());

            Assert.IsTrue(resultado.Success);
            _adminRepo.Verify(
                r => r.EditarAsync(It.Is<Administrador>(a => a.Row_Version == VersionFila)),
                Times.Once);
        }

        [TestMethod]
        public async Task Admin_EditarAsync_CuandoOtroUsuarioLoModifico_RetornaConflict()
        {
            PrepararEdicionAdminValida(1);
            _adminRepo
                .Setup(r => r.EditarAsync(It.IsAny<Administrador>()))
                .ThrowsAsync(new ConcurrenciaException("modificado"));

            var resultado = await _adminService.EditarAsync(1, CrearEditarAdminDto());

            Assert.IsFalse(resultado.Success);
            Assert.AreEqual(ErrorType.Conflict, resultado.ErrorType);
        }

        [TestMethod]
        public async Task Admin_ObtenerPorIdAsync_ConIdInvalido_RetornaValidation()
        {
            var resultado = await _adminService.ObtenerPorIdAsync(0);

            Assert.AreEqual(ErrorType.Validation, resultado.ErrorType);
            _adminRepo.Verify(r => r.ObtenerPorIdAsync(It.IsAny<int>()), Times.Never);
        }

        [TestMethod]
        public async Task Admin_ObtenerPorIdAsync_CuandoNoExiste_RetornaNotFound()
        {
            _adminRepo.Setup(r => r.ObtenerPorIdAsync(5)).ReturnsAsync((Administrador?)null);

            var resultado = await _adminService.ObtenerPorIdAsync(5);

            Assert.AreEqual(ErrorType.NotFound, resultado.ErrorType);
        }

        [TestMethod]
        public async Task Admin_ObtenerPorIdAsync_CuandoExiste_DevuelveLosDatosActuales()
        {
            var admin = new Administrador { ID_Admin = 5, Row_Version = VersionFila };
            _adminRepo.Setup(r => r.ObtenerPorIdAsync(5)).ReturnsAsync(admin);

            var resultado = await _adminService.ObtenerPorIdAsync(5);

            Assert.IsTrue(resultado.Success);
            Assert.AreSame(admin, resultado.Data);
        }

        [TestMethod]
        public async Task Admin_ObtenerPorIdAsync_CuandoFallaLaBase_RetornaUnexpected()
        {
            _adminRepo
                .Setup(r => r.ObtenerPorIdAsync(5))
                .ThrowsAsync(new DataAccessException("error", new Exception()));

            var resultado = await _adminService.ObtenerPorIdAsync(5);

            Assert.AreEqual(ErrorType.Unexpected, resultado.ErrorType);
        }

        #endregion

        #region Formularios

        [TestMethod]
        public async Task Formulario_EditarAsync_EnviaLaVersionAlRepositorio()
        {
            PrepararEdicionFormularioValida(1);

            var resultado = await _formService.EditarAsync(1, CrearEditarFormularioDto());

            Assert.IsTrue(resultado.Success);
            _formRepo.Verify(
                r => r.EditarAsync(It.Is<HabilitacionFormulario>(f => f.Row_Version == VersionFila)),
                Times.Once);
        }

        [TestMethod]
        public async Task Formulario_EditarAsync_CuandoOtroUsuarioLoModifico_RetornaConflict()
        {
            PrepararEdicionFormularioValida(1);
            _formRepo
                .Setup(r => r.EditarAsync(It.IsAny<HabilitacionFormulario>()))
                .ThrowsAsync(new ConcurrenciaException("modificado"));

            var resultado = await _formService.EditarAsync(1, CrearEditarFormularioDto());

            Assert.IsFalse(resultado.Success);
            Assert.AreEqual(ErrorType.Conflict, resultado.ErrorType);
        }

        [TestMethod]
        public async Task Formulario_ObtenerPorIdAsync_ConIdInvalido_RetornaValidation()
        {
            var resultado = await _formService.ObtenerPorIdAsync(-1);

            Assert.AreEqual(ErrorType.Validation, resultado.ErrorType);
        }

        [TestMethod]
        public async Task Formulario_ObtenerPorIdAsync_CuandoNoExiste_RetornaNotFound()
        {
            _formRepo.Setup(r => r.ObtenerPorIdAsync(3)).ReturnsAsync((HabilitacionFormulario?)null);

            var resultado = await _formService.ObtenerPorIdAsync(3);

            Assert.AreEqual(ErrorType.NotFound, resultado.ErrorType);
        }

        [TestMethod]
        public async Task Formulario_ObtenerPorIdAsync_CuandoExiste_DevuelveLosDatosActuales()
        {
            var formulario = new HabilitacionFormulario { ID_Hab_Form = 3, Row_Version = VersionFila };
            _formRepo.Setup(r => r.ObtenerPorIdAsync(3)).ReturnsAsync(formulario);

            var resultado = await _formService.ObtenerPorIdAsync(3);

            Assert.IsTrue(resultado.Success);
            Assert.AreSame(formulario, resultado.Data);
        }

        [TestMethod]
        public async Task Formulario_ObtenerPorIdAsync_CuandoFallaLaBase_RetornaUnexpected()
        {
            _formRepo
                .Setup(r => r.ObtenerPorIdAsync(3))
                .ThrowsAsync(new DataAccessException("error", new Exception()));

            var resultado = await _formService.ObtenerPorIdAsync(3);

            Assert.AreEqual(ErrorType.Unexpected, resultado.ErrorType);
        }

        #endregion

        #region Validadores

        [TestMethod]
        public void AdministradorValidador_EditarSinVersion_DevuelveError()
        {
            var dto = CrearEditarAdminDto();
            dto.Row_Version = null;

            Assert.IsNotNull(new AdministradorValidador().ValidarEditar(dto));
        }

        [TestMethod]
        public void AdministradorValidador_EditarConVersion_NoDevuelveError()
        {
            Assert.IsNull(new AdministradorValidador().ValidarEditar(CrearEditarAdminDto()));
        }

        [TestMethod]
        public void AdministradorValidador_EditarConDatosInvalidos_InformaPrimeroElErrorDeDatos()
        {
            var dto = CrearEditarAdminDto();
            dto.Admin_Nom_Ape = "";
            dto.Row_Version = null;

            Assert.AreEqual(
                "El nombre y apellido son obligatorios.",
                new AdministradorValidador().ValidarEditar(dto));
        }

        [TestMethod]
        public void HabilitacionValidador_EditarSinVersion_DevuelveError()
        {
            var dto = CrearEditarFormularioDto();
            dto.Row_Version = null;

            Assert.IsNotNull(new HabilitacionFormularioValidador().ValidarEditar(dto));
        }

        [TestMethod]
        public void HabilitacionValidador_EditarConVersion_NoDevuelveError()
        {
            Assert.IsNull(new HabilitacionFormularioValidador().ValidarEditar(CrearEditarFormularioDto()));
        }

        #endregion
    }
}
