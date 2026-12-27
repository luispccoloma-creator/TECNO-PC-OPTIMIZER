using System;
using System.IO;
using System.Linq;
using System.Management;
using System.Windows;
using System.Windows.Controls;
using TecnoPCLuisOptimizer.Services;

namespace TecnoPCLuisOptimizer
{
    public partial class MainWindow : Window
    {
        private readonly PCInfoService pcService;
        private string perfilSeleccionado = "";

        public MainWindow()
        {
            InitializeComponent();

            pcService = new PCInfoService();

            PanelBienvenida.Width = 850;
            PanelBienvenida.Height = 570;
            PanelBienvenida.Child = new Views.PanelInicio(
                ("⚡ Inicio de Windows", "#B45309", () => new Views.VentanaArranque { Owner = this }.ShowDialog()),
                ("🚀 Optimizar", "#6A1B9A", () => Optimizar_Click(this, new RoutedEventArgs())),
                ("🧹 Limpieza", "#2E7D32", () => Limpieza_Click(this, new RoutedEventArgs())),
                ("🔧 Reparación", "#C62828", () => Reparacion_Click(this, new RoutedEventArgs())),
                ("🌐 Velocidad de Internet", "#0277BD", () => Red_Click(this, new RoutedEventArgs())));
        }


        // ============================================================
        // OCULTAR PANELES
        // ============================================================

        private void OcultarPaneles()
        {
            PanelBienvenida.Visibility = Visibility.Collapsed;
            PanelInformacionPC.Visibility = Visibility.Collapsed;
            PanelOptimizacion.Visibility = Visibility.Collapsed;
        }


        // ============================================================
        // INICIO
        // ============================================================

        private void Inicio_Click(object sender, RoutedEventArgs e)
        {
            OcultarPaneles();

            PanelBienvenida.Visibility = Visibility.Visible;
        }


        // ============================================================
        // INFORMACIÓN DEL PC
        // ============================================================

        // Nombre real: edición, versión y compilación
        private static string NombreWindows(string respaldo)
        {
            try
            {
                string nombre = respaldo;

                using (var q = new ManagementObjectSearcher(
                    "SELECT Caption, BuildNumber, OSArchitecture FROM Win32_OperatingSystem"))
                {
                    foreach (var o in q.Get())
                    {
                        using var clave = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(
                            @"SOFTWARE\Microsoft\Windows NT\CurrentVersion");

                        nombre = $"{o["Caption"]} {clave?.GetValue("DisplayVersion")} " +
                                 $"(compilación {o["BuildNumber"]}, {o["OSArchitecture"]})";
                    }
                }

                return nombre;
            }
            catch
            {
                return respaldo;
            }
        }


        private void InformacionPC_Click(object sender, RoutedEventArgs e)
        {
            OcultarPaneles();

            PanelInformacionPC.Visibility = Visibility.Visible;

            var pc = pcService.ObtenerInformacionPC();

            TxtSistema.Text =
                "Sistema: " + NombreWindows(pc.SistemaOperativo);

            TxtUsuario.Text =
                "Usuario: " + pc.Usuario;

            TxtNombrePC.Text =
                "Equipo: " + pc.NombreEquipo;

            TxtProcesador.Text =
                "Procesador: " + pc.Procesador;

            TxtMemoria.Text =
                "Memoria RAM: " + pc.MemoriaRAM;

            TxtFabricante.Text =
                "Fabricante: " + pc.Fabricante;

            TxtModelo.Text =
                "Modelo: " + pc.Modelo;

            TxtPlaca.Text =
                "Placa Madre: " + pc.PlacaMadre;

            TxtGrafica.Text =
                "Tarjeta Gráfica: " + pc.TarjetaGrafica;


            // Mostrar todos los discos con su tipo
            Views.PanelInicio.LlenarDiscos(PanelDiscos, pcService.ObtenerTipoDiscoUnidad);
        }


        // ============================================================
        // OPTIMIZACIÓN
        // ============================================================

        private void Optimizar_Click(object sender, RoutedEventArgs e)
        {
            OcultarPaneles();

            PanelOptimizacion.Visibility =
                Visibility.Visible;

            CargarInformacionOptimizacion();

            perfilSeleccionado = "";

            BtnContinuarOptimizacion.IsEnabled =
                false;

            TxtPerfilSeleccionado.Text =
                "Elige un perfil para ver sus recomendaciones.";
        }


        // ============================================================
        // INFORMACIÓN PARA OPTIMIZACIÓN
        // ============================================================

        private void CargarInformacionOptimizacion()
        {
            var pc =
                pcService.ObtenerInformacionPC();


            // Tipo de equipo
            TxtTipoEquipo.Text =
                DetectarTipoEquipo();


            // CPU
            TxtCpuOptimizacion.Text =
                pc.Procesador;


            // GPU
            TxtGpuOptimizacion.Text =
                pc.TarjetaGrafica;


            // RAM
            TxtRamOptimizacion.Text =
                pc.MemoriaRAM;


            // IMPORTANTE:
            // Aquí solamente se muestra el disco del sistema C:
            TxtDiscoOptimizacion.Text =
                "C: - " +
                pcService.TipoDiscoSistema;
        }


