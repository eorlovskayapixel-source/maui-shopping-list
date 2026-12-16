// Services/OstosService.cs (Service)
using System.Text.Json;
using MauiDemoApp.Models;

namespace MauiDemoApp.Services
{
    public class OstosService
    {
        public async Task<List<Ostos>> LoadOstoksetAsync()
        {
            using Stream stream = await FileSystem.Current.OpenAppPackageFileAsync("ostokset.json");//получаем файл в виде  потока бит
            using StreamReader reader = new StreamReader(stream);

            string json = await reader.ReadToEndAsync();//получили здоровую строку 

            JsonSerializerOptions options = new JsonSerializerOptions();//а потом пойдем ее превращать в список обьектов
            options.PropertyNameCaseInsensitive = true;// не обращая внимание на регистр (Nimi = nimi)

            List<Ostos>? lista = JsonSerializer.Deserialize<List<Ostos>>(json, options);

            if (lista == null)
            {
                return new List<Ostos>();
            }
            else
            {
                return lista;
            }
        }
    }
}
