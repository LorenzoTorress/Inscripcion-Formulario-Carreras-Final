using Administradores.Models.Results;

namespace Administradores.BR.Validadores.Reglas
{
    /// Describe el motivo por el que una regla de negocio no se cumplió,
    /// junto con la clasificación del error que luego se traduce a una respuesta HTTP.
    public sealed record Falla(string Mensaje, ErrorType Tipo);
}
