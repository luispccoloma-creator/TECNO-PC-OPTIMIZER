using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace TecnoPCLuisOptimizer.Views
{
    public class VentanaArranque : Window
    {
        private const string Run = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string Estado = @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run";

        public VentanaArranque()
        {
            Title = "Programas de inicio";
            Width = 440;
            Height = 460;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = new SolidColorBrush(Color.FromRgb(15, 23, 42));

            var panel = new StackPanel { Margin = new Thickness(20) };
            panel.Children.Add(Texto("Marcado = arranca con Windows"));

            using (var run = Registry.CurrentUser.OpenSubKey(Run))
            using (var estado = Registry.CurrentUser.OpenSubKey(Estado))
            {
                foreach (string nombre in run?.GetValueNames() ?? Array.Empty<string>())
                {
                    // Primer byte impar = desactivado (igual que el Administrador de tareas)
                    var dato = estado?.GetValue(nombre) as byte[];
                    bool activo = dato == null || dato.Length == 0 || dato[0] % 2 == 0;

                    var casilla = new CheckBox { Content = Texto(nombre), IsChecked = activo, Margin = new Thickness(0, 4, 0, 0) };
                    casilla.Click += (s, e) => Cambiar(nombre, casilla.IsChecked == true);
                    panel.Children.Add(casilla);
                }
            }

            panel.Children.Add(Texto("\nDe todo el equipo y carpeta Inicio (solo lectura):"));
            foreach (string ruta in new[] { Run, @"Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Run" })
            {
                using var equipo = Registry.LocalMachine.OpenSubKey(ruta);
                foreach (string nombre in equipo?.GetValueNames() ?? Array.Empty<string>())
                    panel.Children.Add(Texto("• " + nombre));
            }
            foreach (var carpeta in new[] { Environment.SpecialFolder.Startup, Environment.SpecialFolder.CommonStartup })
            {
                string dir = Environment.GetFolderPath(carpeta);
                if (!System.IO.Directory.Exists(dir)) continue;
                foreach (string archivo in System.IO.Directory.GetFiles(dir))
                    if (!archivo.EndsWith("desktop.ini", StringComparison.OrdinalIgnoreCase))
                        panel.Children.Add(Texto("• " + System.IO.Path.GetFileNameWithoutExtension(archivo)));
            }

            var mas = new Button { Content = "Ver todos en Windows", Height = 32, Margin = new Thickness(0, 16, 0, 0) };
            mas.Click += (s, e) => System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo("ms-settings:startupapps") { UseShellExecute = true });
            panel.Children.Add(mas);

            Content = new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        }

        private static void Cambiar(string nombre, bool activar)
        {
            try
            {
                using var estado = Registry.CurrentUser.CreateSubKey(Estado);
                var dato = new byte[12];
                dato[0] = (byte)(activar ? 2 : 3);
                estado.SetValue(nombre, dato, RegistryValueKind.Binary);
            }
            catch (Exception ex) { MessageBox.Show("No se pudo cambiar: " + ex.Message); }
        }

        private static TextBlock Texto(string t) =>
            new() { Text = t, Foreground = Brushes.White, FontSize = 14 };
    }
}
