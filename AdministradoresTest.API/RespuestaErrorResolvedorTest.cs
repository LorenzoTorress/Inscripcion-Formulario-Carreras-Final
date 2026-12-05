using Administradores.API.Http;
using Administradores.API.Http.ClasesEstrategias;
using Administradores.Models.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;

namespace AdministradoresTest.API
{
    /// <summary>
    /// Pruebas unitarias del patrón Strategy que traduce errores de negocio a respuestas HTTP.
    /// </summary>
    [TestClass]
    public class RespuestaErrorResolvedorTest
    {
        private RespuestaErrorResolvedor _resolvedor = null!;

        [TestInitialize]
        public void Inicializar()
        {
            _resolvedor = new RespuestaErrorResolvedor(new IRespuestaErrorStrategy[]
            {
                new RespuestaErrorValidacion(),
                new RespuestaErrorNotFound(),
                new RespuestaErrorConflict(),
                new RespuestaErrorNoAutorizada(),
                new RespuestaErrorInesperado()
            });
        }

        private static ProblemHttpResult Problema(IResult resultado)
        {
            var problema = resultado as ProblemHttpResult;
            Assert.IsNotNull(problema);
            return problema;
        }

        [TestMethod]
        [DataRow(ErrorType.Validation, StatusCodes.Status400BadRequest)]
        [DataRow(ErrorType.NotFound, StatusCodes.Status404NotFound)]
        [DataRow(ErrorType.Conflict, StatusCodes.Status409Conflict)]
        [DataRow(ErrorType.Unauthorized, StatusCodes.Status401Unauthorized)]
        [DataRow(ErrorType.Unexpected, StatusCodes.Status500InternalServerError)]
        public void Resolver_CadaTipoDeError_DevuelveSuCodigoHttp(ErrorType tipo, int esperado)
        {
            var respuesta = Problema(_resolvedor.Resolver(tipo, "detalle"));

            Assert.AreEqual(esperado, respuesta.StatusCode);
        }

        [TestMethod]
        public void Resolver_ErrorDeNegocio_ConservaElDetalle()
        {
            var respuesta = Problema(_resolvedor.Resolver(ErrorType.Conflict, "Ya existe el DNI."));

            Assert.AreEqual("Ya existe el DNI.", respuesta.ProblemDetails.Detail);
        }

        [TestMethod]
        [DataRow(ErrorType.None)]
        [DataRow(ErrorType.Forbidden)]
        public void Resolver_TipoSinEstrategia_RespondeComoErrorInesperado(ErrorType tipo)
        {
            var respuesta = Problema(_resolvedor.Resolver(tipo, "x"));

            Assert.AreEqual(StatusCodes.Status500InternalServerError, respuesta.StatusCode);
        }

        [TestMethod]
        public void ToHttpResult_ResultadoExitoso_UsaLaFuncionDeExito()
        {
            var respuesta = Result<bool>.Ok(true).ToHttpResult(_resolvedor, _ => Results.Ok());

            Assert.IsNotNull(respuesta as IStatusCodeHttpResult);
            Assert.AreEqual(StatusCodes.Status200OK, ((IStatusCodeHttpResult)respuesta).StatusCode);
        }

        [TestMethod]
        public void ToHttpResult_ResultadoFallido_DelegaEnElResolvedor()
        {
            var respuesta = Problema(
                Result<bool>.Fail("no existe", ErrorType.NotFound)
                    .ToHttpResult(_resolvedor, _ => Results.Ok()));

            Assert.AreEqual(StatusCodes.Status404NotFound, respuesta.StatusCode);
        }
    }
}
