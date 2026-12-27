using System.Diagnostics;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace TecnoPCLuisOptimizer.Views
{
    public class VentanaVelocidad : Window
    {
        private readonly RotateTransform aguja = new(-90, 150, 150);
        private readonly TextBlock texto = new()
        {
            Text = "0 Mbps", FontSize = 28, Foreground = Brushes.White,
            HorizontalAlignment = HorizontalAlignment.Center
        };

        public VentanaVelocidad()
        {
            Title = "Velocidad de Internet (descarga)";
            Width = 360;
            SizeToContent = SizeToContent.Height;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = new SolidColorBrush(Color.FromRgb(15, 23, 42));

            var reloj = new Canvas { Width = 300, Height = 165 };
            reloj.Children.Add(new Path
            {
                Data = Geometry.Parse("M 30,150 A 120,120 0 0 1 270,150"),
                Stroke = Brushes.DeepSkyBlue, StrokeThickness = 16
            });
            reloj.Children.Add(new Line
            {
                X1 = 150, Y1 = 150, X2 = 150, Y2 = 45,
                Stroke = Brushes.Orange, StrokeThickness = 4, RenderTransform = aguja
            });

            var boton = new Button { Content = "Medir velocidad", Height = 34, Margin = new Thickness(0, 12, 0, 0) };
            boton.Click += async (s, e) =>
            {
                boton.IsEnabled = false;
                try { await Medir(); }
                catch (Exception ex) { texto.Text = "Sin resultado"; MessageBox.Show("No se pudo medir: " + ex.Message); }
                boton.IsEnabled = true;
            };

            var panel = new StackPanel { Margin = new Thickness(20) };
            panel.Children.Add(reloj);
            panel.Children.Add(texto);
            panel.Children.Add(new TextBlock
            {
                Text = "Escala: 0 a 500 Mbps", Foreground = Brushes.Gray,
                HorizontalAlignment = HorizontalAlignment.Center
            });
            panel.Children.Add(boton);
            Content = panel;
        }

        private async Task Medir()
        {
            using var http = new HttpClient();
            using var limite = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            using var datos = await http.GetStreamAsync("https://speed.cloudflare.com/__down?bytes=25000000", limite.Token);

            var buffer = new byte[65536];
            long total = 0;
            var reloj = Stopwatch.StartNew();
            long ultimo = 0;
            int leido;

            while ((leido = await datos.ReadAsync(buffer, limite.Token)) > 0)
            {
                total += leido;
                if (reloj.ElapsedMilliseconds - ultimo > 150)
                {
                    ultimo = reloj.ElapsedMilliseconds;
                    Mostrar(total, reloj.Elapsed.TotalSeconds);
                }
            }
            Mostrar(total, reloj.Elapsed.TotalSeconds);
        }

        private void Mostrar(long bytes, double segundos)
        {
            double mbps = bytes * 8 / 1_000_000.0 / segundos;
            texto.Text = $"{mbps:N1} Mbps";
            aguja.Angle = -90 + Math.Min(mbps, 500) / 500 * 180;
        }
    }
}
