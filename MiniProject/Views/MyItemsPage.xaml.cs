// קוד הדף של מסך "החפצים שלי".
// מחבר את הדף ל-ViewModel וטוען את החפצים בכל כניסה למסך.
using MiniProject.ViewModels;

namespace MiniProject.Views;

public partial class MyItemsPage : ContentPage
{
	// ה-ViewModel של הדף
	private readonly MyItemsViewModel _vm;
	// בנאי: מקבל את ה-ViewModel מה-DI ומגדיר אותו כ-BindingContext
	public MyItemsPage(MyItemsViewModel vm)
	{
		InitializeComponent();
		_vm = vm;
		BindingContext = vm;
	}
    // בכל הופעה של הדף (גם בחזרה ממסך ההוספה): טעינת החפצים מחדש
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }
}