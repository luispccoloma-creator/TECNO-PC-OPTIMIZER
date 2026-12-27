using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shell;

namespace TecnoPCLuisOptimizer.Services
{
    // Barra de título al estilo Mac para todas las ventanas
    public static class EstiloMac
    {
        public static void Activar() => EventManager.RegisterClassHandler(
            typeof(Window), FrameworkElement.LoadedEvent,
            new RoutedEventHandler((s, e) => Aplicar((Window)s)));

        private static void Aplicar(Window v)
        {
            if (v.Content is not UIElement contenido || contenido is DockPanel { Tag: "mac" }) return;

            WindowChrome.SetWindowChrome(v, new WindowChrome
            {
                CaptionHeight = 34,
                GlassFrameThickness = new Thickness(0),
                UseAeroCaptionButtons = false,
                ResizeBorderThickness = new Thickness(v.ResizeMode == ResizeMode.NoResize ? 0 : 6)
            });

            bool cambiaTamano = v.ResizeMode is ResizeMode.CanResize or ResizeMode.CanResizeWithGrip;
            var botones = new StackPanel
            {
                Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Left,
                Margin = new Thickness(10, 0, 0, 0), Background = Brushes.Transparent
            };
            botones.Children.Add(Circulo("#FF5F57", "✕", "Cerrar", v.Close));
            if (v.ResizeMode != ResizeMode.NoResize)
                botones.Children.Add(Circulo("#FEBC2E", "–", "Minimizar", () => v.WindowState = WindowState.Minimized));
            if (cambiaTamano)
                botones.Children.Add(Circulo("#28C840", "+", "Maximizar", () => v.WindowState =
                    v.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized));
            botones.MouseEnter += (s, e) => Simbolos(botones, Brushes.Black);
            botones.MouseLeave += (s, e) => Simbolos(botones, Brushes.Transparent);

            var titulo = new TextBlock
            {
                Foreground = Brushes.White, FontWeight = FontWeights.SemiBold,
                HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
            };
            titulo.SetBinding(TextBlock.TextProperty, new Binding(nameof(Window.Title)) { Source = v });

            var barra = new Grid { Height = 34, Background = Color("#1E293B") };
            barra.Children.Add(titulo);
            barra.Children.Add(botones);

            v.Content = null;
            var raiz = new DockPanel { Tag = "mac" };
            DockPanel.SetDock(barra, Dock.Top);
            raiz.Children.Add(barra);
            raiz.Children.Add(contenido);
            v.Content = raiz;

            // Evita que los bordes se corten al maximizar
            void Ajustar() => raiz.Margin = new Thickness(v.WindowState == WindowState.Maximized ? 7 : 0);
            v.StateChanged += (s, e) => Ajustar();
            Ajustar();

            var medida = v.SizeToContent;
            if (medida != SizeToContent.Manual)
                v.Dispatcher.BeginInvoke(() =>
                {
                    v.SizeToContent = SizeToContent.Manual;
                    v.SizeToContent = medida;
                });
        }

        private static SolidColorBrush Color(string codigo) =>
            (SolidColorBrush)new BrushConverter().ConvertFromString(codigo)!;

        private static Button Circulo(string color, string simbolo, string ayuda, Action accion)
        {
            var circulo = new FrameworkElementFactory(typeof(Border));
            circulo.SetValue(Border.CornerRadiusProperty, new CornerRadius(7));
            circulo.SetValue(Border.BackgroundProperty, Color(color));
            var texto = new FrameworkElementFactory(typeof(ContentPresenter));
            texto.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            texto.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
            circulo.AppendChild(texto);

            var b = new Button
            {
                Style = new Style(typeof(Button)),
                Template = new ControlTemplate(typeof(Button)) { VisualTree = circulo },
                Content = simbolo, ToolTip = ayuda, Width = 14, Height = 14,
                Margin = new Thickness(0, 0, 8, 0), FontSize = 9, FontWeight = FontWeights.Bold,
                Foreground = Brushes.Transparent, Cursor = Cursors.Hand, Focusable = false
            };
            WindowChrome.SetIsHitTestVisibleInChrome(b, true);
            b.Click += (s, e) => accion();
            return b;
        }

        private static void Simbolos(Panel panel, Brush color)
        {
            foreach (Button b in panel.Children) b.Foreground = color;
        }
    }
}
