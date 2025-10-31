using Microsoft.Maui.Controls;
using NavegacaoSimples.Views;

namespace NavegacaoSimples
{
    public partial class AppShell : Shell
    {
        private static bool _routeRegistered;
        public AppShell()
        {
            InitializeComponent();

            if (!_routeRegistered)
            {
                Routing.RegisterRoute(nameof(DetalhesPage), typeof(DetalhesPage));
                _routeRegistered = true;
            }

        }
    }
}
