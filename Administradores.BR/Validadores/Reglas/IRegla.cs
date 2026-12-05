namespace Administradores.BR.Validadores.Reglas
{
    /// <summary>
    /// Representa una regla de validación individual y autocontenida que se aplica
    /// sobre un conjunto de datos de tipo <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">Tipo de dato que valida la regla.</typeparam>
    public interface IRegla<in T>
    {
        /// <summary>
        /// Evalúa la regla sobre los datos recibidos.
        /// </summary>
        /// <param name="datos">Datos que se desea validar.</param>
        /// <returns>
        /// Un mensaje descriptivo si la regla no se cumple; de lo contrario, <see langword="null"/>.
        /// </returns>
        string? Validar(T datos);
    }
}
