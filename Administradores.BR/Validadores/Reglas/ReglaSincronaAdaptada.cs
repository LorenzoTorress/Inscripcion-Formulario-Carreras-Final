using Administradores.Models.Results;

namespace Administradores.BR.Validadores.Reglas
{
    /// Adaptador que permite usar una <see cref="CadenaDeReglas{T}"/> síncrona como un eslabón
    /// más de una <see cref="CadenaDeReglasAsync{T}"/>.
    public sealed class ReglaSincronaAdaptada<T, TDatos> : IReglaAsync<T>
    {
        private readonly CadenaDeReglas<TDatos> _cadena;
        private readonly Func<T, TDatos> _convertir;
        private readonly ErrorType _tipoDeError;

        public ReglaSincronaAdaptada(CadenaDeReglas<TDatos> cadena, Func<T, TDatos> convertir, ErrorType tipoDeError)
        {
            _cadena = cadena;
            _convertir = convertir;
            _tipoDeError = tipoDeError;
        }

        /// <inheritdoc />
        public Task<Falla?> ValidarAsync(T datos)
        {
            var mensaje = _cadena.Validar(_convertir(datos));

            if (mensaje is null)
            {
                return Task.FromResult<Falla?>(null);
            }

            return Task.FromResult<Falla?>(new Falla(mensaje, _tipoDeError));
        }
    }
}
