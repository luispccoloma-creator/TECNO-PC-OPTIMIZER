using System;
using System.IO;
using System.Management;
using System.Windows.Controls;

namespace TecnoPCLuisOptimizer.Views
{
    public partial class InformacionPC : Page
    {
        public InformacionPC()
        {
            InitializeComponent();
            CargarDatos();
        }

        private void CargarDatos()
        {
            TxtNombrePC.Text = Environment.MachineName;
            TxtUsuario.Text = Environment.UserName;
            TxtWindows.Text = Environment.OSVersion.ToString();

            try
            {
                using (ManagementObjectSearcher cpu =
                    new ManagementObjectSearcher("SELECT Name FROM Win32_Processor"))
                {
                    foreach (ManagementObject item in cpu.Get())
                    {
                        TxtProcesador.Text = item["Name"]?.ToString() ?? "No detectado";
                    }
                }
            }
            catch
            {
                TxtProcesador.Text = "No detectado";
            }

            try
            {
                using (ManagementObjectSearcher ram =
                    new ManagementObjectSearcher(
                        "SELECT TotalPhysicalMemory FROM Win32_ComputerSystem"))
                {
                    foreach (ManagementObject item in ram.Get())
                    {
                        double memoria = Convert.ToDouble(item["TotalPhysicalMemory"])
                            / 1024 / 1024 / 1024;

                        TxtMemoria.Text = Math.Round(memoria, 2) + " GB";
                    }
                }
            }
            catch
            {
                TxtMemoria.Text = "No detectada";
            }

            try
            {
                using (ManagementObjectSearcher equipo =
                    new ManagementObjectSearcher(
                        "SELECT Manufacturer, Model FROM Win32_ComputerSystem"))
                {
                    foreach (ManagementObject item in equipo.Get())
                    {
                        TxtFabricante.Text =
                            item["Manufacturer"]?.ToString() ?? "No detectado";

                        TxtModelo.Text =
                            item["Model"]?.ToString() ?? "No detectado";
                    }
                }
            }
            catch
            {
                TxtFabricante.Text = "No detectado";
                TxtModelo.Text = "No detectado";
            }

            try
            {
                using (ManagementObjectSearcher placa =
                    new ManagementObjectSearcher(
                        "SELECT Manufacturer, Product FROM Win32_BaseBoard"))
                {
                    foreach (ManagementObject item in placa.Get())
                    {
                        TxtPlaca.Text =
                            (item["Manufacturer"]?.ToString() ?? "") + " " +
                            (item["Product"]?.ToString() ?? "");
                    }
                }
            }
            catch
            {
                TxtPlaca.Text = "No detectada";
            }

            try
            {
                using (ManagementObjectSearcher video =
                    new ManagementObjectSearcher(
                        "SELECT Name FROM Win32_VideoController"))
                {
                    foreach (ManagementObject item in video.Get())
                    {
                        TxtGrafica.Text =
                            item["Name"]?.ToString() ?? "No detectada";
                    }
                }
            }
            catch
            {
                TxtGrafica.Text = "No detectada";
            }

            try
            {
                string discos = "";

                foreach (DriveInfo unidad in DriveInfo.GetDrives())
                {
                    if (!unidad.IsReady)
                        continue;

                    double totalGb =
                        unidad.TotalSize / 1024.0 / 1024.0 / 1024.0;

                    double libreGb =
                        unidad.AvailableFreeSpace / 1024.0 / 1024.0 / 1024.0;

                    discos +=
                        "💾 " + unidad.Name + " (" + unidad.DriveFormat + ")" +
                        Environment.NewLine +
                        "   Total: " + Math.Round(totalGb, 2) + " GB" +
                        "  |  Disponible: " + Math.Round(libreGb, 2) + " GB" +
                        Environment.NewLine +
                        Environment.NewLine;
                }

                TxtDisco.Text = string.IsNullOrWhiteSpace(discos)
                    ? "No detectados"
                    : discos.TrimEnd();
            }
            catch
            {
                TxtDisco.Text = "No detectados";
            }
        }
    }
}