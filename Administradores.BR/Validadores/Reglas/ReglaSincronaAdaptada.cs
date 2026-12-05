using Administradores.Models.Results;

namespace Administradores.BR.Validadores.Reglas
{
    /// <summary>
    /// Adaptador que permite usar una <see cref="CadenaDeReglas{T}"/> síncrona como un eslabón
    /// más de una <see cref="CadenaDeReglasAsync{T}"/>.
    /// </summary>
    /// <typeparam name="T">Tipo de dato de la cadena asíncrona.</typeparam>
    /// <typeparam name="TDatos">Tipo de dato que evalúa la cadena síncrona.</typeparam>
    public sealed class ReglaSincronaAdaptada<T, TDatos> : IReglaAsync<T>
    {
        private readonly CadenaDeReglas<TDatos> _cadena;
        private readonly Func<T, TDatos> _convertir;
        private readonly ErrorType _tipoDeError;

        /// <param name="cadena">Cadena síncrona que se desea reutilizar.</param>
        /// <param name="convertir">Función que obtiene los datos de la cadena síncrona a partir de los de esta.</param>
        /// <param name="tipoDeError">Clasificación del error cuando la cadena síncrona falla.</param>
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
