using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace TecnoPCLuisOptimizer.Views
{
    public class LimpiezaWindow : Window
    {
        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHEmptyRecycleBin(IntPtr hwnd, string? raiz, uint opciones);

        private readonly CheckBox chkUsuario = Casilla("Temporales de tu usuario", true);
        private readonly CheckBox chkWindows = Casilla("Temporales de Windows", true);
        private readonly CheckBox chkPapelera = Casilla("Vaciar la Papelera (no se puede recuperar)", false);
        private readonly TextBlock resultado = Texto("Pulsa Analizar para ver cuánto se puede liberar. Todavía no se borra nada.", 15, Brushes.White);
        private readonly Button btnAnalizar = Boton("Analizar");
        private readonly Button btnLimpiar = Boton("Limpiar");

        public LimpiezaWindow()
        {
            Title = "Limpieza - Tecno PC Luis Optimizer";
            Width = 560;
            Height = 520;
            ResizeMode = ResizeMode.NoResize;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = new SolidColorBrush(Color.FromRgb(16, 24, 40));

            var panel = new StackPanel { Margin = new Thickness(25) };
            panel.Children.Add(Texto("🧹 LIMPIEZA", 28, new SolidColorBrush(Color.FromRgb(0, 217, 255))));
            panel.Children.Add(chkUsuario);
            panel.Children.Add(chkWindows);
            panel.Children.Add(chkPapelera);
            panel.Children.Add(resultado);
            panel.Children.Add(btnAnalizar);
            panel.Children.Add(btnLimpiar);
            var salir = Boton("Salir");
            salir.Click += (s, e) => Close();
            panel.Children.Add(salir);
            SeccionWindow.Pintar(btnAnalizar, "#1565C0");
            SeccionWindow.Pintar(btnLimpiar, "#2E7D32");
            SeccionWindow.Pintar(salir, "#C62828");
            Content = panel;

            btnLimpiar.IsEnabled = false;
            btnAnalizar.Click += async (s, e) => await Analizar();
            btnLimpiar.Click += async (s, e) => await Limpiar();
        }

        private List<string> Carpetas()
        {
            var lista = new List<string>();
            if (chkUsuario.IsChecked == true)
                lista.Add(Path.GetTempPath());
            if (chkWindows.IsChecked == true)
                lista.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Temp"));
            return lista;
        }

        // Solo archivos con más de un día, sin seguir enlaces a otras carpetas
        private static List<FileInfo> Buscar(List<string> carpetas)
        {
            var opciones = new EnumerationOptions
            {
                RecurseSubdirectories = true,
                IgnoreInaccessible = true,
                AttributesToSkip = FileAttributes.ReparsePoint
            };

            return carpetas
                .Where(Directory.Exists)
                .SelectMany(c => new DirectoryInfo(c).EnumerateFiles("*", opciones))
                .Where(a => a.LastWriteTime < DateTime.Now.AddDays(-1))
                .ToList();
        }

        private async Task Analizar()
        {
            var carpetas = Carpetas();
            btnAnalizar.IsEnabled = false;
            resultado.Text = "Analizando...";

            try
            {
                var (cantidad, bytes) = await Task.Run(() =>
                {
                    var archivos = Buscar(carpetas);
                    return (archivos.Count, archivos.Sum(a => a.Length));
                });

                resultado.Text = $"Se pueden borrar {cantidad} archivos ({bytes / 1048576.0:N1} MB).";
                btnLimpiar.IsEnabled = true;
            }
            catch (Exception ex)
            {
                resultado.Text = "No se pudo analizar: " + ex.Message;
            }

            btnAnalizar.IsEnabled = true;
        }

        private async Task Limpiar()
        {
            var respuesta = MessageBox.Show(this, "¿Borrar lo que está marcado?", "Confirmar",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (respuesta != MessageBoxResult.Yes) return;

            var carpetas = Carpetas();
            bool papelera = chkPapelera.IsChecked == true;
            btnLimpiar.IsEnabled = false;
            resultado.Text = "Limpiando...";

            try
            {
                var (borrados, omitidos, bytes) = await Task.Run(() =>
                {
                    int ok = 0, no = 0;
                    long total = 0;

                    foreach (var archivo in Buscar(carpetas))
                    {
                        try
                        {
                            long peso = archivo.Length;
                            archivo.Delete();
                            ok++;
                            total += peso;
                        }
                        catch (IOException) { no++; }
                        catch (UnauthorizedAccessException) { no++; }
                    }
                    return (ok, no, total);
                });

                if (papelera)
                    SHEmptyRecycleBin(IntPtr.Zero, null, 1 | 2 | 4);

                resultado.Text = $"Listo: {borrados} archivos borrados ({bytes / 1048576.0:N1} MB). " +
                                 $"{omitidos} estaban en uso o protegidos.";
            }
            catch (Exception ex)
            {
                resultado.Text = "No se pudo limpiar: " + ex.Message;
            }
        }

        private static CheckBox Casilla(string texto, bool marcada) => new CheckBox
        {
            Content = texto,
            IsChecked = marcada,
            Foreground = Brushes.White,
            FontSize = 16,
            Margin = new Thickness(0, 12, 0, 0)
        };

        private static TextBlock Texto(string texto, double tamano, Brush color) => new TextBlock
        {
            Text = texto,
            FontSize = tamano,
            Foreground = color,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 8, 0, 8)
        };

        private static Button Boton(string texto) => new Button
        {
            Content = texto,
            Height = 40,
            FontSize = 16,
            Margin = new Thickness(0, 8, 0, 0)
        };
    }
}
