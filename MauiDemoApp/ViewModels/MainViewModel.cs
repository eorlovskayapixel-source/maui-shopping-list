using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.Specialized;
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

        public int OstosMaara => Ostokset.Count;

        public int Ostettavat
        {
            get
            {
                int maara = 0;
                foreach (Ostos ostos in Ostokset)
                {
                    if (ostos.Ostettu == false)
                    {
                        maara = maara + 1;
                    }
                }
                return maara;
            }
        }

        public int Ostetut
        {
            get
            {
                int maara = 0;
                foreach (Ostos ostos in Ostokset)
                {
                    if (ostos.Ostettu == true)
                    {
                        maara = maara + 1;
                    }
                }
                return maara;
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
            Ostokset.CollectionChanged += OnOstoksetChanged;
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
                StatusMessage = string.Empty; 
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
        private async Task DeleteOstos(Ostos ostos) 
        { 
            if (ostos is null)
                return;
            try 
            {
                await _repo.RemoveAsync(ostos);
                StatusMessage = $"Ostos poistettu. Ostoksia yhteensä: {Ostokset.Count}";
            } 
            catch (Exception ex) 
            {
                StatusMessage = $"Poistaminen epäonnistui: {ex.Message}";
            }
            
        }

        private void OnOstoksetChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged(nameof(OstosMaara)); //готовый метод из ObservableObject, который отправляет сигнал «свойство изменилось».
            OnPropertyChanged(nameof(Ostettavat));
            OnPropertyChanged(nameof(Ostetut));            
        }
    }
}
