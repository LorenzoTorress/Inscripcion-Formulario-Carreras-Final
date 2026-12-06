namespace Administradores.BR.Validadores.Reglas
{
    /// Regla que exige que un valor numérico sea mayor que cero.
    public sealed class ValorPositivoRegla<T> : IRegla<T>
    {
        private readonly Func<T, int> _valor;
        private readonly string _mensaje;

        public ValorPositivoRegla(Func<T, int> valor, string mensaje)
        {
            _valor = valor;
            _mensaje = mensaje;
        }

        /// <inheritdoc />
        public string? Validar(T datos) => _valor(datos) <= 0 ? _mensaje : null;
    }

    /// Regla que exige que una fecha esté informada (distinta del valor por defecto).
    public sealed class FechaObligatoriaRegla<T> : IRegla<T>
    {
        private readonly Func<T, DateTime> _fecha;
        private readonly string _mensaje;

        public FechaObligatoriaRegla(Func<T, DateTime> fecha, string mensaje)
        {
            _fecha = fecha;
            _mensaje = mensaje;
        }

        /// <inheritdoc />
        public string? Validar(T datos) => _fecha(datos) == default ? _mensaje : null;
    }

    /// Regla que exige que una fecha de inicio sea estrictamente anterior a una fecha de cierre.
    public sealed class InicioAnteriorACierreRegla<T> : IRegla<T>
    {
        private readonly Func<T, DateTime> _inicio;
        private readonly Func<T, DateTime> _cierre;
        private readonly string _mensaje;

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
