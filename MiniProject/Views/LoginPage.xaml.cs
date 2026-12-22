// קוד הדף של מסך ההתחברות.
// מחבר את הדף ל-LoginViewModel.
using MiniProject.ViewModels;
namespace MiniProject.Views;

public partial class LoginPage : ContentPage
{
	// בנאי: מקבל את ה-ViewModel מה-DI ומגדיר אותו כ-BindingContext
	public LoginPage(LoginViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}