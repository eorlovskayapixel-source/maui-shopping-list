using MauiDemoApp.Views;
using MauiDemoApp.ViewModels;


namespace MauiDemoApp
{
    public partial class MainPage : ContentPage
    {
        private readonly MainViewModel _viewModel;
         
        public MainPage(MainViewModel viewModel)
        {
            InitializeComponent();

            this._viewModel = viewModel;
            BindingContext = _viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            _viewModel.LoadOstoksetCommand.Execute(null);
            
        }
        
    }
}
