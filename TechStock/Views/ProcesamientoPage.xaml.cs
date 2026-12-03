using TechStock.ViewModels;

namespace TechStock.Views;

public partial class ProcesamientoPage : ContentPage
{
    public ProcesamientoPage(ProcesamientoViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
