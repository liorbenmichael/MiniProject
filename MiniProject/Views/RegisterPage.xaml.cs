// קוד הדף של מסך ההרשמה.
// מחבר את הדף ל-RegisterViewModel.
using MiniProject.ViewModels;
namespace MiniProject.Views;

public partial class RegisterPage : ContentPage
{
	// בנאי: מקבל את ה-ViewModel מה-DI ומגדיר אותו כ-BindingContext
	public RegisterPage(RegisterViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}