using MiniProject.ViewModels;
namespace MiniProject.Views;

public partial class AddItemPage : ContentPage
{
    private readonly AddItemViewModel _vm;

    public AddItemPage(AddItemViewModel vm)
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