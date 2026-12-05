using Administradores.BR.Validadores.Reglas;

namespace AdministradoresTest.BR
{
    /// <summary>
    /// Pruebas unitarias de las reglas de validación reutilizables y de la cadena de reglas.
    /// </summary>
    [TestClass]
    public class ReglasTest
    {
        private sealed record Datos(string? Texto, int Numero, DateTime Inicio, DateTime Cierre);

        [TestMethod]
        public void CampoObligatorio_ConTextoVacio_DevuelveMensaje()
        {
            var regla = new CampoObligatorioRegla<Datos>(d => d.Texto, "obligatorio");

            Assert.AreEqual("obligatorio", regla.Validar(new Datos("   ", 1, default, default)));
            Assert.AreEqual("obligatorio", regla.Validar(new Datos(null, 1, default, default)));
            Assert.IsNull(regla.Validar(new Datos("a", 1, default, default)));
        }

        [TestMethod]
        public void LongitudMaxima_SuperaElLimite_DevuelveMensaje()
        {
            var regla = new LongitudMaximaRegla<Datos>(d => d.Texto, 3, "largo");

            Assert.AreEqual("largo", regla.Validar(new Datos("abcd", 1, default, default)));
            Assert.IsNull(regla.Validar(new Datos("abc", 1, default, default)));
            Assert.IsNull(regla.Validar(new Datos(null, 1, default, default)));
        }

        [TestMethod]
        public void LongitudExacta_DistintaCantidad_DevuelveMensaje()
        {
            var regla = new LongitudExactaRegla<Datos>(d => d.Texto, 8, "ocho");

            Assert.AreEqual("ocho", regla.Validar(new Datos("1234567", 1, default, default)));
            Assert.AreEqual("ocho", regla.Validar(new Datos("123456789", 1, default, default)));
            Assert.IsNull(regla.Validar(new Datos("12345678", 1, default, default)));
        }

        [TestMethod]
        public void SoloDigitos_ConLetras_DevuelveMensaje()
        {
            var regla = new SoloDigitosRegla<Datos>(d => d.Texto, "numeros");

            Assert.AreEqual("numeros", regla.Validar(new Datos("12a45", 1, default, default)));
            Assert.IsNull(regla.Validar(new Datos("12345", 1, default, default)));
        }

        [TestMethod]
        public void ValorPermitido_IgnoraMayusculasYEspacios()
        {
            var regla = new ValorPermitidoRegla<Datos>(d => d.Texto, new[] { "SI", "NO" }, "invalido");

            Assert.IsNull(regla.Validar(new Datos(" si ", 1, default, default)));
            Assert.AreEqual("invalido", regla.Validar(new Datos("tal vez", 1, default, default)));
            Assert.AreEqual("invalido", regla.Validar(new Datos(null, 1, default, default)));
        }

        [TestMethod]
        public void ValorPositivo_CeroONegativo_DevuelveMensaje()
        {
            var regla = new ValorPositivoRegla<Datos>(d => d.Numero, "positivo");

            Assert.AreEqual("positivo", regla.Validar(new Datos(null, 0, default, default)));
            Assert.AreEqual("positivo", regla.Validar(new Datos(null, -1, default, default)));
            Assert.IsNull(regla.Validar(new Datos(null, 1, default, default)));
        }

        [TestMethod]
        public void FechaObligatoria_ConFechaPorDefecto_DevuelveMensaje()
        {
            var regla = new FechaObligatoriaRegla<Datos>(d => d.Inicio, "fecha");

            Assert.AreEqual("fecha", regla.Validar(new Datos(null, 1, default, default)));
            Assert.IsNull(regla.Validar(new Datos(null, 1, new DateTime(2026, 1, 1), default)));
        }

        [TestMethod]
        public void InicioAnteriorACierre_InicioIgualOPosterior_DevuelveMensaje()
        {
            var regla = new InicioAnteriorACierreRegla<Datos>(d => d.Inicio, d => d.Cierre, "orden");
            var fecha = new DateTime(2026, 1, 1);

            Assert.AreEqual("orden", regla.Validar(new Datos(null, 1, fecha, fecha)));
            Assert.AreEqual("orden", regla.Validar(new Datos(null, 1, fecha.AddDays(1), fecha)));
            Assert.IsNull(regla.Validar(new Datos(null, 1, fecha, fecha.AddDays(1))));
        }

        [TestMethod]
        public void CadenaDeReglas_DevuelveElPrimerErrorEnOrden()
        {
            var cadena = new CadenaDeReglas<Datos>(
                new CampoObligatorioRegla<Datos>(d => d.Texto, "primero"),
                new ValorPositivoRegla<Datos>(d => d.Numero, "segundo"));

            Assert.AreEqual("primero", cadena.Validar(new Datos(null, 0, default, default)));
            Assert.AreEqual("segundo", cadena.Validar(new Datos("a", 0, default, default)));
            Assert.IsNull(cadena.Validar(new Datos("a", 1, default, default)));
        }
    }
}