        // ============================================================
        // DETECTAR LAPTOP / ESCRITORIO
        // ============================================================

        private string DetectarTipoEquipo()
        {
            try
            {
                using (ManagementObjectSearcher bateria =
                    new ManagementObjectSearcher(
                        "SELECT Name, EstimatedChargeRemaining, BatteryStatus " +
                        "FROM Win32_Battery"))
                {
                    foreach (ManagementObject item in bateria.Get())
                    {
                        string nombreBateria =
                            item["Name"]?.ToString()
                            ?? "Batería integrada";

                        string carga =
                            item["EstimatedChargeRemaining"]?.ToString()
                            ?? "";

                        string estadoBateria =
                            string.IsNullOrWhiteSpace(carga)
                            ? "Estado de batería disponible"
                            : "Batería aproximada: " + carga + "%";


                        return
                            "💻 Laptop detectada" +
                            Environment.NewLine +
                            estadoBateria +
                            Environment.NewLine +
                            nombreBateria;
                    }
                }
            }
            catch
            {
            }


            return
                "🖥 PC de escritorio detectado" +
                Environment.NewLine +
                "Sin batería integrada detectada.";
        }


        // ============================================================
        // SELECCIÓN DE PERFIL
        // ============================================================

        private void Perfil_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button boton ||
                boton.Tag == null)
            {
                return;
            }


            perfilSeleccionado =
                boton.Tag.ToString() ?? "";


            BtnContinuarOptimizacion.IsEnabled =
                true;


            TxtPerfilSeleccionado.Text =
                perfilSeleccionado switch
                {
                    "Gamer" =>
                        "Perfil Gamer: prioriza recomendaciones de rendimiento, " +
                        "revisión de RAM, almacenamiento y programas abiertos.",

                    "Streaming" =>
                        "Perfil Streaming: revisa recursos para OBS, uso de CPU, " +
                        "memoria disponible y estabilidad general.",

                    "Gamer + Streaming" =>
                        "Perfil Gamer + Streaming: combina recomendaciones para " +
                        "jugar y realizar directos sin sobrecargar el equipo.",

                    "Diseño" =>
                        "Perfil Diseño: orientado a edición, renderizado, " +
                        "gráficos y disponibilidad de almacenamiento.",

                    "Programación" =>
                        "Perfil Programación: prioriza estabilidad, memoria " +
                        "para herramientas de desarrollo y espacio de proyectos.",

                    "Multimedia" =>
                        "Perfil Multimedia: prepara el equipo para video, " +
                        "música y reproducción de contenido.",

                    "Estudiantil" =>
                        "Perfil Estudiantil: busca equilibrio entre batería, " +
                        "navegación, clases virtuales y documentos.",

                    "Laptop" =>
                        "Perfil Laptop: recomienda equilibrio entre rendimiento, " +
                        "batería y temperatura.",

                    _ =>
                        "Perfil General: recomendaciones seguras para el uso diario."
                };
        }


        // ============================================================
        // CONTINUAR OPTIMIZACIÓN
        // ============================================================

        private void ContinuarOptimizacion_Click(object sender, RoutedEventArgs e)
        {
            new Views.VentanaAjustes(perfilSeleccionado) { Owner = this }.ShowDialog();
        }


        // ============================================================
        // VOLVER AL INICIO
        // ============================================================

        private void VolverInicio_Click(
            object sender,
            RoutedEventArgs e)
        {
            Inicio_Click(sender, e);
        }


        // ============================================================
        // LIMPIEZA
        // ============================================================

        private void Limpieza_Click(object sender, RoutedEventArgs e)
        {
            new Views.VentanaLimpiar { Owner = this }.ShowDialog();
        }


        // ============================================================
        // PROGRAMAS
        // ============================================================

        private void Programas_Click(object sender, RoutedEventArgs e)
        {
            new Views.VentanaProgramas { Owner = this }.ShowDialog();
        }


        // ============================================================
        // REPARACIÓN
        // ============================================================

        private void Reparacion_Click(object sender, RoutedEventArgs e)
        {
            new Views.VentanaReparacion { Owner = this }.ShowDialog();
        }


        // ============================================================
        // PERSONALIZACIÓN
        // ============================================================

        private void Personalizacion_Click(object sender, RoutedEventArgs e)
        {
            new Views.VentanaPersonalizar { Owner = this }.ShowDialog();
        }


        // ============================================================
        // RED
        // ============================================================

        private void Red_Click(object sender, RoutedEventArgs e)
        {
            new Views.VentanaVelocidad { Owner = this }.ShowDialog();
        }


        // ============================================================
        // BACKUP
        // ============================================================

        private void Backup_Click(object sender, RoutedEventArgs e)
        {
            new Views.VentanaBackup { Owner = this }.ShowDialog();
        }


        // ============================================================
        // CONFIGURACIÓN
        // ============================================================

        private void Actualizaciones_Click(object sender, RoutedEventArgs e) =>
            new Views.VentanaActualizaciones { Owner = this }.ShowDialog();

        private void Configuracion_Click(object sender, RoutedEventArgs e)
        {
            System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo("ms-settings:") { UseShellExecute = true });
        }
    }
}