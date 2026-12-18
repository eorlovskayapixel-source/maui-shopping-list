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

        public OstosRyhma Ostetut { get; } = new OstosRyhma("Ostetut");

        public OstosRyhma Ostettavat { get; } = new OstosRyhma("Ostettavat");

        public bool IsLoaded { get; private set; }

        public OstosRepo (OstosService ostosService)
        {
            this._ostosService = ostosService;
        }

        //HELPERS//
        private OstosRyhma HaeRyhma (Ostos ostos) 
        {
            OstosRyhma ryhma = Ostettavat;
            if (ostos.Ostettu)
                ryhma = Ostetut;
            return ryhma;
        }

        private List<Ostos> AllGroupsToList()
        {
            List<Ostos> list = new List<Ostos>();
            list.AddRange(Ostettavat);
            list.AddRange(Ostetut);
            return list;
        }

        //METHODS//

        public async Task LoadAsync()
        {
            if (IsLoaded)
                return;

            List<Ostos> ostokset = await _ostosService.LoadOstoksetAsync();

            Ostetut.Clear();
            Ostettavat.Clear();

            foreach (Ostos ostos in ostokset)
            {
                if (ostos.Ostettu) 
                    Ostetut.Add(ostos);
                else Ostettavat.Add(ostos);

            }

            IsLoaded = true;
        }

        public async Task AddAsync(Ostos ostos)
        {
            Ostettavat.Insert(0, ostos);            
            await SaveAsync();
        }

        public async Task UpdateAsync(Ostos ostos)
        {
            bool isFound = false;
            OstosRyhma ryhma = HaeRyhma(ostos);

            for (int i = 0; i < ryhma.Count; i++) 
            {
                if (ryhma[i].Id == ostos.Id) 
                { 
                    ryhma[i] = ostos;
                    isFound = true;
                    break;
                }
            }            
                
            if (isFound)
            await SaveAsync();
        }

        public async Task RemoveAsync(Ostos ostos)
        {
            OstosRyhma ryhma = HaeRyhma(ostos);
            if (ryhma.Remove(ostos))
            await SaveAsync();
        }

        public async Task ChangeGroupAsync(Ostos ostos)
        {
            OstosRyhma ryhma = HaeRyhma(ostos);
            if (ryhma.Remove(ostos))
            {
                ostos.Ostettu = !ostos.Ostettu;
                if (ryhma == Ostettavat)                 
                    Ostetut.Insert((Ostetut.Count), ostos);
                else
                    Ostettavat.Insert(0, ostos);

                await SaveAsync();
            }
        }

        public int GetNextId()
        {
            List<Ostos> list = AllGroupsToList();
            if (list.Count == 0)
            {
                return 1;
            }
            else
            {
                int suurin = 0;

                foreach (Ostos ostos in list)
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
            List<Ostos> list = AllGroupsToList();
            await _ostosService.SaveOstoksetAsync(list);
        }

        public async Task MoveToEndAsync(Ostos ostos)
        {
            OstosRyhma ryhma = HaeRyhma(ostos);
            int index = ryhma.IndexOf(ostos);

            if (index != (ryhma.Count - 1)) 
            {                
            ryhma.Move(index, (ryhma.Count - 1));                        
            await SaveAsync();
            }
        }

        public async Task RemoveAllOstetut()
        {
            int oldAmount = Ostetut.Count;
            for (int i = (Ostetut.Count-1); i>=0; i--) 
            {
                if (!Ostetut[i].Pysyva)
                    Ostetut.Remove(Ostetut[i]);
            }
            if (oldAmount != Ostetut.Count)
            await SaveAsync();
        }


    }
}
