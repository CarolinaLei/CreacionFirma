using Microsoft.UI.Xaml;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CreacionFirma.WinUI
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : MauiWinUIApplication
    {
        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
       
        public App()
        {
            this.InitializeComponent();

#if DEBUG && !DISABLE_XAML_GENERATED_BREAK_ON_UNHANDLED_EXCEPTION
            UnhandledException += (sender, e) =>
            {
                // Mostrar el error en lugar de detener
                System.Diagnostics.Debug.WriteLine($"ERROR: {e.Exception.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {e.Exception.StackTrace}");

                // Marcar como manejada para no detener la app
                e.Handled = true;

                // Comentar esta línea para que no se detenga
                // if (global::System.Diagnostics.Debugger.IsAttached) 
                //     global::System.Diagnostics.Debugger.Break();
            };
#endif
        }
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }

}
