using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiDemoApp.Models;
using MauiDemoApp.Services;



namespace MauiDemoApp.ViewModels
{
    public partial class AddOstosViewModel: ObservableObject
    {
        private readonly OstosRepo _repo;
        
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
        private string _nimi = string.Empty;

        [ObservableProperty]        
        private string _lisatiedot = string.Empty;

        [ObservableProperty]        
        private bool _pysyva;

        [ObservableProperty]
        private string _validationMessage = string.Empty;

        public AddOstosViewModel(OstosRepo repository)
        {
            this._repo = repository;
        }

        private bool CanSave()
        {
            return !string.IsNullOrWhiteSpace(Nimi);
        }

        [RelayCommand(CanExecute = nameof(CanSave))]
        private async Task SaveAsync()
        {
            Ostos newOstos = new()
            {
                Id = _repo.GetNextId(),
                Nimi = Nimi.Trim(),
                Lisatiedot = Lisatiedot.Trim(),
                Pysyva = Pysyva
            };

            try 
            {
                await _repo.AddAsync(newOstos);

                await Shell.Current.GoToAsync("..");
            } 
            catch (Exception ex) 
            { 
                ValidationMessage = $"Tallentaminen epäonnistui: {ex.Message}";
            }

            
        }

        [RelayCommand]
        private async Task CancelAsync()//кнопки отмены не планирую пока, потом удалить метод
        {
            await Shell.Current.GoToAsync("..");
        }
    }

}

