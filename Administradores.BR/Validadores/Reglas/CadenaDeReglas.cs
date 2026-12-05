namespace Administradores.BR.Validadores.Reglas
{
    /// <summary>
    /// Ejecuta en orden una secuencia de reglas de validación y se detiene
    /// en la primera que no se cumple (cadena de responsabilidad).
    /// </summary>
    /// <typeparam name="T">Tipo de dato que validan las reglas.</typeparam>
    public sealed class CadenaDeReglas<T>
    {
        private readonly IReadOnlyList<IRegla<T>> _reglas;

        /// <summary>
        /// Inicializa la cadena con las reglas que se evaluarán, en el orden indicado.
        /// </summary>
        /// <param name="reglas">Reglas de validación ordenadas por prioridad.</param>
        public CadenaDeReglas(params IRegla<T>[] reglas)
        {
            _reglas = reglas;
        }

        /// <summary>
        /// Evalúa las reglas en orden y devuelve el primer error encontrado.
        /// </summary>
        /// <param name="datos">Datos que se desea validar.</param>
        /// <returns>
        /// El mensaje de la primera regla incumplida; <see langword="null"/> si todas se cumplen.
        /// </returns>
        public string? Validar(T datos)
        {
            foreach (var regla in _reglas)
            {
                var error = regla.Validar(datos);

                if (error is not null)
                {
                    return error;
                }
            }

            return null;
        }
    }
}
