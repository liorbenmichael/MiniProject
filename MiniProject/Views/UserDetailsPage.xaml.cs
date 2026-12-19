using MiniProject.ViewModels;
namespace MiniProject.Views;

public partial class UserDetailsPage : ContentPage
{
    private readonly UserDetailsViewModel _vm;

    public UserDetailsPage(UserDetailsViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.LoadUser();
    }
}