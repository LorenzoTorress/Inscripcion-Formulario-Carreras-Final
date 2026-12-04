using Administradores.Models.Results;


namespace Administradores.API.Http
{
    // Clase que implementa la interfaz IRespuestaErrorResolvedor para resolver respuestas de error según el tipo de error
    public sealed class RespuestaErrorResolvedor : IRespuestaErrorResolvedor
    {
        private readonly IReadOnlyDictionary<ErrorType, IRespuestaErrorStrategy> _estrategias;

        /// <param name="estrategias">Estrategias registradas en el contenedor de dependencias.</param>
        public RespuestaErrorResolvedor(IEnumerable<IRespuestaErrorStrategy> estrategias)
        {
            _estrategias = estrategias.ToDictionary(e => e.Tipo);
        }

        public IResult Resolver(ErrorType tipo, string? detalle)
        {
            if (!_estrategias.TryGetValue(tipo, out var estrategia))
            {
                estrategia = _estrategias[ErrorType.Unexpected];
            }

            return estrategia.ConstruirRespuestaError(detalle);
        }
    }
}