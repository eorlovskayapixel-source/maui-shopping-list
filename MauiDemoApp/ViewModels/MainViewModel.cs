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

        public ObservableCollection<OstosRyhma> Ostokset { get; } = new(); 
        
        
        public int Ostettavat => _repo.Ostettavat.Count;

        public int Ostetut => _repo.Ostetut.Count;

        

        [ObservableProperty]
        private string _pageTitle = "Ostoslista";

        [ObservableProperty]
        private string _statusMessage = "Ei ole vielä ladattu.";

        [ObservableProperty]
        private bool _isLoading;

        public MainViewModel(OstosRepo repo) 
        { 
            this._repo = repo;
            Ostokset.Add(_repo.Ostettavat);
            Ostokset.Add(_repo.Ostetut);

            _repo.Ostettavat.CollectionChanged += OnOstoksetChanged;
            _repo.Ostetut.CollectionChanged += OnOstoksetChanged;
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

        

        private void OnOstoksetChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            
            OnPropertyChanged(nameof(Ostettavat));
            OnPropertyChanged(nameof(Ostetut));            
        }

        [RelayCommand]
        private async Task GoToEditOstos(Ostos ostos)
        {
            if (ostos == null)
                return;

            Dictionary<string, object> parametrit = new Dictionary<string, object>();
            parametrit.Add("Ostos", ostos);
            await Shell.Current.GoToAsync(nameof(EditOstosPage), parametrit);

        }

        [RelayCommand]
        private async Task EditStatus(Ostos ostos)
        {
            if (ostos == null)
                return;

            try { await _repo.ChangeGroupAsync(ostos); } 
            catch (Exception ex) { StatusMessage = $"Toiminto epäonnistui: {ex.Message}."; }

           

        }


    }
}
