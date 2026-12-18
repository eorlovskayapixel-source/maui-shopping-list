namespace MauiDemoApp.Models
{


    public class Ostos
    {
        public int Id { get; set; }
        public string Nimi { get; set; } = string.Empty;
        public string Lisatiedot { get; set; } = string.Empty;               
        public bool Ostettu { get; set; } = false;        
        public bool Pysyva { get; set; } = false;
        
        

        public Ostos Copy() 
        {
            Ostos ostos = new Ostos();

            ostos.Id = this.Id;
            ostos.Nimi = this.Nimi;
            ostos.Lisatiedot = this.Lisatiedot;
            ostos.Ostettu = this.Ostettu;
            ostos.Pysyva = this.Pysyva;
           

            return ostos; 
        }

    }
}
