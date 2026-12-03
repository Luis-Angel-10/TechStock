using System.Globalization;

namespace TechStock;

public partial class App : Application
{
    public App()
    {
        var cultura = new CultureInfo("es-MX");
        CultureInfo.DefaultThreadCurrentCulture = cultura;
        CultureInfo.DefaultThreadCurrentUICulture = cultura;
        CultureInfo.CurrentCulture = cultura;
        CultureInfo.CurrentUICulture = cultura;

        InitializeComponent();

        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState) =>
        new(new AppShell())
        {
            Title = "TechStock",
            MinimumWidth = 420,
            MinimumHeight = 600
        };
}
