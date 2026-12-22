// קוד הדף של מסך העלאת חפץ.
// מחבר את הדף ל-ViewModel וטוען נתונים בכל כניסה למסך.
using MiniProject.ViewModels;
namespace MiniProject.Views;

public partial class AddItemPage : ContentPage
{
    // ה-ViewModel של הדף
    private readonly AddItemViewModel _vm;

    // בנאי: מקבל את ה-ViewModel מה-DI ומגדיר אותו כ-BindingContext
    public AddItemPage(AddItemViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    // בכל הופעה של הדף: איפוס הטופס וטעינת הקטגוריות
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }
}