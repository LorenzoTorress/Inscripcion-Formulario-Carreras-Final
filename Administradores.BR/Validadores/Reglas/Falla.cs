using Administradores.Models.Results;

namespace Administradores.BR.Validadores.Reglas
{
    /// <summary>
    /// Describe el motivo por el que una regla de negocio no se cumplió,
    /// junto con la clasificación del error que luego se traduce a una respuesta HTTP.
    /// </summary>
    /// <param name="Mensaje">Mensaje descriptivo del incumplimiento.</param>
    /// <param name="Tipo">Clasificación del error (conflicto, inexistente, etc.).</param>
    public sealed record Falla(string Mensaje, ErrorType Tipo);
}
