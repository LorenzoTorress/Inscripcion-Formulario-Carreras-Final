namespace Administradores.BR.Validadores.Reglas
{
    /// Patrón Chain of Responsibility asíncrono: recorre las reglas en orden y se detiene
    /// en la primera que no se cumple, sin evaluar las siguientes (por lo tanto, sin
    /// realizar sus consultas a la base de datos).
    public sealed class CadenaDeReglasAsync<T>
    {
        private readonly IReadOnlyList<IReglaAsync<T>> _reglas;
        /// Inicializa la cadena con las reglas que se evaluarán, en el orden indicado.
        public CadenaDeReglasAsync(params IReglaAsync<T>[] reglas)
        {
            _reglas = reglas;
        }

        /// Evalúa las reglas en orden y devuelve la primera falla encontrada.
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
