using System.IO;
using System.Management;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Threading;

namespace TecnoPCLuisOptimizer.Views
{
    public class PanelInicio : UserControl
    {
        private readonly (TextBlock valor, ProgressBar barra) cpu, ram, disco;
        private readonly (TextBlock valor, ProgressBar barra) tempCpu, tempGpu;
        private bool leyendo;

        public PanelInicio(params (string texto, string color, Action accion)[] accesos)
        {
            var panel = new StackPanel { Margin = new Thickness(16) };
            panel.Children.Add(Texto("Bienvenido, " + Environment.UserName, 22, "#00D9FF"));
            panel.Children.Add(Texto("Tecno PC Luis Optimizer", 12, "#B0BEC5"));

            var medidores = new UniformGrid { Columns = 3, Margin = new Thickness(0, 10, 0, 0) };
            cpu = Medidor(medidores, "Procesador", "#29B6F6");
            ram = Medidor(medidores, "Memoria RAM", "#AB47BC");
            disco = Medidor(medidores, "Disco C:", "#EC407A");
            panel.Children.Add(medidores);

            var temperaturas = new UniformGrid { Columns = 2 };
            tempCpu = Medidor(temperaturas, "🌡 Temperatura procesador", "#FFA726");
            tempGpu = Medidor(temperaturas, "🌡 Temperatura gráfica", "#66BB6A");
            panel.Children.Add(temperaturas);

            var controlador = new Button { Content = "¿Sin temperatura? Instalar controlador PawnIO", Height = 26, Margin = new Thickness(4, 0, 4, 8), Background = Color_("#455A64") };
            controlador.Click += (s, e) =>
            {
                try
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(
                        "cmd.exe", "/k winget install -e --id namazso.PawnIO") { UseShellExecute = true });
                }
                catch (Exception ex) { MessageBox.Show("No se pudo abrir: " + ex.Message); }
            };
            panel.Children.Add(controlador);

            panel.Children.Add(Texto("Discos", 14, "#FFFFFF"));
            var discos = new UniformGrid { Columns = 4 };
            LlenarDiscos(discos);
            panel.Children.Add(discos);

            panel.Children.Add(Texto("Accesos rápidos", 14, "#FFFFFF"));
            var rejilla = new UniformGrid { Columns = 2 };
            foreach (var (texto, color, accion) in accesos)
            {
                var b = new Button { Content = texto, Height = 34, FontSize = 13, Margin = new Thickness(4), Background = Color_(color) };
                b.Click += (s, e) => accion();
                rejilla.Children.Add(b);
            }
            panel.Children.Add(rejilla);
            Content = new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };

            var reloj = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
            reloj.Tick += async (s, e) => await Actualizar();
            reloj.Start();
            Loaded += async (s, e) => await Actualizar();
        }

        public static void LlenarDiscos(Panel destino, Func<string, string>? tipo = null)
        {
            destino.Children.Clear();
            foreach (var u in DriveInfo.GetDrives())
            {
                try
                {
                    if (!u.IsReady) continue;
                    string titulo = "💾 " + u.Name + " " + tipo?.Invoke(u.Name);
                    var (valor, barra) = Medidor(destino, titulo, "#26C6DA");
                    valor.FontSize = 11;
                    valor.TextWrapping = TextWrapping.Wrap;
                    valor.Text = $"{u.AvailableFreeSpace / 1073741824.0:N0} GB libres de {u.TotalSize / 1073741824.0:N0} GB";
                    barra.Value = 100 - 100.0 * u.AvailableFreeSpace / u.TotalSize;
                }
                catch (IOException) { }
            }
        }

        private async Task Actualizar()
        {
            if (!IsVisible || leyendo) return;
            leyendo = true;
            try
            {
                var (c, r, d) = await Task.Run(Leer);
                Poner(cpu, c); Poner(ram, r); Poner(disco, d);
            }
            catch { cpu.valor.Text = ram.valor.Text = disco.valor.Text = "--"; }
            try
            {
                var (c, g) = await Task.Run(TecnoPCLuisOptimizer.Services.Temperaturas.Leer);
                Grados(tempCpu, c); Grados(tempGpu, g);
            }
            catch { Grados(tempCpu, null); Grados(tempGpu, null); }
            leyendo = false;
        }

        private static void Grados((TextBlock valor, ProgressBar barra) m, float? t)
        {
            m.valor.Text = t == null ? "Sin lectura" : $"{t:N0} °C";
            m.barra.Value = t ?? 0;
        }

        private static (double, double, double) Leer()
        {
            double c = 0, r = 0;
            using (var q = new ManagementObjectSearcher("SELECT PercentProcessorTime FROM Win32_PerfFormattedData_PerfOS_Processor WHERE Name='_Total'"))
                foreach (var o in q.Get()) c = Convert.ToDouble(o["PercentProcessorTime"]);
            using (var q = new ManagementObjectSearcher("SELECT FreePhysicalMemory, TotalVisibleMemorySize FROM Win32_OperatingSystem"))
                foreach (var o in q.Get())
                    r = 100 - 100 * Convert.ToDouble(o["FreePhysicalMemory"]) / Convert.ToDouble(o["TotalVisibleMemorySize"]);
            var u = new DriveInfo(Path.GetPathRoot(Environment.SystemDirectory)!);
            return (c, r, 100 - 100.0 * u.AvailableFreeSpace / u.TotalSize);
        }

        private static void Poner((TextBlock valor, ProgressBar barra) m, double v)
        {
            m.valor.Text = $"{v:N0} % en uso";
            m.barra.Value = v;
        }

        private static (TextBlock, ProgressBar) Medidor(Panel destino, string titulo, string color)
        {
            var valor = Texto("...", 16, "#FFFFFF");
            var barra = new ProgressBar { Height = 6, Maximum = 100, Foreground = Color_(color), Background = Color_("#263350"), BorderThickness = new Thickness(0) };
            var p = new StackPanel();
            p.Children.Add(Texto(titulo, 12, color));
            p.Children.Add(valor);
            p.Children.Add(barra);
            destino.Children.Add(new Border { Child = p, Background = Color_("#E6101C33"), BorderBrush = Color_(color), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12), Padding = new Thickness(9), Margin = new Thickness(4, 0, 4, 8) });
            return (valor, barra);
        }

        private static SolidColorBrush Color_(string c) => (SolidColorBrush)new BrushConverter().ConvertFromString(c)!;
        private static TextBlock Texto(string t, double tam, string color) =>
            new() { Text = t, FontSize = tam, Foreground = Color_(color), Margin = new Thickness(0, 0, 0, 6) };
    }
}
