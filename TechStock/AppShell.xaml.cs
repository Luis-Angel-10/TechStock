using TechStock.Helpers;
using TechStock.Views;

namespace TechStock;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(Rutas.ProductoDetalle, typeof(ProductoDetallePage));
        Routing.RegisterRoute(Rutas.ProductoFormulario, typeof(ProductoFormularioPage));
    }
}
