namespace Administradores.BR.Validadores.Reglas
{
    /// Regla que exige que se informe la versión del registro que se está editando.
    /// Sin ella no es posible detectar si otro usuario modificó el registro en el medio.
    public sealed class VersionObligatoriaRegla<T> : IRegla<T>
    {
        private readonly Func<T, byte[]?> _version;
        private readonly string _mensaje;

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
