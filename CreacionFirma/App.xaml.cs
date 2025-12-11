
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using CreacionFirma.Views;

namespace CreacionFirma
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Usar NavigationPage para permitir navegación
            MainPage = new NavigationPage(new ListaPage());
        }
    }
}
