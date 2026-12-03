using TechStock.ViewModels;

namespace TechStock.Views;

public partial class ProductoFormularioPage : ContentPage
{
    private readonly ProductoFormularioViewModel _viewModel;

    public ProductoFormularioPage(ProductoFormularioViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InicializarAsync();
    }
}
