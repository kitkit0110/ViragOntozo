using ViragOntozo.Views;

namespace ViragOntozo;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Navigációs útvonalak regisztrálása
        Routing.RegisterRoute(nameof(PlantDetailPage), typeof(PlantDetailPage));
        Routing.RegisterRoute(nameof(PlantEditPage), typeof(PlantEditPage));
    }
}
