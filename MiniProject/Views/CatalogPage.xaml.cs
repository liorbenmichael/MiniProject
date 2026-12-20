using MiniProject.ViewModels;
namespace MiniProject.Views;

public partial class CatalogPage : ContentPage
{
    private readonly CatalogViewModel _vm;

    public CatalogPage(CatalogViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }
}