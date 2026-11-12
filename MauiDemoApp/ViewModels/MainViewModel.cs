using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MauiDemoApp.Views;

namespace MauiDemoApp.ViewModels
{
    public partial class MainViewModel: ObservableObject
    {
        //[ObservableProperty]
        //private string message = "Hei maailma!";

        [RelayCommand]
        private async Task GoToAddOstos()
        {
            await Shell.Current.GoToAsync(nameof(AddOstosPage));
        }
    }
}
