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
        private void AddTestOstos() 
        {
            int nextId = Ostokset.Count + 1;

            Ostokset.Add(new Ostos
            {
                Id = nextId,
                Nimi = $"TestiOstos {nextId}",
                Ostettu = false,
                Jarjestys = nextId
            });
        }

        [RelayCommand]
        private async Task GoToAddOstos()
        {
            await Shell.Current.GoToAsync(nameof(AddOstosPage));
        }
    }
}
