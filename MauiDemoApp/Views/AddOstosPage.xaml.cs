using MauiDemoApp.ViewModels;
namespace MauiDemoApp.Views;

public partial class AddOstosPage : ContentPage
{
    public AddOstosPage(AddOstosViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}