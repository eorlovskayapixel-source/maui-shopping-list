using MauiDemoApp.Views;
namespace MauiDemoApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            
            Routing.RegisterRoute(nameof(AddOstosPage), typeof(AddOstosPage));
            Routing.RegisterRoute(nameof(AboutPage), typeof(AboutPage));
            Routing.RegisterRoute(nameof(EditOstosPage), typeof(EditOstosPage));
        }
    }
}
