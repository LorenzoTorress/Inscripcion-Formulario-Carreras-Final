using Administradores.API.Http;
using Administradores.API.Http.ClasesEstrategias;
using Administradores.BR.Interfaces.Repositories;
using Administradores.BR.Interfaces.Services;
using Administradores.BR.Interfaces.Validators;
using Administradores.BR.Services;
using Administradores.BR.Validadores;
using Administradores.DA.Repositories;

namespace Administradores.API.Extensions
{
    /// <summary>
    /// Extensiones para registrar los servicios de la aplicación en el contenedor de dependencias.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Registra repositorios, validadores y servicios de negocio.
        /// </summary>
        public static IServiceCollection AddAdministradoresServices(this IServiceCollection services, string connectionString)
        {
            services.AddSingleton<IAdministradorRepository>(_ => new AdministradorRepository(connectionString));
            services.AddSingleton<IHabilitacionFormularioRepository>(_ => new HabilitacionFormularioRepository(connectionString));

            services.AddSingleton<IAdministradorValidator, AdministradorValidador>();
            services.AddSingleton<IHabilitacionFormularioValidator, HabilitacionFormularioValidador>();

            services.AddSingleton<IAdministradorService, AdministradorService>();
            services.AddSingleton<IHabilitacionFormularioService, HabilitacionFormularioService>();

            return services;
        }

        /// <summary>
        /// Registra las estrategias de manejo de errores (patrón Strategy) y su resolvedor.
        /// Cada estrategia se registra como <see cref="IRespuestaErrorStrategy"/> para que el
        /// resolvedor las reciba todas juntas.
        /// </summary>
        public static IServiceCollection AddRespuestasDeError(this IServiceCollection services)
        {
            services.AddSingleton<IRespuestaErrorStrategy, RespuestaErrorValidacion>();
            services.AddSingleton<IRespuestaErrorStrategy, RespuestaErrorNotFound>();
            services.AddSingleton<IRespuestaErrorStrategy, RespuestaErrorConflict>();
            services.AddSingleton<IRespuestaErrorStrategy, RespuestaErrorNoAutorizada>();
            services.AddSingleton<IRespuestaErrorStrategy, RespuestaErrorInesperado>();
            services.AddSingleton<IRespuestaErrorResolvedor, RespuestaErrorResolvedor>();

            return services;
        }

        /// <summary>
        /// Configura la política de CORS que permite el acceso desde el frontend.
        /// </summary>
        public static IServiceCollection AddFrontendCors(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("FrontendPolicy", policy =>
                {
                    policy
                        .WithOrigins(
                            "http://127.0.0.1:5500",
                            "http://localhost:5500",
                            "https://admin.tupac.edu.ar")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            return services;
        }
    }
}
