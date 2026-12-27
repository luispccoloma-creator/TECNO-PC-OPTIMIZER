using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace TecnoPCLuisOptimizer.Views
{
    public class VentanaPersonalizar : Window
    {
        public VentanaPersonalizar()
        {
            Title = "Personalización";
            Width = 380;
            SizeToContent = SizeToContent.Height;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = new SolidColorBrush(Color.FromRgb(15, 23, 42));

            var panel = new StackPanel { Margin = new Thickness(20) };
            panel.Children.Add(new TextBlock { Text = "Personalización", FontSize = 22, Foreground = Brushes.DeepSkyBlue });

            Agregar(panel, "✨ Crear mi propio tema", "#AD1457", () => new VentanaCrearTema { Owner = this }.ShowDialog());
            Agregar(panel, "🎨 Aplicar un tema descargado", "#6A1B9A", ElegirTema);
            Agregar(panel, "🛍 Ver temas de Windows", "#1565C0", () => Abrir("ms-settings:themes"));
            Agregar(panel, "🖼 Cambiar fondo de pantalla", "#00838F", () => Abrir("ms-settings:personalization-background"));
            Agregar(panel, "🌙 Modo oscuro", "#455A64", () => Modo(0));
            Agregar(panel, "☀ Modo claro", "#B45309", () => Modo(1));
            Agregar(panel, "⬇ Descargar Muelle (dock)", "#2E7D32", () =>
                Abrir("https://github.com/crafter-station/Muelle/releases/latest/download/Muelle-Setup.exe"));
            Content = panel;
        }

        private static void ElegirTema()
        {
            var dialogo = new OpenFileDialog
            {
                Title = "Elige un tema (usa solo sitios de confianza)",
                Filter = "Temas de Windows|*.theme;*.themepack;*.deskthemepack"
            };
            if (dialogo.ShowDialog() == true) Abrir(dialogo.FileName);
        }

        private static void Modo(int claro)
        {
            using var key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            key.SetValue("AppsUseLightTheme", claro, RegistryValueKind.DWord);
            key.SetValue("SystemUsesLightTheme", claro, RegistryValueKind.DWord);
            MessageBox.Show("Listo. Si algo no cambia, cierra sesión y vuelve a entrar.");
        }

        private static void Abrir(string destino) =>
            Process.Start(new ProcessStartInfo(destino) { UseShellExecute = true });

        private static void Agregar(Panel panel, string texto, string color, Action accion)
        {
            var b = new Button
            {
                Content = texto, Height = 34, Margin = new Thickness(0, 8, 0, 0),
                Foreground = Brushes.White,
                Background = (SolidColorBrush)new BrushConverter().ConvertFromString(color)!
            };
            b.Click += (s, e) =>
            {
                try { accion(); }
                catch (Exception ex) { MessageBox.Show("No se pudo completar: " + ex.Message); }
            };
            panel.Children.Add(b);
        }
    }
}
