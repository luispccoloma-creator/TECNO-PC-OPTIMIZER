using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace TecnoPCLuisOptimizer.Views
{
    public class VentanaReparacion : Window
    {
        public VentanaReparacion()
        {
            Title = "Reparación";
            Width = 480;
            SizeToContent = SizeToContent.Height;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = new SolidColorBrush(Color.FromRgb(15, 23, 42));

            var panel = new StackPanel { Margin = new Thickness(20) };
            panel.Children.Add(new TextBlock { Text = "Reparación", FontSize = 24, Foreground = Brushes.DeepSkyBlue });

            Agregar(panel, "Revisar archivos de Windows (SFC)\nBusca y repara archivos dañados.", Color.FromRgb(0, 105, 92), () => Consola("sfc /scannow"));
            Agregar(panel, "Reparar imagen de Windows (DISM)\nNecesita Internet. Puede tardar.", Color.FromRgb(106, 27, 154), () => Consola("DISM /Online /Cleanup-Image /RestoreHealth"));
            Agregar(panel, "Revisar el disco C:\nAnaliza sin reiniciar.", Color.FromRgb(180, 83, 9), () => Consola("chkdsk C: /scan"));
            Agregar(panel, "Salir", Color.FromRgb(198, 40, 40), Close);
            Content = panel;
        }

        private static void Consola(string comando) =>
            Process.Start(new ProcessStartInfo("cmd.exe", "/k " + comando) { UseShellExecute = true, Verb = "runas" });

        private static void Agregar(Panel panel, string texto, Color color, Action accion)
        {
            var b = new Button
            {
                Content = new TextBlock { Text = texto, TextAlignment = TextAlignment.Center },
                Background = new SolidColorBrush(color), Foreground = Brushes.White,
                Padding = new Thickness(8), Margin = new Thickness(0, 10, 0, 0)
            };
            b.Click += (s, e) =>
            {
                try { accion(); }
                catch (Exception ex) { MessageBox.Show("No se pudo abrir: " + ex.Message); }
            };
            panel.Children.Add(b);
        }
    }
}
