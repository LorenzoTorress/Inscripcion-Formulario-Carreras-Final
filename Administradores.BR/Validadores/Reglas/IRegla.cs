namespace Administradores.BR.Validadores.Reglas
{
    /// Representa una regla de validación individual y autocontenida que se aplica sobre datos genericos.
    public interface IRegla<in T>
    {
        /// Evalúa la regla sobre los datos recibidos.
        string? Validar(T datos);
    }
}
