using MiniProject.ViewModels;
namespace MiniProject.Views;

public partial class AdminUsersPage : ContentPage
{
    private readonly AdminUsersViewModel _vm;

    public AdminUsersPage(AdminUsersViewModel vm)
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