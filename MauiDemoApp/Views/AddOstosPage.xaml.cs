using MauiDemoApp.ViewModels;
namespace MauiDemoApp.Views;

public partial class AddOstosPage : ContentPage
{
	public AddOstosPage()
	{
		InitializeComponent();
        BindingContext = new AddOstosViewModel();
    }
}