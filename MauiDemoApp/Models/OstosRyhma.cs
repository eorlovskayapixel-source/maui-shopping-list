using System.Collections.ObjectModel;

namespace MauiDemoApp.Models
{
    public class OstosRyhma : ObservableCollection<Ostos>
    {
        public string Otsikko { get; }

        public OstosRyhma(string otsikko)
        {
            this.Otsikko = otsikko;
        }
    }
}
