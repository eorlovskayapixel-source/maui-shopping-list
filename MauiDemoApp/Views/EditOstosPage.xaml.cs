using MauiDemoApp.ViewModels;

namespace MauiDemoApp.Views;

public partial class EditOstosPage : ContentPage
{
    public EditOstosPage(EditOstosViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}