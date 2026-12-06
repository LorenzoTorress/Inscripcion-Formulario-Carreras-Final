namespace Administradores.BR.Validadores.Reglas
{
    /// Datos normalizados de un administrador que se va a dar de alta.
    public sealed record AltaAdministrador(
        string Nombre,
        string Dni,
        string TipoDni,
        string Usuario,
        string Contrasena);

    /// Datos normalizados de un administrador que se va a modificar.
    public sealed record EdicionAdministrador(
        int Id,
        string Nombre,
        string Dni,
        string TipoDni,
        string Usuario,
        string Contrasena,
        byte[]? Version);

    /// Datos de un administrador que se va a eliminar.
    public sealed record EliminacionAdministrador(int Id);
}
