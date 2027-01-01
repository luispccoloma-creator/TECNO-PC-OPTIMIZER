using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using TecnoPCLuisOptimizer.Services;

namespace TecnoPCLuisOptimizer.Views
{
    public class VentanaLimpiar : Window
    {
        private static readonly string Carpeta = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TecnoPCLuis", "CleanmgrPlus");
        private const string Pagina = "https://github.com/builtbybel/CleanmgrPlus/releases";

        public VentanaLimpiar()
        {
            Title = "Limpieza";
            Width = 380;
            SizeToContent = SizeToContent.Height;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = new SolidColorBrush(Color.FromRgb(15, 23, 42));

            var panel = new StackPanel { Margin = new Thickness(20) };

            var rapida = Boton("🧹 Limpieza rápida de temporales", Brushes.DarkGreen);
            rapida.Click += async (s, e) =>
            {
                rapida.IsEnabled = false;
                rapida.Content = "Trabajando...";
                try { await Rapida(); }
                catch (Exception ex) { MessageBox.Show("No se pudo limpiar: " + ex.Message); }
                rapida.Content = "🧹 Limpieza rápida de temporales";
                rapida.IsEnabled = true;
            };
            panel.Children.Add(rapida);

            var avanzada = Boton("🐾 Abrir Cleanmgr+", Brushes.DarkSlateBlue);
            avanzada.Click += async (s, e) =>
            {
                avanzada.IsEnabled = false;
                avanzada.Content = "Preparando...";
                try { await AbrirCleanmgr(); }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo abrir: " + ex.Message + "\nSe abrirá la página de descarga.");
                    Process.Start(new ProcessStartInfo(Pagina) { UseShellExecute = true });
                }
                avanzada.Content = "🐾 Abrir Cleanmgr+";
                avanzada.IsEnabled = true;
            };
            panel.Children.Add(avanzada);
            Content = panel;
        }

        private static string? BuscarExe() =>
            Directory.Exists(Carpeta)
                ? Directory.EnumerateFiles(Carpeta, "*.exe", SearchOption.AllDirectories)
                    .FirstOrDefault(f => Path.GetFileName(f).Contains("cleanmgr", StringComparison.OrdinalIgnoreCase))
                : null;

        private static async Task AbrirCleanmgr()
        {
            string? exe = BuscarExe();

            if (exe == null)
            {
                var r = MessageBox.Show("Se descargará Cleanmgr+ (programa de terceros) desde GitHub. ¿Continuar?",
                    "Limpieza", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (r != MessageBoxResult.Yes) return;

                using var http = new HttpClient();
                http.DefaultRequestHeaders.Add("User-Agent", "TecnoPCLuis");

                using var json = JsonDocument.Parse(await http.GetStringAsync(
                    "https://api.github.com/repos/builtbybel/CleanmgrPlus/releases/latest"));
                string url = json.RootElement.GetProperty("assets").EnumerateArray()
                    .Select(a => a.GetProperty("browser_download_url").GetString()!)
                    .First(u => u.EndsWith(".zip", StringComparison.OrdinalIgnoreCase));

                Directory.CreateDirectory(Carpeta);
                string zip = Path.Combine(Carpeta, "cleanmgr.zip");
                await File.WriteAllBytesAsync(zip, await http.GetByteArrayAsync(url));
                ZipFile.ExtractToDirectory(zip, Carpeta, true);

                exe = BuscarExe() ?? throw new FileNotFoundException("La descarga no trae el programa.");
            }

            Process.Start(new ProcessStartInfo(exe) { UseShellExecute = true, WorkingDirectory = Path.GetDirectoryName(exe)! });
        }

        private static async Task Rapida()
        {
            var archivos = await Task.Run(Optimizador.BuscarTemporales);
            double mb = archivos.Sum(f => f.Length) / 1048576.0;
            var r = MessageBox.Show($"Hay {archivos.Count} archivos temporales ({mb:N0} MB). Se borrarán para siempre. ¿Continuar?",
                "Limpieza", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r == MessageBoxResult.Yes)
                {
                int n = await Task.Run(() => Optimizador.Borrar(archivos));
                MessageBox.Show(n + " archivos borrados.");
            }
        }

        private static Button Boton(string texto, Brush color) =>
            new() { Content = texto, Height = 36, Margin = new Thickness(0, 6, 0, 6), Background = color, Foreground = Brushes.White };
    }
}
