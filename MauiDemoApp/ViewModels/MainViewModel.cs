using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiDemoApp.Views;
using MauiDemoApp.Models;
using MauiDemoApp.Services;
using System.Collections.ObjectModel;


namespace MauiDemoApp.ViewModels
{
    public partial class MainViewModel: ObservableObject
    {
        private readonly OstosRepo _repo;

        public ObservableCollection<Ostos> Ostokset // lyh: public ObservableCollection<Ostos> Ostokset => repo.Ostokset;
        {
            get
            {
                return _repo.Ostokset;
            }
        }

        [ObservableProperty]
        private string _pageTitle = "Ostoslista";

        [ObservableProperty]
        private string _statusMessage = "Ei ole vielä ladattu.";

        [ObservableProperty]
        private bool _isLoading;

        public MainViewModel(OstosRepo repo) 
        { 
            this._repo = repo;
        }

        

        [RelayCommand]
        private async Task LoadOstokset()
        {
            if (IsLoading)//загрузку запускаем если загрузка еще не идет
                return;
            try 
            {
                IsLoading = true;
                StatusMessage = "Ladataan...";

                await _repo.LoadAsync();
                StatusMessage = $"Ladattu {Ostokset.Count} ostosta.";
            }
            catch (Exception ex) 
            {
                StatusMessage = $"Lataaminen epäonnistui: {ex.Message}.";//в продакшн-версии сообщение надо будет поменять
            }
            finally 
            { 
                IsLoading = false;
            }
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

        [RelayCommand]
        private void DeleteOstos(Ostos ostos) 
        { 
            if (ostos is null)
                return;

            _repo.Remove(ostos);
            StatusMessage = $"Ostos poistettu. Ostoksia yhteensä: {Ostokset.Count}";
        }
    }
}
