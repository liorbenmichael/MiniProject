// קוד הדף של מסך הדשבורד.
// מחבר את הדף ל-ViewModel וטוען את הסטטיסטיקות בכל כניסה למסך.
using MiniProject.ViewModels;
namespace MiniProject.Views;

public partial class DashboardPage : ContentPage
{
    // ה-ViewModel של הדף
    private readonly DashboardViewModel _vm;

    // בנאי: מקבל את ה-ViewModel מה-DI ומגדיר אותו כ-BindingContext
    public DashboardPage(DashboardViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    // בכל הופעה של הדף: טעינת הסטטיסטיקות מחדש
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }
}