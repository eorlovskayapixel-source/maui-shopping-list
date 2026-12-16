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
        private readonly OstosService _ostosService = new();
        
        [ObservableProperty]
        private string pageTitle = "Ostoslista";

        [ObservableProperty]
        private string statusMessage = "Ei ole vielä ladattu.";

        [ObservableProperty]
        private bool isLoading;



        public ObservableCollection<Ostos> Ostokset { get; } = new();

        [RelayCommand]
        private async Task LoadOstokset()
        {
            if (IsLoading)//загрузку запускаем если загрузка еще не идет
                return;
            try 
            {
                IsLoading = true;
                StatusMessage = "Ladataan...";

                List<Ostos> ostokset = await _ostosService.LoadOstoksetAsync();//это временный список

                Ostokset.Clear();//на случай если в списке уже что то было его надо очистить

                foreach (Ostos ostos in ostokset) 
                { 
                    Ostokset.Add(ostos);//а тут уже то самое обновляемое в интерфейске свойство
                }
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
    }
}
