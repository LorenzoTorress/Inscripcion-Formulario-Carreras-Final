namespace Administradores.BR.Validadores.Reglas
{
    /// Ejecuta en orden una secuencia de reglas de validación y se detiene
    /// en la primera que no se cumple (cadena de responsabilidad).
    public sealed class CadenaDeReglas<T>
    {
        private readonly IReadOnlyList<IRegla<T>> _reglas;
        public CadenaDeReglas(params IRegla<T>[] reglas)
        {
            _reglas = reglas;
        }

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
