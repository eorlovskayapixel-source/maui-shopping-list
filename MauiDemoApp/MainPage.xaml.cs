using MauiDemoApp.Views;
using MauiDemoApp.ViewModels;

namespace MauiDemoApp
{
    public partial class MainPage : ContentPage
    {
        private readonly MainViewModel viewModel;
         
        public MainPage()
        {
            InitializeComponent();

            viewModel = new MainViewModel();
            BindingContext = viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (viewModel.Ostokset.Count == 0) 
            {
                viewModel.LoadOstoksetCommand.Execute(null);
            }
        }
        
    }
}
