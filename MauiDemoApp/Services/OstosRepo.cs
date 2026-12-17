using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MauiDemoApp.Models;

namespace MauiDemoApp.Services
{
    public class OstosRepo
    {
        private readonly OstosService _ostosService;

        public ObservableCollection <Ostos> Ostokset { get; } = new();

        public bool IsLoaded { get; private set; }

        public OstosRepo (OstosService ostosService)
        {
            this._ostosService = ostosService;
        }

        public async Task LoadAsync()
        {
            if (IsLoaded)
                return;

            List<Ostos> ostokset = await _ostosService.LoadOstoksetAsync();

            Ostokset.Clear();

            foreach (Ostos ostos in ostokset)
                Ostokset.Add(ostos);

            IsLoaded = true;
        }

        public async Task AddAsync(Ostos ostos)
        {
            Ostokset.Add(ostos);
            await SaveAsync();
        }

        public async Task RemoveAsync(Ostos ostos)
        {
            Ostokset.Remove(ostos);
            await SaveAsync();
        }

        public int GetNextId()
        {
            if (Ostokset.Count == 0)
            {
                return 1;
            }
            else
            {
                int suurin = 0;

                foreach (Ostos ostos in Ostokset)
                {
                    if (ostos.Id > suurin)
                    {
                        suurin = ostos.Id;
                    }
                }

                return suurin + 1;
            }
        }

        private async Task SaveAsync() 
        {
            await _ostosService.SaveOstoksetAsync(Ostokset);
        }

    }
}
