// קוד הדף של מסך הקטלוג.
// מחבר את הדף ל-ViewModel וטוען קטגוריות וחפצים בכל כניסה למסך.
using MiniProject.ViewModels;
namespace MiniProject.Views;

public partial class CatalogPage : ContentPage
{
    // ה-ViewModel של הדף
    private readonly CatalogViewModel _vm;

    // בנאי: מקבל את ה-ViewModel מה-DI ומגדיר אותו כ-BindingContext
    public CatalogPage(CatalogViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    // בכל הופעה של הדף: טעינת הקטגוריות והחפצים מחדש
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }
}