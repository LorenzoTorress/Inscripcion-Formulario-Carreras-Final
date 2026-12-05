namespace Administradores.BR.Validadores.Reglas
{
    /// <summary>
    /// Regla que exige que un campo de texto tenga contenido
    /// (no sea nulo, vacío ni esté compuesto solo por espacios).
    /// </summary>
    /// <typeparam name="T">Tipo de dato que contiene el campo.</typeparam>
    public sealed class CampoObligatorioRegla<T> : IRegla<T>
    {
        private readonly Func<T, string?> _campo;
        private readonly string _mensaje;

        /// <param name="campo">Función que obtiene el campo a evaluar.</param>
        /// <param name="mensaje">Mensaje devuelto cuando el campo está vacío.</param>
        public CampoObligatorioRegla(Func<T, string?> campo, string mensaje)
        {
            _campo = campo;
            _mensaje = mensaje;
        }

        /// <inheritdoc />
        public string? Validar(T datos)
            => string.IsNullOrWhiteSpace(_campo(datos)) ? _mensaje : null;
    }

    /// <summary>
    /// Regla que exige que un campo de texto no supere una longitud máxima.
    /// </summary>
    /// <typeparam name="T">Tipo de dato que contiene el campo.</typeparam>
    public sealed class LongitudMaximaRegla<T> : IRegla<T>
    {
        private readonly Func<T, string?> _campo;
        private readonly int _maximo;
        private readonly string _mensaje;

        /// <param name="campo">Función que obtiene el campo a evaluar.</param>
        /// <param name="maximo">Cantidad máxima de caracteres permitida.</param>
        /// <param name="mensaje">Mensaje devuelto cuando se supera el máximo.</param>
        public LongitudMaximaRegla(Func<T, string?> campo, int maximo, string mensaje)
        {
            _campo = campo;
            _maximo = maximo;
            _mensaje = mensaje;
        }

        /// <inheritdoc />
        public string? Validar(T datos)
            => _campo(datos)?.Length > _maximo ? _mensaje : null;
    }

    /// <summary>
    /// Regla que exige que un campo de texto tenga exactamente una cantidad de caracteres.
    /// </summary>
    /// <typeparam name="T">Tipo de dato que contiene el campo.</typeparam>
    public sealed class LongitudExactaRegla<T> : IRegla<T>
    {
        private readonly Func<T, string?> _campo;
        private readonly int _longitud;
        private readonly string _mensaje;

        /// <param name="campo">Función que obtiene el campo a evaluar.</param>
        /// <param name="longitud">Cantidad exacta de caracteres requerida.</param>
        /// <param name="mensaje">Mensaje devuelto cuando la longitud no coincide.</param>
        public LongitudExactaRegla(Func<T, string?> campo, int longitud, string mensaje)
        {
            _campo = campo;
            _longitud = longitud;
            _mensaje = mensaje;
        }

        /// <inheritdoc />
        public string? Validar(T datos)
        {
            var valor = _campo(datos);

            return valor is not null && valor.Length != _longitud ? _mensaje : null;
        }
    }

    /// <summary>
    /// Regla que exige que un campo de texto contenga únicamente dígitos del 0 al 9.
    /// </summary>
    /// <typeparam name="T">Tipo de dato que contiene el campo.</typeparam>
    public sealed class SoloDigitosRegla<T> : IRegla<T>
    {
        private readonly Func<T, string?> _campo;
        private readonly string _mensaje;

        /// <param name="campo">Función que obtiene el campo a evaluar.</param>
        /// <param name="mensaje">Mensaje devuelto cuando hay caracteres no numéricos.</param>
        public SoloDigitosRegla(Func<T, string?> campo, string mensaje)
        {
            _campo = campo;
            _mensaje = mensaje;
        }

        /// <inheritdoc />
        public string? Validar(T datos)
        {
            var valor = _campo(datos);

            return valor is not null && valor.Any(c => c < '0' || c > '9') ? _mensaje : null;
        }
    }

    /// <summary>
    /// Regla que exige que un campo de texto, ignorando mayúsculas y espacios
    /// en los extremos, coincida con alguno de los valores permitidos.
    /// </summary>
    /// <typeparam name="T">Tipo de dato que contiene el campo.</typeparam>
    public sealed class ValorPermitidoRegla<T> : IRegla<T>
    {
        private readonly Func<T, string?> _campo;
        private readonly IReadOnlySet<string> _permitidos;
        private readonly string _mensaje;

        /// <param name="campo">Función que obtiene el campo a evaluar.</param>
        /// <param name="permitidos">Valores aceptados (en mayúsculas).</param>
        /// <param name="mensaje">Mensaje devuelto cuando el valor no está permitido.</param>
        public ValorPermitidoRegla(Func<T, string?> campo, IEnumerable<string> permitidos, string mensaje)
        {
            _campo = campo;
            _permitidos = new HashSet<string>(permitidos);
            _mensaje = mensaje;
        }

        /// <inheritdoc />
        public string? Validar(T datos)
        {
            var valor = _campo(datos)?.Trim().ToUpperInvariant();

            return valor is null || !_permitidos.Contains(valor) ? _mensaje : null;
        }
    }
}
