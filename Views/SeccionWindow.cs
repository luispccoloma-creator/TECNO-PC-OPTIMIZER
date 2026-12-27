using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace TecnoPCLuisOptimizer.Views
{
    public class SeccionWindow : Window
    {
        private readonly StackPanel panel = new StackPanel { Margin = new Thickness(25) };

        public SeccionWindow(string seccion)
        {
            Title = seccion + " - Tecno PC Luis Optimizer";
            Width = 600;
            Height = 600;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = new SolidColorBrush(Color.FromRgb(16, 24, 40));
            Content = new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };

            panel.Children.Add(new TextBlock
            {
                Text = seccion.ToUpper(),
                FontSize = 28,
                Foreground = new SolidColorBrush(Color.FromRgb(0, 217, 255))
            });

            switch (seccion)
            {
                case "Programas":
                    Programa("7-Zip", "7zip.7zip");
                    Programa("VLC", "VideoLAN.VLC");
                    Programa("Google Chrome", "Google.Chrome");
                    Programa("Brave", "Brave.Brave");
                    Programa("Notepad++", "Notepad++.Notepad++");
                    Programa("Visual C++ x64", "Microsoft.VCRedist.2015+.x64");
                    Programa("Firefox", "Mozilla.Firefox");
                    Programa("Adobe Reader", "Adobe.Acrobat.Reader.64-bit");
                    Programa("Zoom", "Zoom.Zoom");
                    Programa("Discord", "Discord.Discord");
                    Programa("Steam", "Valve.Steam");
                    Programa("OBS Studio", "OBSProject.OBSStudio");
                    Programa("PowerToys", "Microsoft.PowerToys");
                    Programa("Everything (buscador)", "voidtools.Everything");
                    Accion("Ninite", "Abre ninite.com: marcas varios programas y descargas un solo instalador.",
                        () => Abrir("https://ninite.com"));
                    Accion("Chris Titus WinUtil",
                        "Herramienta de otro autor. Descarga de Internet su versión actual y la ejecuta como administrador. " +
                        "Puede hacer cambios grandes en Windows: crea antes un punto de restauración y aplica solo lo que entiendas.",
                        () => Iniciar("powershell.exe",
                            "-NoExit -ExecutionPolicy Bypass -Command \"irm https://christitus.com/win | iex\"", true));
                    break;

                case "Reparación":
                    Accion("Revisar archivos de Windows (SFC)", "Busca y repara archivos dañados. Puede tardar.",
                        () => Consola("sfc /scannow", true));
                    Accion("Reparar imagen de Windows (DISM)", "Necesita Internet. Puede tardar bastante.",
                        () => Consola("DISM /Online /Cleanup-Image /RestoreHealth", true));
                    Accion("Revisar el disco C:", "Analiza el disco sin reiniciar.",
                        () => Consola("chkdsk C: /scan", true));
                    break;

                case "Personalización":
                    Accion("Muelle (dock estilo Mac)",
                        "Reemplaza la barra de tareas por un dock. Abre su página oficial: descarga Muelle-Setup.exe.",
                        () => Abrir("https://github.com/crafter-station/Muelle/releases/latest"));
                    Accion("Fondo de pantalla", "Abre Configuración de Windows.", () => Abrir("ms-settings:personalization-background"));
                    Accion("Colores", "Modo claro u oscuro y color principal.", () => Abrir("ms-settings:colors"));
                    Accion("Temas", "Cambiar el tema completo.", () => Abrir("ms-settings:themes"));
                    Accion("Barra de tareas", "Iconos y posición.", () => Abrir("ms-settings:taskbar"));
                    Accion("Menú Inicio", "Qué aparece en Inicio.", () => Abrir("ms-settings:personalization-start"));
                    break;

                case "Red":
                    Accion("Velocidad de Internet",
                        "Mide respuesta, bajada y subida usando los servidores de Cloudflare. Gasta hasta unos 110 MB de datos.",
                        MedirVelocidad);
                    panel.Children.Add(velocidad);
                    Accion("Ver mi configuración de red", "Muestra la dirección IP y los adaptadores.",
                        () => Consola("ipconfig /all", false));
                    Accion("Probar Internet", "Envía 8 señales a un servidor para ver la respuesta.",
                        () => Consola("ping -n 8 8.8.8.8", false));
                    Accion("Limpiar caché DNS", "Ayuda cuando una página no carga.",
                        () => Consola("ipconfig /flushdns", false));
                    Accion("Restablecer Winsock", "Repara la conexión. Después hay que reiniciar la PC.",
                        () => Consola("netsh winsock reset", true));
                    break;

                case "Backup":
                    Accion("Crear punto de restauración", "Guarda la configuración de Windows. Permite uno cada 24 horas.",
                        () => Iniciar("powershell.exe",
                            "-NoExit -Command \"Enable-ComputerRestore -Drive 'C:\\'; Checkpoint-Computer -Description 'Tecno PC Luis' -RestorePointType MODIFY_SETTINGS\"", true));
                    Accion("Copiar Documentos, Escritorio e Imágenes", "Elige una carpeta, mejor en otro disco.", Respaldar);
                    break;

                default:
                    Accion("Windows Update", "Buscar actualizaciones.", () => Abrir("ms-settings:windowsupdate"));
                    Accion("Programas de inicio", "Elegir qué arranca con Windows.", () => Abrir("ms-settings:startupapps"));
                    Accion("Página del proyecto", "Tecno PC Luis Optimizer en GitHub.",
                        () => Abrir("https://github.com/luispccoloma-creator/TECNO-PC-OPTIMIZER"));
                    break;
            }

            var salir = new Button { Content = "Salir", Height = 40, FontSize = 16, Margin = new Thickness(0, 20, 0, 0) };
            Pintar(salir, "#C62828");
            salir.Click += (s, e) => Close();
            panel.Children.Add(salir);
        }

        private readonly TextBlock velocidad = new TextBlock
        {
            FontSize = 18,
            Foreground = Brushes.White,
            Margin = new Thickness(0, 10, 0, 0),
            TextWrapping = TextWrapping.Wrap
        };
        private bool midiendo;

        private async void MedirVelocidad()
        {
            if (midiendo) return;
            midiendo = true;

            try
            {
                using var web = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };

                web.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
                web.DefaultRequestHeaders.Referrer = new Uri("https://speed.cloudflare.com/");
                velocidad.Text = "Midiendo respuesta...";
                using var ping = new Ping();
                var respuesta = await ping.SendPingAsync("1.1.1.1", 3000);
                string ms = respuesta.Status == IPStatus.Success ? respuesta.RoundtripTime + " ms" : "sin respuesta";

                velocidad.Text = "Midiendo bajada...";
                var reloj = Stopwatch.StartNew();
                long bytes = 0;
                var bloque = new byte[81920];
                // Varios pedazos pequeños: el servidor rechaza descargas demasiado grandes
                for (int i = 0; i < 10 && reloj.Elapsed.TotalSeconds < 10; i++)
                {
                    using var datos = await web.GetStreamAsync("https://speed.cloudflare.com/__down?bytes=10000000");
                    int leidos;
                    while (reloj.Elapsed.TotalSeconds < 10 && (leidos = await datos.ReadAsync(bloque)) > 0)
                        bytes += leidos;
                }
                double bajada = bytes * 8 / 1000000.0 / reloj.Elapsed.TotalSeconds;

                velocidad.Text = "Midiendo subida...";
                var envio = new byte[10000000];
                reloj.Restart();
                using (var resultado = await web.PostAsync("https://speed.cloudflare.com/__up", new ByteArrayContent(envio)))
                    resultado.EnsureSuccessStatusCode();
                double subida = envio.Length * 8 / 1000000.0 / reloj.Elapsed.TotalSeconds;

                velocidad.Text = $"⬇ Bajada: {bajada:N1} Mbps\n⬆ Subida: {subida:N1} Mbps\n⏱ Respuesta: {ms}";
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is IOException ||
                                       ex is OperationCanceledException || ex is PingException)
            {
                velocidad.Text = "No se pudo medir. Revisa tu conexión. " + ex.Message;
            }
            finally
            {
                midiendo = false;
            }
        }

        // Usa el mismo estilo redondeado de la ventana principal
        internal static void Pintar(Button boton, string color)
        {
            boton.Style = (Style)Application.Current.MainWindow.FindResource("ProfileButton");
            boton.Height = boton.Content is string ? 42 : double.NaN;
            boton.Margin = new Thickness(0, 10, 0, 0);
            boton.Background = (Brush)new BrushConverter().ConvertFromString(color)!;
        }

        private void Programa(string nombre, string id) =>
            Accion("Instalar " + nombre, "Lo descarga e instala con winget. Necesita Internet.",
                () => Consola($"winget install --id {id} -e", false));

        private void Accion(string titulo, string detalle, Action hacer)
        {
            var texto = new StackPanel();
            texto.Children.Add(new TextBlock { Text = titulo, FontSize = 16, FontWeight = FontWeights.Bold });
            texto.Margin = new Thickness(12);
            texto.Children.Add(new TextBlock { Text = detalle, TextWrapping = TextWrapping.Wrap });

            var boton = new Button
            {
                Content = texto,
                Padding = new Thickness(12),
                Margin = new Thickness(0, 10, 0, 0),
                HorizontalContentAlignment = HorizontalAlignment.Left
            };

            string[] colores = { "#1565C0", "#00695C", "#6A1B9A", "#B45309", "#AD1457", "#4527A0" };
            Pintar(boton, colores[panel.Children.Count % colores.Length]);

            boton.Click += (s, e) =>
            {
                if (MessageBox.Show(this, detalle + "\n\n¿Continuar?", titulo,
                        MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
                try { hacer(); }
                catch (Win32Exception ex) { MessageBox.Show(this, "No se pudo abrir: " + ex.Message); }
                catch (IOException ex) { MessageBox.Show(this, ex.Message); }
            };

            panel.Children.Add(boton);
        }

        private static void Abrir(string destino) =>
            Process.Start(new ProcessStartInfo(destino) { UseShellExecute = true });

        private static void Consola(string comando, bool administrador) =>
            Iniciar("cmd.exe", "/k " + comando, administrador);

        private static void Iniciar(string programa, string argumentos, bool administrador) =>
            Process.Start(new ProcessStartInfo(programa, argumentos)
            {
                UseShellExecute = true,
                Verb = administrador ? "runas" : ""
            });

        private void Respaldar()
        {
            var dialogo = new Microsoft.Win32.OpenFolderDialog { Title = "¿Dónde guardar la copia?" };
            if (dialogo.ShowDialog(this) != true) return;

            string destino = Path.Combine(dialogo.FolderName, "Respaldo_" + DateTime.Now.ToString("yyyy-MM-dd"));
            string comando = "";
            var carpetas = new[]
            {
                (Environment.SpecialFolder.MyDocuments, "Documentos"),
                (Environment.SpecialFolder.DesktopDirectory, "Escritorio"),
                (Environment.SpecialFolder.MyPictures, "Imagenes")
            };

            foreach (var (carpeta, nombre) in carpetas)
            {
                string origen = Environment.GetFolderPath(carpeta);
                if ((destino + "\\").StartsWith(origen + "\\", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(this, "Elige una carpeta que no esté dentro de " + nombre + ".");
                    return;
                }
                if (comando != "") comando += " & ";
                comando += $"robocopy \"{origen}\" \"{Path.Combine(destino, nombre)}\" /E /XJ /R:1 /W:1";
            }

            Consola(comando, false);
        }
    }
}
