namespace Administradores.BR.Validadores.Reglas
{
    /// <summary>
    /// Patrón Chain of Responsibility asíncrono: recorre las reglas en orden y se detiene
    /// en la primera que no se cumple, sin evaluar las siguientes (por lo tanto, sin
    /// realizar sus consultas a la base de datos).
    /// </summary>
    /// <typeparam name="T">Tipo de dato que validan las reglas.</typeparam>
    public sealed class CadenaDeReglasAsync<T>
    {
        private readonly IReadOnlyList<IReglaAsync<T>> _reglas;

        /// <summary>
        /// Inicializa la cadena con las reglas que se evaluarán, en el orden indicado.
        /// </summary>
        /// <param name="reglas">Reglas de negocio ordenadas por prioridad.</param>
        public CadenaDeReglasAsync(params IReglaAsync<T>[] reglas)
        {
            _reglas = reglas;
        }

        /// <summary>
        /// Evalúa las reglas en orden y devuelve la primera falla encontrada.
        /// </summary>
        /// <param name="datos">Datos que se desea validar.</param>
        /// <returns>
        /// La primera <see cref="Falla"/>; <see langword="null"/> si todas las reglas se cumplen.
        /// </returns>
        public async Task<Falla?> ValidarAsync(T datos)
        {
            foreach (var regla in _reglas)
            {
                var falla = await regla.ValidarAsync(datos);

                if (falla is not null)
                {
                    return falla;
                }
            }

            return null;
        }
    }
}
