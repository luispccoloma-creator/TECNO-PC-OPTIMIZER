using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Reflection;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace TecnoPCLuisOptimizer.Views
{
    public class VentanaActualizaciones : Window
    {
        private const string Repo = "luispccoloma-creator/TECNO-PC-OPTIMIZER";
        private readonly TextBlock estado = new() { Foreground = Brushes.White, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 12, 0, 6) };
        private readonly ProgressBar barra = new() { Height = 14, Maximum = 100, Visibility = Visibility.Collapsed };
        private readonly Button botonPrograma;

        public VentanaActualizaciones()
        {
            Title = "Actualizaciones";
            Width = 480;
            SizeToContent = SizeToContent.Height;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = new SolidColorBrush(Color.FromRgb(15, 23, 42));

            var panel = new StackPanel { Margin = new Thickness(20) };
            panel.Children.Add(new TextBlock { Text = "Actualizaciones", FontSize = 24, Foreground = Brushes.DeepSkyBlue });

            Agregar(panel, "Buscar actualizaciones de Windows", Color.FromRgb(2, 119, 189), BuscarWindows);
            botonPrograma = Agregar(panel, "Buscar actualización de este programa", Color.FromRgb(106, 27, 154), BuscarPrograma);
            panel.Children.Add(estado);
            panel.Children.Add(barra);
            Content = panel;
            estado.Text = "Versión instalada: " + Actual.ToString(3);
        }

        private static Version Actual => Assembly.GetExecutingAssembly().GetName().Version ?? new Version(1, 0, 0);

        private static Button Agregar(Panel panel, string texto, Color color, Action accion)
        {
            var b = new Button
            {
                Content = texto, Background = new SolidColorBrush(color), Foreground = Brushes.White,
                Padding = new Thickness(8), Margin = new Thickness(0, 10, 0, 0)
            };
            b.Click += (s, e) => accion();
            panel.Children.Add(b);
            return b;
        }

        private void BuscarWindows()
        {
            try
            {
                Process.Start(new ProcessStartInfo("ms-settings:windowsupdate") { UseShellExecute = true });
                Process.Start(new ProcessStartInfo("UsoClient.exe", "StartInteractiveScan") { CreateNoWindow = true });
                estado.Text = "Se abrió Windows Update. Si no empieza a buscar, pulsa «Buscar actualizaciones».";
            }
            catch (Exception ex) { estado.Text = "No se pudo abrir Windows Update: " + ex.Message; }
        }

        private async void BuscarPrograma()
        {
            botonPrograma.IsEnabled = false;
            try
            {
                using var web = new HttpClient();
                web.DefaultRequestHeaders.UserAgent.ParseAdd("TecnoPCLuisOptimizer");
                using var respuesta = await web.GetAsync($"https://api.github.com/repos/{Repo}/releases/latest");
                if (respuesta.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    estado.Text = "Todavía no hay versiones publicadas.";
                    return;
                }
                respuesta.EnsureSuccessStatusCode();
                using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
                var nueva = Version.Parse(json.RootElement.GetProperty("tag_name").GetString()!.TrimStart('v'));
                if (nueva <= Actual)
                {
                    estado.Text = "Ya tienes la última versión (" + Actual.ToString(3) + ").";
                    return;
                }
                if (Actual.Build == 0)
                {
                    estado.Text = $"Hay una versión {nueva}. Esta es la copia de desarrollo: descárgala de github.com/{Repo}/releases";
                    return;
                }
                if (MessageBox.Show($"Hay una versión nueva ({nueva}). ¿Actualizar ahora?", "Actualizar",
                        MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
                await Instalar(web);
            }
            catch (Exception ex) { estado.Text = "No se pudo actualizar: " + ex.Message; }
            finally { botonPrograma.IsEnabled = true; }
        }

        private async Task Instalar(HttpClient web)
        {
            var temporal = Path.Combine(Path.GetTempPath(), "TecnoPCLuisOptimizer-nuevo.exe");
            barra.Visibility = Visibility.Visible;
            using (var respuesta = await web.GetAsync(
                $"https://github.com/{Repo}/releases/latest/download/TecnoPCLuisOptimizer.exe",
                HttpCompletionOption.ResponseHeadersRead))
            {
                respuesta.EnsureSuccessStatusCode();
                var total = respuesta.Content.Headers.ContentLength ?? 0;
                using var entrada = await respuesta.Content.ReadAsStreamAsync();
                using var salida = File.Create(temporal);
                var bloque = new byte[81920];
                long leido = 0;
                int n;
                while ((n = await entrada.ReadAsync(bloque)) > 0)
                {
                    await salida.WriteAsync(bloque.AsMemory(0, n));
                    leido += n;
                    if (total > 0) barra.Value = leido * 100.0 / total;
                    estado.Text = $"Descargando... {barra.Value:0} %";
                }
            }

            // Espera a que el programa se cierre, lo reemplaza y lo abre de nuevo
            static string Comillas(string t) => "'" + t.Replace("'", "''") + "'";
            var actual = Environment.ProcessPath!;
            var orden = $"Wait-Process -Id {Environment.ProcessId} -ErrorAction SilentlyContinue; " +
                        $"Copy-Item -LiteralPath {Comillas(temporal)} -Destination {Comillas(actual)} -Force; " +
                        $"Start-Process -FilePath {Comillas(actual)}";
            var inicio = new ProcessStartInfo("powershell.exe") { CreateNoWindow = true };
            inicio.ArgumentList.Add("-NoProfile");
            inicio.ArgumentList.Add("-Command");
            inicio.ArgumentList.Add(orden);
            Process.Start(inicio);
            Application.Current.Shutdown();
        }
    }
}
