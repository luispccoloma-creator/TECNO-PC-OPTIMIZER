using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace TecnoPCLuisOptimizer.Views
{
    public class VentanaOffice : Window
    {
        private readonly ComboBox edicion = new() { Height = 28, Margin = new Thickness(0, 8, 0, 8) };

        private readonly CheckBox visio = Casilla("Instalar Visio 2024 (licencia aparte)");
        private readonly CheckBox project = Casilla("Instalar Project 2024 (licencia aparte)");

        private static CheckBox Casilla(string t) =>
            new() { Content = t, Foreground = Brushes.White, Margin = new Thickness(0, 4, 0, 0) };

        public VentanaOffice()
        {
            Title = "Instalar Office 2024";
            Width = 420;
            SizeToContent = SizeToContent.Height;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = new SolidColorBrush(Color.FromRgb(15, 23, 42));

            var panel = new StackPanel { Margin = new Thickness(20) };
            panel.Children.Add(new TextBlock { Text = "Edición a instalar", Foreground = Brushes.White });

            // Tag = producto y canal oficiales
            edicion.Items.Add(new ComboBoxItem { Content = "Professional Plus 2024", Tag = "ProPlus2024Retail|Current" });
            edicion.SelectedIndex = 0;
            panel.Children.Add(edicion);
            panel.Children.Add(new TextBlock { Text = "Word, Excel y PowerPoint. También Outlook y Access", Foreground = Brushes.DeepSkyBlue });
            panel.Children.Add(visio);
            panel.Children.Add(project);
            Agregar(panel, "Instalar Microsoft Teams", () => Process.Start(
                new ProcessStartInfo("cmd.exe", "/k winget install -e --id Microsoft.Teams") { UseShellExecute = true }));

            Agregar(panel, "▶ Instalar Office ahora", Instalar);
            Content = panel;
        }

        private async void Instalar()
        {
            if (MessageBox.Show("Se descargará e instalará Office. Necesitas Internet y una licencia válida. ¿Continuar?",
                    "Office", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

            IsEnabled = false;
            try
            {
            // Herramienta de implementación, desde el servidor de Microsoft
            string setup = Path.Combine(Path.GetTempPath(), "office-setup.exe");
            using (var http = new System.Net.Http.HttpClient())
                await File.WriteAllBytesAsync(setup,
                    await http.GetByteArrayAsync("https://officecdn.microsoft.com/pr/wsus/setup.exe"));

            string[] datos = ((string)((ComboBoxItem)edicion.SelectedItem).Tag).Split('|');
            string xml = Path.Combine(Path.GetTempPath(), "office-tecnopc.xml");

            // Deja fuera los demás programas
            string excluir = string.Concat(new[] { "OneNote", "OneDrive", "Groove", "Lync" }
                .Select(a => $"<ExcludeApp ID=\"{a}\" />"));

            // Visio y Project usan el mismo tipo de licencia que la edición
            string tipo = datos[0].EndsWith("Volume") ? "Volume" : "Retail";
            string extras = "";
            if (visio.IsChecked == true) extras += $"<Product ID=\"VisioPro2024{tipo}\"><Language ID=\"es-es\" /></Product>";
            if (project.IsChecked == true) extras += $"<Product ID=\"ProjectPro2024{tipo}\"><Language ID=\"es-es\" /></Product>";

            File.WriteAllText(xml, $@"<Configuration>
  <Add OfficeClientEdition=""64"" Channel=""{datos[1]}"">
    <Product ID=""{datos[0]}"">
      <Language ID=""es-es"" />
      {excluir}
    </Product>
    {extras}
  </Add>
  <Display Level=""Full"" />
</Configuration>");

            Process.Start(new ProcessStartInfo(setup, $"/configure \"{xml}\"")
            {
                UseShellExecute = true,
                Verb = "runas"
            });
            }
            catch (Exception ex) { MessageBox.Show("No se pudo instalar: " + ex.Message); }
            IsEnabled = true;
        }

        private static void Agregar(Panel panel, string texto, Action accion)
        {
            var b = new Button { Content = texto, Height = 34, Margin = new Thickness(0, 8, 0, 0), Background = Brushes.OrangeRed, Foreground = Brushes.White };
            b.Click += (s, e) =>
            {
                try { accion(); }
                catch (Exception ex) { MessageBox.Show("No se pudo completar: " + ex.Message); }
            };
            panel.Children.Add(b);
        }
    }
}
