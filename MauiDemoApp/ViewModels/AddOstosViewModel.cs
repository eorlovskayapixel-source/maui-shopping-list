using CommunityToolkit.Mvvm.ComponentModel;


namespace MauiDemoApp.ViewModels
{
    public partial class AddOstosViewModel: ObservableObject
    {
        [ObservableProperty]
        private string nimi = string.Empty;

        [ObservableProperty]
        private string lisatiedot = string.Empty;

        [ObservableProperty]
        private bool pysyva;
    }
}
