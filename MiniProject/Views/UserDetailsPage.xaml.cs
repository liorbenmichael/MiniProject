// קוד הדף של מסך "הפרטים שלי".
// מחבר את הדף ל-ViewModel וטוען את פרטי המשתמש בכל כניסה למסך.
using MiniProject.ViewModels;
namespace MiniProject.Views;

public partial class UserDetailsPage : ContentPage
{
    // ה-ViewModel של הדף
    private readonly UserDetailsViewModel _vm;

    // בנאי: מקבל את ה-ViewModel מה-DI ומגדיר אותו כ-BindingContext
    public UserDetailsPage(UserDetailsViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    // בכל הופעה של הדף: טעינת פרטי המשתמש המחובר
    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.LoadUser();
    }
}