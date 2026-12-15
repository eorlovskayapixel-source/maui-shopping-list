using MauiDemoApp.Views;
using MauiDemoApp.ViewModels;

namespace MauiDemoApp
{
    public partial class MainPage : ContentPage
    {
        
         
        public MainPage()
        {
            InitializeComponent();

            BindingContext = new MainViewModel();
        }

        
    }
}
