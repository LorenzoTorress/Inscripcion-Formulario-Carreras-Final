using Administradores.API.Http;
using Administradores.BR.Interfaces.Services;
using Administradores.Models.Formularios.DTOs;
using Administradores.Models.Formularios.Models;

namespace Administradores.API.Endpoints
{
    /// <summary>
    /// Define los endpoints del módulo de habilitación de formularios.
    /// </summary>
    public static class FormulariosEndpoints
    {
        /// <summary>
        /// Registra los endpoints de formularios bajo la ruta <c>/api</c>.
        /// </summary>
        public static IEndpointRouteBuilder MapFormulariosEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api").WithTags("Formularios");

            group.MapGet("/formularios", async (IHabilitacionFormularioService service, IRespuestaErrorResolvedor resolvedor) =>
                (await service.GetAllAsync()).ToHttpResult(resolvedor, data => Results.Ok(data)))
                .WithSummary("Listado de formularios")
                .WithDescription("Devuelve un listado de todos los formularios registrados en el sistema.")
                .Produces<IEnumerable<HabilitacionFormulario>>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status500InternalServerError);

            group.MapGet("/formularios/{id:int}", async (int id, IHabilitacionFormularioService service, IRespuestaErrorResolvedor resolvedor) =>
                (await service.ObtenerPorIdAsync(id)).ToHttpResult(resolvedor, data => Results.Ok(data)))
                .WithSummary("Consulta de formulario por ID")
                .WithDescription("Devuelve los datos actuales de un formulario, incluida su versión (Row_Version), que debe enviarse al editarlo para detectar modificaciones concurrentes.")
                .Produces<HabilitacionFormulario>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status500InternalServerError);

            group.MapPost("/formularios", async (CrearHabilitacionFormularioDto data, IHabilitacionFormularioService service, IRespuestaErrorResolvedor resolvedor) =>
                (await service.CrearAsync(data)).ToHttpResult(resolvedor, _ =>
                    Results.Created("/api/formularios", new { mensaje = "Formulario creado correctamente." })))
                .WithSummary("Alta de formulario")
                .WithDescription("Crea un nuevo formulario en el sistema.")
                .Produces(StatusCodes.Status201Created)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status409Conflict)
                .ProducesProblem(StatusCodes.Status500InternalServerError);

            group.MapPut("/formularios/{id}", async (int id, EditarHabilitacionFormularioDto data, IHabilitacionFormularioService service, IRespuestaErrorResolvedor resolvedor) =>
                (await service.EditarAsync(id, data)).ToHttpResult(resolvedor, _ =>
                    Results.Ok(new { mensaje = "Formulario actualizado correctamente." })))
                .WithSummary("Editar formulario")
                .WithDescription("Actualiza las fechas y el estado de un formulario mediante su ID. Requiere la Row_Version obtenida al consultarlo: si otro usuario lo modificó mientras tanto, responde 409.")
                .Produces(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status409Conflict)
                .ProducesProblem(StatusCodes.Status500InternalServerError);

            group.MapDelete("/formularios/{id}", async (int id, IHabilitacionFormularioService service, IRespuestaErrorResolvedor resolvedor) =>
                (await service.EliminarAsync(id)).ToHttpResult(resolvedor, _ =>
                    Results.Ok(new { mensaje = "Formulario eliminado correctamente." })))
                .WithSummary("Eliminar formulario")
                .WithDescription("Elimina un formulario del sistema mediante su ID.")
                .Produces(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status500InternalServerError);

            // La ruta se mantiene en singular porque el frontend ya la consume así.
            group.MapGet("/formulario/disponibilidad", async (IHabilitacionFormularioService service, IRespuestaErrorResolvedor resolvedor) =>
                (await service.EstaDisponibleAsync()).ToHttpResult(resolvedor, data => Results.Ok(data)))
                .WithSummary("Obtener formulario disponible")
                .WithDescription("Devuelve el formulario habilitado o cuyo ciclo de inscripción está vigente. Si no hay ninguno disponible, devuelve null.")
                .Produces<HabilitacionFormulario>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status500InternalServerError);

            return app;
        }
    }
}
