using Microsoft.AspNetCore.Mvc;
using TechStock.API.Data;
using TechStock.API.Models;
using TechStock.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("dbconfig.json", optional: true, reloadOnChange: false)
    .AddEnvironmentVariables()
    .AddCommandLine(args);

builder.Services.Configure<OpcionesBaseDatos>(builder.Configuration.GetSection(OpcionesBaseDatos.Seccion));
builder.Services.PostConfigure<OpcionesBaseDatos>(opciones =>
{
    if (string.IsNullOrWhiteSpace(opciones.Url))
        opciones.Url = builder.Configuration["MYSQL_URL"];
});

builder.Services.AddSingleton<BaseDatos>();
builder.Services.AddScoped<ProductoRepositorio>();
builder.Services.AddScoped<CategoriaRepositorio>();
builder.Services.AddScoped<MovimientoRepositorio>();
builder.Services.AddScoped<ReporteRepositorio>();

builder.Services.AddScoped<ProductoService>();
builder.Services.AddScoped<CategoriaService>();
builder.Services.AddScoped<MovimientoService>();
builder.Services.AddScoped<ReporteService>();

builder.Services.AddExceptionHandler<ManejadorExcepciones>();
builder.Services.AddProblemDetails();

builder.Services
    .AddControllers(opciones =>
        opciones.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true)
    .ConfigureApiBehaviorOptions(opciones =>
        opciones.InvalidModelStateResponseFactory = contexto =>
        {
            var problema = new ValidationProblemDetails(contexto.ModelState)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Datos no válidos",
                Detail = "El cuerpo de la solicitud no tiene un formato JSON válido o contiene tipos de dato incorrectos."
            };
            return new BadRequestObjectResult(problema);
        });

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(opciones =>
    {
        opciones.SwaggerEndpoint("/openapi/v1.json", "TechStock API v1");
        opciones.DocumentTitle = "TechStock API";
    });
}
else
{
    app.UseHttpsRedirection();
}

app.MapControllers();
app.MapGet("/", () => Results.Redirect(app.Environment.IsDevelopment() ? "/swagger" : "/api/estado"))
   .ExcludeFromDescription();

try
{
    var opciones = app.Services.GetRequiredService<Microsoft.Extensions.Options.IOptions<OpcionesBaseDatos>>().Value;
    app.Logger.LogInformation("TechStock.API usará MySQL en {Destino}", opciones.DescribirDestino());
}
catch (ConfiguracionBaseDatosException ex)
{
    app.Logger.LogWarning("MySQL sin configurar: {Mensaje}", ex.Message);
}

app.Run();
