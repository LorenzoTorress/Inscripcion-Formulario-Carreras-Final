using Administradores.BR.Validadores.Reglas;
using Administradores.Models.Formularios.Models;

namespace AdministradoresTest.BR
{
    /// <summary>
    /// Pruebas unitarias de las reglas de negocio de administradores y formularios
    /// que se aplican desde los servicios.
    /// </summary>
    [TestClass]
    public class ReglasDeNegocioTest
    {
        private static RestriccionAdministrador Comun(string dni = "12345678", string tipo = "DNI", string usuario = "juan")
            => new(false, dni, tipo, usuario);

        private static RestriccionAdministrador Super(string dni = "00000000", string tipo = "DNI", string usuario = "admin")
            => new(true, dni, tipo, usuario);

        #region Administradores

        [TestMethod]
        public void UsuarioReservado_AdminComunConUsuarioAdmin_DevuelveMensaje()
        {
            var regla = new UsuarioReservadoRegla("reservado");

            Assert.AreEqual("reservado", regla.Validar(Comun(usuario: "ADMIN")));
            Assert.IsNull(regla.Validar(Comun()));
        }

        [TestMethod]
        public void UsuarioReservado_ElSuperAdminPuedeUsarlo()
        {
            Assert.IsNull(new UsuarioReservadoRegla("reservado").Validar(Super()));
        }

        [TestMethod]
        public void DniReservado_AdminComunConDniReservado_DevuelveMensaje()
        {
            var regla = new DniReservadoRegla("reservado");

            Assert.AreEqual("reservado", regla.Validar(Comun(dni: "00000000")));
            Assert.IsNull(regla.Validar(Comun(dni: "00000000", tipo: "PASAPORTE")));
            Assert.IsNull(regla.Validar(Comun()));
        }

        [TestMethod]
        public void DniReservado_ElSuperAdminPuedeUsarlo()
        {
            Assert.IsNull(new DniReservadoRegla("reservado").Validar(Super()));
        }

        [TestMethod]
        public void DniSuperAdminInmutable_CambiarDniOTipo_DevuelveMensaje()
        {
            var regla = new DniSuperAdminInmutableRegla();

            Assert.IsNotNull(regla.Validar(Super(dni: "11111111")));
            Assert.IsNotNull(regla.Validar(Super(tipo: "PASAPORTE")));
            Assert.IsNull(regla.Validar(Super()));
            Assert.IsNull(regla.Validar(Comun()));
        }

        [TestMethod]
        public void UsuarioSuperAdminInmutable_CambiarUsuario_DevuelveMensaje()
        {
            var regla = new UsuarioSuperAdminInmutableRegla();

            Assert.IsNotNull(regla.Validar(Super(usuario: "otro")));
            Assert.IsNull(regla.Validar(Super()));
            Assert.IsNull(regla.Validar(Comun(usuario: "otro")));
        }

        [TestMethod]
        public void RestriccionesDeEdicion_RespetanElOrdenDelMetodoOriginal()
        {
            var cadena = new CadenaDeReglas<RestriccionAdministrador>(
                new UsuarioReservadoRegla("usuario reservado"),
                new DniReservadoRegla("dni reservado"),
                new DniSuperAdminInmutableRegla(),
                new UsuarioSuperAdminInmutableRegla());

            Assert.AreEqual("usuario reservado", cadena.Validar(Comun(dni: "00000000", usuario: "admin")));
            Assert.AreEqual("dni reservado", cadena.Validar(Comun(dni: "00000000")));
            Assert.AreEqual(
                "No se puede modificar el DNI ni el tipo de DNI del super administrador.",
                cadena.Validar(Super(dni: "11111111", usuario: "otro")));
            Assert.AreEqual(
                "No se puede modificar el nombre de usuario del super administrador.",
                cadena.Validar(Super(usuario: "otro")));
            Assert.IsNull(cadena.Validar(Super()));
            Assert.IsNull(cadena.Validar(Comun()));
        }

        #endregion

        #region Formularios

        private static HabilitacionFormulario Formulario(int id, int anio, string estado)
            => new() { ID_Hab_Form = id, Hab_Form_Año = anio, Hab_Form_Estado = estado };

        [TestMethod]
        public void AnioUnico_AnioRepetido_DevuelveMensaje()
        {
            var existentes = new List<HabilitacionFormulario> { Formulario(1, 2026, "DESHABILITADO") };
            var regla = new AnioUnicoRegla();

            Assert.AreEqual(
                "Ya existe un formulario para el año ingresado.",
                regla.Validar(new AltaFormulario(2026, existentes)));
            Assert.IsNull(regla.Validar(new AltaFormulario(2027, existentes)));
        }

        [TestMethod]
        public void LimiteDeFormularios_ConDosExistentes_DevuelveMensaje()
        {
            var regla = new LimiteDeFormulariosRegla();
            var uno = new List<HabilitacionFormulario> { Formulario(1, 2025, "DESHABILITADO") };
            var dos = new List<HabilitacionFormulario>
            {
                Formulario(1, 2025, "DESHABILITADO"),
                Formulario(2, 2026, "DESHABILITADO")
            };

            Assert.IsNull(regla.Validar(new AltaFormulario(2027, uno)));
            Assert.AreEqual(
                "No pueden existir más de dos formularios.",
                regla.Validar(new AltaFormulario(2027, dos)));
        }

        [TestMethod]
        public void OtroFormularioHabilitado_AlHabilitarConOtroHabilitado_DevuelveMensaje()
        {
            var existentes = new List<HabilitacionFormulario>
            {
                Formulario(1, 2025, "HABILITADO"),
                Formulario(2, 2026, "DESHABILITADO")
            };
            var regla = new OtroFormularioHabilitadoRegla();

            Assert.AreEqual(
                "Ya existe otro formulario habilitado.",
                regla.Validar(new EdicionFormulario(2, "HABILITADO", existentes)));
        }

        [TestMethod]
        public void OtroFormularioHabilitado_ElMismoFormularioONoHabilitar_NoDevuelveError()
        {
            var existentes = new List<HabilitacionFormulario>
            {
                Formulario(1, 2025, "HABILITADO"),
                Formulario(2, 2026, "DESHABILITADO")
            };
            var regla = new OtroFormularioHabilitadoRegla();

            Assert.IsNull(regla.Validar(new EdicionFormulario(1, "HABILITADO", existentes)));
            Assert.IsNull(regla.Validar(new EdicionFormulario(2, "DESHABILITADO", existentes)));
        }

        #endregion
    }
}
