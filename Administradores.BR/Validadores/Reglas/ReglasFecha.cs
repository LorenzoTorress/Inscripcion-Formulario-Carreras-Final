namespace Administradores.BR.Validadores.Reglas
{
    /// <summary>
    /// Regla que exige que un valor numérico sea mayor que cero.
    /// </summary>
    /// <typeparam name="T">Tipo de dato que contiene el valor.</typeparam>
    public sealed class ValorPositivoRegla<T> : IRegla<T>
    {
        private readonly Func<T, int> _valor;
        private readonly string _mensaje;

        /// <param name="valor">Función que obtiene el valor a evaluar.</param>
        /// <param name="mensaje">Mensaje devuelto cuando el valor es menor o igual a cero.</param>
        public ValorPositivoRegla(Func<T, int> valor, string mensaje)
        {
            _valor = valor;
            _mensaje = mensaje;
        }

        /// <inheritdoc />
        public string? Validar(T datos) => _valor(datos) <= 0 ? _mensaje : null;
    }

    /// <summary>
    /// Regla que exige que una fecha esté informada (distinta del valor por defecto).
    /// </summary>
    /// <typeparam name="T">Tipo de dato que contiene la fecha.</typeparam>
    public sealed class FechaObligatoriaRegla<T> : IRegla<T>
    {
        private readonly Func<T, DateTime> _fecha;
        private readonly string _mensaje;

        /// <param name="fecha">Función que obtiene la fecha a evaluar.</param>
        /// <param name="mensaje">Mensaje devuelto cuando la fecha no fue informada.</param>
        public FechaObligatoriaRegla(Func<T, DateTime> fecha, string mensaje)
        {
            _fecha = fecha;
            _mensaje = mensaje;
        }

        /// <inheritdoc />
        public string? Validar(T datos) => _fecha(datos) == default ? _mensaje : null;
    }

    /// <summary>
    /// Regla que exige que una fecha de inicio sea estrictamente anterior a una fecha de cierre.
    /// </summary>
    /// <typeparam name="T">Tipo de dato que contiene las fechas.</typeparam>
    public sealed class InicioAnteriorACierreRegla<T> : IRegla<T>
    {
        private readonly Func<T, DateTime> _inicio;
        private readonly Func<T, DateTime> _cierre;
        private readonly string _mensaje;

        /// <param name="inicio">Función que obtiene la fecha de inicio.</param>
        /// <param name="cierre">Función que obtiene la fecha de cierre.</param>
        /// <param name="mensaje">Mensaje devuelto cuando el inicio no es anterior al cierre.</param>
        public InicioAnteriorACierreRegla(Func<T, DateTime> inicio, Func<T, DateTime> cierre, string mensaje)
        {
            _inicio = inicio;
            _cierre = cierre;
            _mensaje = mensaje;
        }

        /// <inheritdoc />
        public string? Validar(T datos) => _inicio(datos) >= _cierre(datos) ? _mensaje : null;
    }
}
