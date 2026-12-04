using Administradores.API.Http;
using Administradores.BR.Interfaces.Services;
using Administradores.Models.Administradores.DTOs;
using Administradores.Models.Administradores.Models;

namespace Administradores.API.Endpoints
{
    /// <summary>
    /// Define los endpoints del módulo de administradores.
    /// </summary>
    public static class AdministradoresEndpoints
    {
        /// <summary>
        /// Registra los endpoints de administradores bajo la ruta <c>/api/admin</c>.
        /// </summary>
        public static IEndpointRouteBuilder MapAdministradoresEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/admin").WithTags("Administradores");

            group.MapGet("/", async (IAdministradorService service, IRespuestaErrorResolvedor resolvedor) =>
                (await service.ListarAsync()).ToHttpResult(resolvedor, data => Results.Ok(data)))
                .WithSummary("Listado de administradores")
                .WithDescription("Devuelve un listado de todos los administradores registrados en el sistema")
                .Produces<IEnumerable<Administrador>>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status500InternalServerError);

            group.MapGet("/{id:int}", async (int id, IAdministradorService service, IRespuestaErrorResolvedor resolvedor) =>
                (await service.ObtenerPorIdAsync(id)).ToHttpResult(resolvedor, data => Results.Ok(data)))
                .WithSummary("Consulta de administrador por ID")
                .WithDescription("Devuelve los datos actuales de un administrador, incluida su versión (Row_Version), que debe enviarse al editarlo para detectar modificaciones concurrentes.")
                .Produces<Administrador>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status500InternalServerError);

            group.MapPost("/", async (CrearAdminDto admin, IAdministradorService service, IRespuestaErrorResolvedor resolvedor) =>
                (await service.CrearAsync(admin)).ToHttpResult(resolvedor, _ =>
                    Results.Created("/api/admin", new { mensaje = "Administrador creado correctamente." })))
                .WithSummary("Alta de administrador")
                .WithDescription("Registra un nuevo administrador en el sistema.")
                .Produces(StatusCodes.Status201Created)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status409Conflict)
                .ProducesProblem(StatusCodes.Status500InternalServerError);

            group.MapPut("/{id}", async (int id, EditarAdminDto admin, IAdministradorService service, IRespuestaErrorResolvedor resolvedor) =>
                (await service.EditarAsync(id, admin)).ToHttpResult(resolvedor, _ =>
                    Results.Ok(new { mensaje = "Administrador modificado correctamente." })))
                .WithSummary("Editar administrador")
                .WithDescription("Actualiza los datos de un administrador mediante su ID. Valida los campos obligatorios, las longitudes, la existencia del administrador y la unicidad del DNI y del nombre de usuario. Requiere la Row_Version obtenida al consultarlo: si otro usuario lo modificó mientras tanto, responde 409.")
                .Produces(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status409Conflict)
                .ProducesProblem(StatusCodes.Status500InternalServerError);

            group.MapDelete("/{id}", async (int id, IAdministradorService service, IRespuestaErrorResolvedor resolvedor) =>
                (await service.EliminarAsync(id)).ToHttpResult(resolvedor, _ =>
                    Results.Ok(new { mensaje = "Administrador eliminado correctamente." })))
                .WithSummary("Eliminar administrador")
                .WithDescription("Elimina un administrador mediante su ID. No permite eliminar al superadministrador.")
                .Produces(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status409Conflict)
                .ProducesProblem(StatusCodes.Status500InternalServerError);

            group.MapPost("/login", async (AdminLoginRequestDto data, IAdministradorService service, IRespuestaErrorResolvedor resolvedor) =>
                (await service.LoguearAsync(data.Usuario!, data.Contrasena!)).ToHttpResult(resolvedor, mensaje =>
                    Results.Ok(new { mensaje })))
                .WithSummary("Inicio de sesión del administrador")
                .WithDescription("Verifica las credenciales del administrador y devuelve el resultado del inicio de sesión.")
                .Produces(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .ProducesProblem(StatusCodes.Status500InternalServerError);

            group.MapGet("/exportar-estudiantes", async (IAdministradorService service, IRespuestaErrorResolvedor resolvedor) =>
                (await service.ExportarEstudiantesExcelAsync()).ToHttpResult(resolvedor, data => Results.Ok(data)))
                .WithSummary("Exportar estudiantes para Excel")
                .WithDescription("Devuelve un listado de estudiantes inscritos con su información académica.")
                .Produces<IEnumerable<EstudianteExportacionDto>>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status500InternalServerError);

            return app;
        }
    }
}
