using Microsoft.AspNetCore.Diagnostics;

namespace Administradores.API.Extensions
{
    /// <summary>
    /// Extensiones para configurar el pipeline HTTP de la aplicación.
    /// </summary>
    public static class WebApplicationExtensions
    {
        /// <summary>
        /// Convierte las excepciones no controladas en respuestas Problem Details:
        /// 400 si el cuerpo de la solicitud no pudo deserializarse y 500 en cualquier otro caso.
        /// </summary>
        public static WebApplication UseGlobalExceptionHandling(this WebApplication app)
        {
            app.UseExceptionHandler(exceptionHandlerApp =>
            {
                exceptionHandlerApp.Run(async context =>
                {
                    var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;

                    if (exception is BadHttpRequestException)
                    {
                        context.Response.StatusCode = StatusCodes.Status400BadRequest;

                        await Results.Problem(
                            statusCode: StatusCodes.Status400BadRequest,
                            title: "Solicitud inválida",
                            detail: "El cuerpo de la solicitud contiene datos inválidos o incompatibles con los tipos esperados."
                        ).ExecuteAsync(context);

                        return;
                    }

                    await Results.Problem(
                        statusCode: StatusCodes.Status500InternalServerError,
                        title: "Error interno del servidor",
                        detail: "Ocurrió un error inesperado al procesar la solicitud."
                    ).ExecuteAsync(context);
                });
            });

            return app;
        }

        /// <summary>
        /// Expone el documento OpenAPI y la interfaz de Swagger UI.
        /// </summary>
        public static WebApplication UseApiDocumentation(this WebApplication app)
        {
            app.MapOpenApi();

            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("../openapi/v1.json", "Administradores API v1");
            });

            return app;
        }
    }
}
