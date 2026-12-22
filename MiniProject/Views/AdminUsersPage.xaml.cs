// קוד הדף של מסך ניהול המשתמשים.
// מחבר את הדף ל-ViewModel וטוען את המשתמשים בכל כניסה למסך.
using MiniProject.ViewModels;
namespace MiniProject.Views;

public partial class AdminUsersPage : ContentPage
{
    // ה-ViewModel של הדף
    private readonly AdminUsersViewModel _vm;

    // בנאי: מקבל את ה-ViewModel מה-DI ומגדיר אותו כ-BindingContext
    public AdminUsersPage(AdminUsersViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    // בכל הופעה של הדף: טעינת רשימת המשתמשים מחדש
    protected override async void OnAppearing() 
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }
}