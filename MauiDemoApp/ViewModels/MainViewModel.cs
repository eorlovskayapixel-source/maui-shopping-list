using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiDemoApp.Views;
using MauiDemoApp.Models;
using System.Collections.ObjectModel;


namespace MauiDemoApp.ViewModels
{
    public partial class MainViewModel: ObservableObject
    {
        [ObservableProperty]
        private string pageTitle = "Ostoslista";

        public ObservableCollection<Ostos> Ostokset { get; } = new();

        public MainViewModel()
        {
            Ostokset.Add( new Ostos 
            {
                Id = 1,
                Nimi = "Peruna 2 kg",
                Lisatiedot = "Lidl: 2,5 €/kg",
                Ostettu = false,
                Jarjestys = 1
            });
        }

        
        [RelayCommand]
        private async Task GoToAddOstos()
        {
            await Shell.Current.GoToAsync(nameof(AddOstosPage));
        }

        [RelayCommand]
        private async Task GoToAbout()
        {
            await Shell.Current.GoToAsync(nameof(AboutPage));
        }
    }
}
