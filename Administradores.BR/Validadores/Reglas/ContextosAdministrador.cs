namespace Administradores.BR.Validadores.Reglas
{
    /// <summary>
    /// Datos normalizados de un administrador que se va a dar de alta.
    /// </summary>
    public sealed record AltaAdministrador(
        string Nombre,
        string Dni,
        string TipoDni,
        string Usuario,
        string Contrasena);

    /// <summary>
    /// Datos normalizados de un administrador que se va a modificar.
    /// </summary>
    /// <param name="Id">Identificador del administrador.</param>
    /// <param name="Version">Versión de fila que el cliente obtuvo al consultarlo.</param>
    public sealed record EdicionAdministrador(
        int Id,
        string Nombre,
        string Dni,
        string TipoDni,
        string Usuario,
        string Contrasena,
        byte[]? Version);

    /// <summary>
    /// Datos de un administrador que se va a eliminar.
    /// </summary>
    public sealed record EliminacionAdministrador(int Id);
}
