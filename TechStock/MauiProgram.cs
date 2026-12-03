using Microsoft.Extensions.Logging;
using TechStock.Services;
using TechStock.Services.Pdf;
using TechStock.ViewModels;
using TechStock.Views;

namespace TechStock;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<ApiCliente>();
        builder.Services.AddSingleton<ProductoApiService>();
        builder.Services.AddSingleton<CategoriaApiService>();
        builder.Services.AddSingleton<MovimientoApiService>();
        builder.Services.AddSingleton<ReporteApiService>();

        builder.Services.AddSingleton<DialogoService>();
        builder.Services.AddSingleton<NavegacionService>();
        builder.Services.AddSingleton<ProcesamientoService>();
        builder.Services.AddSingleton<ReportePdfService>();
        builder.Services.AddSingleton<ArchivoPdfService>();

        builder.Services.AddTransient<InicioViewModel>();
        builder.Services.AddTransient<ProductosViewModel>();
        builder.Services.AddTransient<ProductoDetalleViewModel>();
        builder.Services.AddTransient<ProductoFormularioViewModel>();
        builder.Services.AddTransient<CategoriasViewModel>();
        builder.Services.AddTransient<ReportesViewModel>();
        builder.Services.AddTransient<ProcesamientoViewModel>();

        builder.Services.AddTransient<InicioPage>();
        builder.Services.AddTransient<ProductosPage>();
        builder.Services.AddTransient<ProductoDetallePage>();
        builder.Services.AddTransient<ProductoFormularioPage>();
        builder.Services.AddTransient<CategoriasPage>();
        builder.Services.AddTransient<ReportesPage>();
        builder.Services.AddTransient<ProcesamientoPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
