using System.Windows;

namespace TecnoPCLuisOptimizer
{
    public partial class App : Application
    {
        protected override void OnStartup(System.Windows.StartupEventArgs e)
        {
            Services.EstiloMac.Activar();
            base.OnStartup(e);
        }


    }
}