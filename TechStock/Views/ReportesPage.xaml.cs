using TechStock.ViewModels;

namespace TechStock.Views;

public partial class ReportesPage : ContentPage
{
    private readonly ReportesViewModel _viewModel;

    public ReportesPage(ReportesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CargarAsync();
    }
}
