using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiDemoApp.Models;
using MauiDemoApp.Services;

namespace MauiDemoApp.ViewModels
{
   
    public partial class EditOstosViewModel: ObservableObject, IQueryAttributable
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

        private Ostos? _ostos;

        private Ostos? _originalOstos;




        public EditOstosViewModel(OstosRepo repository)
        {
            this._repo = repository;
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Ostos", out object value))
            { 
                if (value is Ostos saatu) 
                {
                    this._originalOstos = saatu;
                    this._ostos = saatu.Copy();
                    this.Nimi = this._ostos.Nimi;
                    this.Lisatiedot = this._ostos.Lisatiedot;
                    this.Pysyva = this._ostos.Pysyva;

                }
            }
        }

        private bool CanSave()
        {
            return !string.IsNullOrWhiteSpace(Nimi);
        }

        [RelayCommand(CanExecute = nameof(CanSave))]
        private async Task SaveAsync()
        {
            if (this._ostos == null)
            {
                ValidationMessage = "Ostosta ei löytynyt.";
                return;
            }


            this._ostos.Nimi = Nimi.Trim();
            this._ostos.Lisatiedot = Lisatiedot.Trim();
            this._ostos.Pysyva = Pysyva;
        
            try
            {
                await _repo.UpdateAsync(this._ostos);

                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                ValidationMessage = $"Tallentaminen epäonnistui: {ex.Message}";
            }


        }

        [RelayCommand]
        private async Task DeleteOstos()
        {
            if (this._originalOstos == null)
            {
                ValidationMessage = "Ostosta ei löytynyt.";
                return;
            }

            try
            {
                await _repo.RemoveAsync(this._originalOstos);
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                ValidationMessage = $"Poistaminen epäonnistui: {ex.Message}";
            }

        }
    }
}
