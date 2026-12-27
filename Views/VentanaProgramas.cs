using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace TecnoPCLuisOptimizer.Views
{
    public class VentanaProgramas : Window
    {
        public VentanaProgramas()
        {
            Title = "Programas";
            Width = 340;
            SizeToContent = SizeToContent.Height;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = new SolidColorBrush(Color.FromRgb(15, 23, 42));

            var panel = new StackPanel { Margin = new Thickness(20) };

            foreach (var (nombre, id) in new[]
            {
                ("Instalar 7-Zip", "7zip.7zip"),
                ("Instalar Google Chrome", "Google.Chrome"),
                ("Instalar Mozilla Firefox", "Mozilla.Firefox"),
                ("Instalar Brave", "Brave.Brave")
            })
            {
                Agregar(panel, nombre, () =>
                    Abrir("cmd.exe", $"/k winget install -e --id {id}"));
            }

            Agregar(panel, "Instalar Office 2024", () => new VentanaOffice { Owner = this }.ShowDialog());
            Agregar(panel, "Abrir Ninite", () => Abrir("https://ninite.com"));

            Agregar(panel, "Abrir utilidad de Chris Titus", () =>
            {
                var r = MessageBox.Show(
                    "Se descargará y ejecutará el script de christitus.com como administrador. ¿Continuar?",
                    "Chris Titus", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (r == MessageBoxResult.Yes)
                    Abrir("powershell.exe", "-NoExit -Command \"irm https://christitus.com/win | iex\"", "runas");
            });

            Agregar(panel, "Desinstalar programas", () => Abrir("ms-settings:appsfeatures"));

            Content = panel;
        }

        private static void Agregar(Panel panel, string texto, Action accion)
        {
            var b = new Button { Content = texto, Height = 30, Margin = new Thickness(0, 6, 0, 0) };
            b.Click += (s, e) =>
            {
                try { accion(); }
                catch (Exception ex) { MessageBox.Show("No se pudo abrir: " + ex.Message); }
            };
            panel.Children.Add(b);
        }

        private static void Abrir(string archivo, string argumentos = "", string verbo = "") =>
            Process.Start(new ProcessStartInfo(archivo, argumentos) { UseShellExecute = true, Verb = verbo });
    }
}
