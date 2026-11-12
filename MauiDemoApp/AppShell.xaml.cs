using MauiDemoApp.Views;
namespace MauiDemoApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            
            Routing.RegisterRoute(nameof(AddOstosPage), typeof(AddOstosPage));
        }
    }
}
