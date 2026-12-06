namespace Administradores.BR.Validadores.Reglas
{
    /// Eslabón de una cadena de responsabilidad asíncrona. Evalúa una condición de negocio
    /// que puede requerir consultar la base de datos y, si no se cumple, informa la <see cref="Falla"/>.
    public interface IReglaAsync<in T>
    {
        /// Evalúa la regla sobre los datos recibidos.
        /// Devuelve:
        /// La <see cref="Falla"/> si la regla no se cumple; de lo contrario, <see langword="null"/>
        /// para que la cadena continúe con el siguiente eslabón.
        Task<Falla?> ValidarAsync(T datos);
    }
}
