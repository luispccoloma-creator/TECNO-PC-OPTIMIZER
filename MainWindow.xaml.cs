using System;
using System.IO;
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

        private void InformacionPC_Click(object sender, RoutedEventArgs e)
        {
            OcultarPaneles();

            PanelInformacionPC.Visibility = Visibility.Visible;

            var pc = pcService.ObtenerInformacionPC();

            TxtSistema.Text =
                "Windows: " + pc.SistemaOperativo;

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
            TxtDisco.Text =
                CrearResumenDiscos();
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

        private void ContinuarOptimizacion_Click(
            object sender,
            RoutedEventArgs e)
        {
            MessageBox.Show(
                "Perfil seleccionado: " +
                perfilSeleccionado +
                Environment.NewLine +
                Environment.NewLine +
                "Se mostrarán recomendaciones antes de aplicar cualquier cambio." +
                Environment.NewLine +
                Environment.NewLine +
                "Por ahora no se ha modificado ninguna configuración de Windows.",
                "Optimización segura",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }


        // ============================================================
        // RESUMEN DE TODOS LOS DISCOS
        // ============================================================

        private string CrearResumenDiscos()
        {
            try
            {
                string resultado =
                    "💾 Discos:" +
                    Environment.NewLine +
                    Environment.NewLine;


                bool hayDiscos = false;


                foreach (DriveInfo unidad in DriveInfo.GetDrives())
                {
                    if (!unidad.IsReady)
                        continue;


                    hayDiscos = true;


                    double totalGb =
                        unidad.TotalSize /
                        1024.0 /
                        1024.0 /
                        1024.0;


                    double libreGb =
                        unidad.AvailableFreeSpace /
                        1024.0 /
                        1024.0 /
                        1024.0;


                    int porcentajeLibre =
                        totalGb > 0
                        ? (int)Math.Round(
                            (libreGb / totalGb) * 100)
                        : 0;


                    porcentajeLibre =
                        Math.Clamp(
                            porcentajeLibre,
                            0,
                            100);


                    int bloquesLibres =
                        (int)Math.Round(
                            porcentajeLibre / 10.0);


                    string barra =
                        new string(
                            '█',
                            bloquesLibres) +

                        new string(
                            '░',
                            10 - bloquesLibres);


                    // ====================================================
                    // DETECTAR TIPO DEL DISCO
                    // ====================================================

                    string tipoDisco =
                        pcService.ObtenerTipoDiscoUnidad(
                            unidad.Name);


                    if (string.IsNullOrWhiteSpace(tipoDisco))
                    {
                        tipoDisco =
                            "Tipo no identificado";
                    }


                    // ====================================================
                    // MOSTRAR INFORMACIÓN
                    // ====================================================

                    resultado +=
                        "💾 " +
                        unidad.Name +
                        " (" +
                        unidad.DriveFormat +
                        ")" +
                        Environment.NewLine +

                        "   Tipo: " +
                        tipoDisco +
                        Environment.NewLine +

                        "   [" +
                        barra +
                        "] " +
                        porcentajeLibre +
                        "% libre" +
                        Environment.NewLine +

                        "   " +
                        Math.Round(
                            libreGb,
                            2) +
                        " GB disponibles de " +

                        Math.Round(
                            totalGb,
                            2) +
                        " GB" +

                        Environment.NewLine +
                        Environment.NewLine;
                }


                if (!hayDiscos)
                {
                    return
                        "💾 Discos: No detectados";
                }


                return resultado.TrimEnd();
            }
            catch
            {
                return
                    "💾 Discos: No detectados";
            }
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

        private void Limpieza_Click(
            object sender,
            RoutedEventArgs e)
        {
            MessageBox.Show(
                "Limpieza próximamente");
        }


        // ============================================================
        // PROGRAMAS
        // ============================================================

        private void Programas_Click(
            object sender,
            RoutedEventArgs e)
        {
            MessageBox.Show(
                "Centro de instalación próximamente");
        }


        // ============================================================
        // REPARACIÓN
        // ============================================================

        private void Reparacion_Click(
            object sender,
            RoutedEventArgs e)
        {
            MessageBox.Show(
                "Reparación próximamente");
        }


        // ============================================================
        // PERSONALIZACIÓN
        // ============================================================

        private void Personalizacion_Click(
            object sender,
            RoutedEventArgs e)
        {
            MessageBox.Show(
                "Personalización próximamente");
        }


        // ============================================================
        // RED
        // ============================================================

        private void Red_Click(
            object sender,
            RoutedEventArgs e)
        {
            MessageBox.Show(
                "Red próximamente");
        }


        // ============================================================
        // BACKUP
        // ============================================================

        private void Backup_Click(
            object sender,
            RoutedEventArgs e)
        {
            MessageBox.Show(
                "Backup próximamente");
        }


        // ============================================================
        // CONFIGURACIÓN
        // ============================================================

        private void Configuracion_Click(
            object sender,
            RoutedEventArgs e)
        {
            MessageBox.Show(
                "Configuración próximamente");
        }
    }
}