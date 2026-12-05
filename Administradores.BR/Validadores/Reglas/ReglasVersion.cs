namespace Administradores.BR.Validadores.Reglas
{
    /// <summary>
    /// Regla que exige que se informe la versión del registro que se está editando.
    /// Sin ella no es posible detectar si otro usuario modificó el registro en el medio.
    /// </summary>
    /// <typeparam name="T">Tipo de dato que contiene la versión.</typeparam>
    public sealed class VersionObligatoriaRegla<T> : IRegla<T>
    {
        private readonly Func<T, byte[]?> _version;
        private readonly string _mensaje;

        /// <param name="version">Función que obtiene la versión del registro.</param>
        /// <param name="mensaje">Mensaje devuelto cuando la versión no fue informada.</param>
        public VersionObligatoriaRegla(Func<T, byte[]?> version, string mensaje)
        {
            _version = version;
            _mensaje = mensaje;
        }

        /// <inheritdoc />
        public string? Validar(T datos)
            => _version(datos) is { Length: > 0 } ? null : _mensaje;
    }
}
