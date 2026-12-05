namespace Administradores.BR.Validadores.Reglas
{
    /// <summary>
    /// Eslabón de una cadena de responsabilidad asíncrona. Evalúa una condición de negocio
    /// que puede requerir consultar la base de datos y, si no se cumple, informa la <see cref="Falla"/>.
    /// </summary>
    /// <typeparam name="T">Tipo de dato que evalúa la regla.</typeparam>
    public interface IReglaAsync<in T>
    {
        /// <summary>
        /// Evalúa la regla sobre los datos recibidos.
        /// </summary>
        /// <param name="datos">Datos que se desea validar.</param>
        /// <returns>
        /// La <see cref="Falla"/> si la regla no se cumple; de lo contrario, <see langword="null"/>
        /// para que la cadena continúe con el siguiente eslabón.
        /// </returns>
        Task<Falla?> ValidarAsync(T datos);
    }
}
