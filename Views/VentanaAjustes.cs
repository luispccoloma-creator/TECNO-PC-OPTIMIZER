using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using TecnoPCLuisOptimizer.Services;

namespace TecnoPCLuisOptimizer.Views
{
    public class VentanaAjustes : Window
    {
        public VentanaAjustes(string perfil)
        {
            Title = "Perfil " + perfil;
            Width = 480;
            SizeToContent = SizeToContent.Height;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = new SolidColorBrush(Color.FromRgb(15, 23, 42));

            var panel = new StackPanel { Margin = new Thickness(20) };
            panel.Children.Add(Texto("Marca lo que quieres aplicar:"));

            var casillas = new List<CheckBox>();
            foreach (var a in Optimizador.Ajustes.Where(a => a.Sirve(perfil)))
            {
                var c = new CheckBox { Content = Texto(a.Nombre + (Optimizador.EstaAplicado(a) ? "  ✔ Aplicado" : "  · Sin aplicar")), Tag = a, IsChecked = true, Margin = new Thickness(0, 6, 0, 0) };
                casillas.Add(c);
                panel.Children.Add(c);
            }

            panel.Children.Add(Boton("Aplicar lo marcado", () =>
            {
                var elegidos = casillas.Where(c => c.IsChecked == true).ToList();
                if (!Extras.PuntoRestauracion()) return;
                foreach (var c in elegidos) Optimizador.Aplicar((Ajuste)c.Tag);
                MessageBox.Show(elegidos.Count + " ajustes aplicados. Cierra sesión o reinicia para verlos.");
                Close();
            }));

            panel.Children.Add(Boton("Deshacer todos los cambios", () =>
                MessageBox.Show(Optimizador.DeshacerTodo() + " ajustes restaurados.")));

            panel.Children.Add(Boton("Guardar reporte en el Escritorio", () =>
                MessageBox.Show("Reporte guardado en:\n" + Extras.CrearReporte())));

            Content = panel;
        }

        private static TextBlock Texto(string t) =>
            new() { Text = t, Foreground = Brushes.White, FontSize = 14 };

        private static Button Boton(string texto, Action accion)
        {
            var b = new Button { Content = texto, Padding = new Thickness(10), Margin = new Thickness(0, 14, 0, 0) };
            b.Click += (s, e) =>
            {
                try { accion(); }
                catch (Exception ex) { MessageBox.Show("No se pudo completar: " + ex.Message); }
            };
            return b;
        }
    }
}
