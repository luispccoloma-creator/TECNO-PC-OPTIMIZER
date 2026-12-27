using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace TecnoPCLuisOptimizer.Views
{
    public class VentanaCrearTema : Window
    {
        private readonly TextBox nombre = new() { Text = "Mi tema", Height = 26 };
        private readonly CheckBox oscuro = new() { Content = "Modo oscuro", Foreground = Brushes.White, IsChecked = true, Margin = new Thickness(0, 12, 0, 0) };
        private readonly TextBlock fotoElegida = new() { Text = "Ninguna foto elegida", Foreground = Brushes.Gray, TextWrapping = TextWrapping.Wrap };
        private string foto = "";
        private string color = "0078D4";

        public VentanaCrearTema()
        {
            Title = "Crear mi tema";
            Width = 380;
            SizeToContent = SizeToContent.Height;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = new SolidColorBrush(Color.FromRgb(15, 23, 42));

            var panel = new StackPanel { Margin = new Thickness(20) };
            panel.Children.Add(Etiqueta("Nombre del tema"));
            panel.Children.Add(nombre);

            panel.Children.Add(Boton("🖼 Elegir foto de fondo", ElegirFoto));
            panel.Children.Add(fotoElegida);

            panel.Children.Add(Etiqueta("Color principal"));
            var colores = new WrapPanel();
            var muestra = new Border { Height = 8, Background = Pincel(color), Margin = new Thickness(0, 6, 0, 0) };
            foreach (var c in new[] { "0078D4", "00B7C3", "107C10", "8764B8", "E3008C", "E81123", "F7630C", "FFB900" })
            {
                var b = new Button { Width = 34, Height = 30, Margin = new Thickness(0, 0, 6, 6), Background = Pincel(c) };
                b.Click += (s, e) => { color = c; muestra.Background = Pincel(c); };
                colores.Children.Add(b);
            }
            panel.Children.Add(colores);
            panel.Children.Add(muestra);
            panel.Children.Add(oscuro);
            panel.Children.Add(Boton("✔ Crear y aplicar", Crear));
            Content = panel;
        }

        private void ElegirFoto()
        {
            var d = new OpenFileDialog { Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp" };
            if (d.ShowDialog() == true) fotoElegida.Text = foto = d.FileName;
        }

        private void Crear()
        {
            string limpio = string.Concat(nombre.Text.Split(Path.GetInvalidFileNameChars())).Trim();
            if (limpio == "" || foto == "")
            {
                MessageBox.Show("Escribe un nombre y elige una foto.");
                return;
            }

            string carpeta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                @"Microsoft\Windows\Themes", limpio);
            Directory.CreateDirectory(carpeta);

            // Copia la foto para que el tema no dependa del original
            string fondo = Path.Combine(carpeta, "fondo" + Path.GetExtension(foto));
            File.Copy(foto, fondo, true);

            string modo = oscuro.IsChecked == true ? "Dark" : "Light";
            string tema = Path.Combine(carpeta, limpio + ".theme");
            File.WriteAllText(tema, $@"[Theme]
DisplayName={limpio}

[Control Panel\Desktop]
Wallpaper={fondo}
TileWallpaper=0
WallpaperStyle=10

[VisualStyles]
Path=%SystemRoot%\resources\themes\Aero\Aero.msstyles
ColorStyle=NormalColor
Size=NormalSize
AutoColorization=0
ColorizationColor=0XC4{color}
SystemMode={modo}
AppMode={modo}

[MasterThemeSelector]
MTSM=RJSPBS
", Encoding.Unicode);

            Process.Start(new ProcessStartInfo(tema) { UseShellExecute = true });
            Close();
        }

        private static SolidColorBrush Pincel(string hex) => (SolidColorBrush)new BrushConverter().ConvertFromString("#" + hex)!;

        private static TextBlock Etiqueta(string t) =>
            new() { Text = t, Foreground = Brushes.DeepSkyBlue, Margin = new Thickness(0, 10, 0, 4) };

        private static Button Boton(string texto, Action accion)
        {
            var b = new Button { Content = texto, Height = 32, Margin = new Thickness(0, 12, 0, 6), Background = Pincel("1565C0"), Foreground = Brushes.White };
            b.Click += (s, e) =>
            {
                try { accion(); }
                catch (Exception ex) { MessageBox.Show("No se pudo completar: " + ex.Message); }
            };
            return b;
        }
    }
}
