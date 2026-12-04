using Administradores.API.Endpoints;
using Administradores.API.Extensions;

var builder = WebApplication.CreateBuilder(args);

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "No se encontró la cadena de conexión DefaultConnection.");

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi(options =>
{
    options.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_0;
});
builder.Services.AddAdministradoresServices(connectionString);
builder.Services.AddRespuestasDeError();
builder.Services.AddFrontendCors();

var app = builder.Build();

app.UseGlobalExceptionHandling();
app.UseStatusCodePages();
app.UseCors("FrontendPolicy");
app.UseApiDocumentation();
app.UseHttpsRedirection();

app.MapAdministradoresEndpoints();
app.MapFormulariosEndpoints();

app.Run();
