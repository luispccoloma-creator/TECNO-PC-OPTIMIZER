using System;
using System.IO;
using System.Management;
using TecnoPCLuisOptimizer.Models;

namespace TecnoPCLuisOptimizer.Services
{
    public class PCInfoService
    {
        // ============================================================
        // TIPO DEL DISCO DEL SISTEMA C:
        // ============================================================

        public string TipoDiscoSistema { get; private set; }
            = "No disponible";


        // ============================================================
        // INFORMACIÓN GENERAL DEL PC
        // ============================================================

        public PCInfo ObtenerInformacionPC()
        {
            PCInfo info = new PCInfo();

            info.NombreEquipo = Environment.MachineName;
            info.Usuario = Environment.UserName;
            info.SistemaOperativo = Environment.OSVersion.ToString();

            info.Procesador = ObtenerProcesador();
            info.MemoriaRAM = ObtenerMemoriaRAM();

            info.Fabricante = ObtenerFabricante();
            info.Modelo = ObtenerModelo();

            info.PlacaMadre = ObtenerPlacaMadre();

            info.TarjetaGrafica = ObtenerGrafica();

            // Todos los discos
            info.Discos = ObtenerDiscos();

            // Solamente el disco del sistema C:
            TipoDiscoSistema = ObtenerDiscoSistema();

            return info;
        }


        // ============================================================
        // PROCESADOR
        // ============================================================

        private string ObtenerProcesador()
        {
            try
            {
                using (ManagementObjectSearcher searcher =
                    new ManagementObjectSearcher(
                        "SELECT Name FROM Win32_Processor"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        return obj["Name"]?.ToString()
                            ?? "No encontrado";
                    }
                }
            }
            catch
            {
            }

            return "No disponible";
        }


        // ============================================================
        // MEMORIA RAM
        // ============================================================

        private string ObtenerMemoriaRAM()
        {
            try
            {
                using (ManagementObjectSearcher searcher =
                    new ManagementObjectSearcher(
                        "SELECT TotalPhysicalMemory FROM Win32_ComputerSystem"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        object? valor = obj["TotalPhysicalMemory"];

                        if (valor == null)
                            continue;

                        double ram = Convert.ToDouble(valor);

                        double gb =
                            ram /
                            1024.0 /
                            1024.0 /
                            1024.0;

                        return Math.Round(gb, 2) + " GB";
                    }
                }
            }
            catch
            {
            }

            return "No disponible";
        }


        // ============================================================
        // FABRICANTE
        // ============================================================

        private string ObtenerFabricante()
        {
            try
            {
                using (ManagementObjectSearcher searcher =
                    new ManagementObjectSearcher(
                        "SELECT Manufacturer FROM Win32_ComputerSystem"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        return obj["Manufacturer"]?.ToString()
                            ?? "No encontrado";
                    }
                }
            }
            catch
            {
            }

            return "No disponible";
        }


        // ============================================================
        // MODELO
        // ============================================================

        private string ObtenerModelo()
        {
            try
            {
                using (ManagementObjectSearcher searcher =
                    new ManagementObjectSearcher(
                        "SELECT Model FROM Win32_ComputerSystem"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        return obj["Model"]?.ToString()
                            ?? "No encontrado";
                    }
                }
            }
            catch
            {
            }

            return "No disponible";
        }


        // ============================================================
        // PLACA MADRE
        // ============================================================

        private string ObtenerPlacaMadre()
        {
            try
            {
                using (ManagementObjectSearcher searcher =
                    new ManagementObjectSearcher(
                        "SELECT Manufacturer, Product FROM Win32_BaseBoard"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        string fabricante =
                            obj["Manufacturer"]?.ToString() ?? "";

                        string producto =
                            obj["Product"]?.ToString() ?? "";

                        string resultado =
                            (fabricante + " " + producto).Trim();

                        return string.IsNullOrWhiteSpace(resultado)
                            ? "No disponible"
                            : resultado;
                    }
                }
            }
            catch
            {
            }

            return "No disponible";
        }


        // ============================================================
        // TARJETA GRÁFICA
        // ============================================================

        private string ObtenerGrafica()
        {
            try
            {
                using (ManagementObjectSearcher searcher =
                    new ManagementObjectSearcher(
                        "SELECT Name FROM Win32_VideoController"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        return obj["Name"]?.ToString()
                            ?? "No encontrada";
                    }
                }
            }
            catch
            {
            }

            return "No disponible";
        }


        // ============================================================
        // TODOS LOS DISCOS
        // ============================================================

        private string ObtenerDiscos()
        {
            try
            {
                string resultado =
                    "💾 Discos:" +
                    Environment.NewLine +
                    Environment.NewLine;

                foreach (DriveInfo unidad in DriveInfo.GetDrives())
                {
                    if (!unidad.IsReady)
                        continue;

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
                        Math.Max(
                            0,
                            Math.Min(
                                100,
                                porcentajeLibre));

                    int bloquesLibres =
                        (int)Math.Round(
                            porcentajeLibre / 10.0);

                    bloquesLibres =
                        Math.Max(
                            0,
                            Math.Min(
                                10,
                                bloquesLibres));

                    string barra =
                        new string(
                            '█',
                            bloquesLibres)
                        +
                        new string(
                            '░',
                            10 - bloquesLibres);


                    // ------------------------------------------------
                    // NOMBRE DEL VOLUMEN
                    // ------------------------------------------------

                    string nombre;

                    try
                    {
                        nombre = unidad.VolumeLabel;
                    }
                    catch
                    {
                        nombre = "";
                    }

                    if (string.IsNullOrWhiteSpace(nombre))
                    {
                        nombre = "Sin nombre";
                    }


                    // ------------------------------------------------
                    // TIPO FÍSICO
                    // ------------------------------------------------

                    string tipoDisco =
                        ObtenerTipoDiscoUnidad(
                            unidad.Name);


                    // ------------------------------------------------
                    // RESULTADO
                    // ------------------------------------------------

                    resultado +=
                        "💾 " +
                        unidad.Name +
                        " (" +
                        nombre +
                        ")" +
                        Environment.NewLine +

                        "   Tipo: " +
                        tipoDisco +
                        Environment.NewLine +

                        "   Formato: " +
                        unidad.DriveFormat +
                        Environment.NewLine +

                        "   [" +
                        barra +
                        "] " +
                        porcentajeLibre +
                        "% libre" +
                        Environment.NewLine +

                        "   " +
                        Math.Round(libreGb, 2) +
                        " GB disponibles de " +
                        Math.Round(totalGb, 2) +
                        " GB" +
                        Environment.NewLine +

                        Environment.NewLine;
                }

                return resultado.TrimEnd();
            }
            catch
            {
                return "💾 Discos: No disponibles";
            }
        }


        // ============================================================
        // MÉTODO PÚBLICO
        // C:, D:, E:, F:, ETC.
        // ============================================================

        public string ObtenerTipoDiscoUnidad(
            string letraUnidad)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(letraUnidad))
                    return "No identificado";

                string letra =
                    letraUnidad
                        .Trim()
                        .TrimEnd('\\');

                if (!letra.EndsWith(":"))
                    letra += ":";


                using (ManagementObjectSearcher searcher =
                    new ManagementObjectSearcher(
                        "SELECT DeviceID, DiskIndex " +
                        "FROM Win32_DiskPartition"))
                {
                    foreach (ManagementObject particion
                        in searcher.Get())
                    {
                        string partitionId =
                            particion["DeviceID"]?.ToString()
                            ?? "";

                        if (string.IsNullOrWhiteSpace(partitionId))
                            continue;

                        object? valorIndice =
                            particion["DiskIndex"];

                        if (valorIndice == null)
                            continue;

                        int diskIndex =
                            Convert.ToInt32(valorIndice);


                        string consulta =
                            "ASSOCIATORS OF " +
                            "{Win32_DiskPartition.DeviceID='" +
                            EscaparWmi(partitionId) +
                            "'} " +
                            "WHERE AssocClass=" +
                            "Win32_LogicalDiskToPartition";


                        using (ManagementObjectSearcher unidades =
                            new ManagementObjectSearcher(
                                consulta))
                        {
                            foreach (ManagementObject unidad
                                in unidades.Get())
                            {
                                string dispositivo =
                                    unidad["DeviceID"]?.ToString()
                                    ?? "";

                                if (string.Equals(
                                    dispositivo,
                                    letra,
                                    StringComparison.OrdinalIgnoreCase))
                                {
                                    return ObtenerTipoDiscoPorIndice(
                                        diskIndex);
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
            }

            return "Tipo de disco no identificado";
        }


        // ============================================================
        // DISCO DEL SISTEMA
        // ============================================================

        private string ObtenerDiscoSistema()
        {
            return ObtenerTipoDiscoUnidad("C:");
        }


        // ============================================================
        // OBTENER DISCO FÍSICO
        // ============================================================

        private string ObtenerTipoDiscoPorIndice(
            int diskIndex)
        {
            try
            {
                using (ManagementObjectSearcher searcher =
                    new ManagementObjectSearcher(
                        "SELECT DeviceID, Model, MediaType, " +
                        "InterfaceType, PNPDeviceID, Index " +
                        "FROM Win32_DiskDrive " +
                        "WHERE Index=" +
                        diskIndex))
                {
                    foreach (ManagementObject disco
                        in searcher.Get())
                    {
                        return DetectarTipoDisco(disco);
                    }
                }
            }
            catch
            {
            }

            return "Tipo de disco no identificado";
        }


        // ============================================================
        // DETECCIÓN PRINCIPAL
        // ============================================================

        private string DetectarTipoDisco(
            ManagementObject disco)
        {
            try
            {
                string deviceId =
                    disco["DeviceID"]?.ToString()
                    ?? "";

                string modelo =
                    disco["Model"]?.ToString()
                    ?? "";

                string mediaType =
                    disco["MediaType"]?.ToString()
                    ?? "";

                string interfaceType =
                    disco["InterfaceType"]?.ToString()
                    ?? "";

                string pnpDeviceId =
                    disco["PNPDeviceID"]?.ToString()
                    ?? "";


                string modeloMayusculas =
                    modelo.ToUpperInvariant();

                string texto =
                    (
                        modelo +
                        " " +
                        mediaType +
                        " " +
                        interfaceType +
                        " " +
                        pnpDeviceId
                    ).ToUpperInvariant();


                // ====================================================
                // PRIMERO: MODELO
                // ====================================================

                // Tu W800S es un SSD SATA M.2.
                // Se comprueba antes de MediaType porque Windows
                // puede identificarlo incorrectamente como HDD.

                if (modeloMayusculas.Contains("W800S"))
                {
                    return "SSD SATA (M.2)";
                }


                // ====================================================
                // NVMe
                // ====================================================

                if (texto.Contains("NVME"))
                {
                    return "SSD NVMe (M.2)";
                }


                // ====================================================
                // MODELO QUE INDICA M.2
                // ====================================================

                if ((modeloMayusculas.Contains("M.2") ||
                     modeloMayusculas.Contains("M2")) &&
                    !modeloMayusculas.Contains("NVME"))
                {
                    return "SSD SATA (M.2)";
                }


                // ====================================================
                // MODELO QUE INDICA SSD
                // ====================================================

                if (modeloMayusculas.Contains("SSD") ||
                    modeloMayusculas.Contains("SOLID STATE"))
                {
                    return "SSD SATA";
                }


                // ====================================================
                // MODELOS CONOCIDOS DE SSD SATA
                // ====================================================

                if (EsModeloSSD(modeloMayusculas))
                {
                    return "SSD SATA";
                }


                // ====================================================
                // MSFT PHYSICAL DISK
                // ====================================================

                string? resultado =
                    DetectarConMSFTPhysicalDisk(
                        deviceId,
                        modelo);

                if (!string.IsNullOrWhiteSpace(resultado))
                {
                    return resultado;
                }


                // ====================================================
                // SATA + SSD
                // ====================================================

                if ((texto.Contains("SATA") ||
                     texto.Contains("ATA")) &&
                    (texto.Contains("SSD") ||
                     texto.Contains("SOLID STATE")))
                {
                    return "SSD SATA";
                }


                // ====================================================
                // SSD GENÉRICO
                // ====================================================

                if (texto.Contains("SSD") ||
                    texto.Contains("SOLID STATE"))
                {
                    return "SSD";
                }


                // ====================================================
                // HDD
                // ====================================================

                if (texto.Contains("HDD") ||
                    texto.Contains("HARD DISK") ||
                    texto.Contains("HARD DRIVE"))
                {
                    return "Disco mecánico (HDD)";
                }


                // ====================================================
                // INTERFAZ SATA
                // ====================================================

                if (interfaceType.Equals(
                        "SATA",
                        StringComparison.OrdinalIgnoreCase))
                {
                    return "SSD SATA";
                }


                // ====================================================
                // MEDIA TYPE
                // ====================================================

                if (mediaType.IndexOf(
                        "SSD",
                        StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return "SSD";
                }

                if (mediaType.IndexOf(
                        "HDD",
                        StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return "Disco mecánico (HDD)";
                }
            }
            catch
            {
            }

            return "Tipo de disco no identificado";
        }


        // ============================================================
        // DETECCIÓN MEDIANTE MSFT_PhysicalDisk
        // ============================================================

        private string? DetectarConMSFTPhysicalDisk(
            string deviceId,
            string modelo)
        {
            try
            {
                string? indice =
                    ObtenerIndicePhysicalDrive(
                        deviceId);

                if (string.IsNullOrWhiteSpace(indice))
                    return null;


                using (ManagementObjectSearcher searcher =
                    new ManagementObjectSearcher(
                        @"root\Microsoft\Windows\Storage",
                        "SELECT DeviceId, FriendlyName, " +
                        "BusType, MediaType, FormFactor " +
                        "FROM MSFT_PhysicalDisk"))
                {
                    foreach (ManagementObject disco
                        in searcher.Get())
                    {
                        string physicalId =
                            disco["DeviceId"]?.ToString()
                            ?? "";

                        if (!string.Equals(
                            physicalId,
                            indice,
                            StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }


                        int busType =
                            Convert.ToInt32(
                                disco["BusType"] ?? 0);

                        int mediaType =
                            Convert.ToInt32(
                                disco["MediaType"] ?? 0);

                        int formFactor =
                            Convert.ToInt32(
                                disco["FormFactor"] ?? 0);

                        string friendlyName =
                            disco["FriendlyName"]?.ToString()
                            ?? "";

                        string nombre =
                            friendlyName.ToUpperInvariant();


                        // =================================================
                        // NVMe
                        // =================================================

                        if (busType == 17)
                        {
                            return "SSD NVMe (M.2)";
                        }


                        // =================================================
                        // SATA
                        // =================================================

                        if (busType == 11)
                        {
                            // Si el modelo ya fue identificado como SSD,
                            // conservar SSD SATA.
                            if (EsModeloSSD(modelo))
                            {
                                return "SSD SATA";
                            }

                            // M.2 indicado por nombre.
                            if (formFactor == 5 ||
                                nombre.Contains("M.2") ||
                                nombre.Contains("M2"))
                            {
                                return "SSD SATA (M.2)";
                            }

                            // Si el dispositivo es SSD.
                            if (mediaType == 4 ||
                                nombre.Contains("SSD") ||
                                nombre.Contains("SOLID STATE"))
                            {
                                return "SSD SATA";
                            }

                            // IMPORTANTE:
                            // No confiar ciegamente en MediaType.
                            if (mediaType == 3)
                            {
                                string informacion =
                                    ObtenerInformacionCompletaDisco(
                                        indice);

                                if (EsModeloSSD(informacion))
                                {
                                    return "SSD SATA";
                                }

                                return "Disco mecánico (HDD)";
                            }

                            return "SSD SATA";
                        }


                        // =================================================
                        // USB
                        // =================================================

                        if (busType == 7)
                        {
                            if (EsModeloSSD(modelo) ||
                                nombre.Contains("SSD") ||
                                nombre.Contains("SOLID STATE"))
                            {
                                return "SSD SATA";
                            }
                        }


                        // =================================================
                        // SSD
                        // =================================================

                        if (mediaType == 4)
                        {
                            if (nombre.Contains("M.2") ||
                                nombre.Contains("M2"))
                            {
                                return "SSD SATA (M.2)";
                            }

                            return "SSD";
                        }


                        // =================================================
                        // HDD
                        // =================================================

                        if (mediaType == 3)
                        {
                            string informacion =
                                ObtenerInformacionCompletaDisco(
                                    indice);

                            if (EsModeloSSD(informacion))
                            {
                                return "SSD SATA";
                            }

                            return "Disco mecánico (HDD)";
                        }
                    }
                }
            }
            catch
            {
            }

            return null;
        }


        // ============================================================
        // OBTENER INFORMACIÓN COMPLETA DEL DISCO
        // ============================================================

        private string ObtenerInformacionCompletaDisco(
            string indice)
        {
            try
            {
                if (!int.TryParse(
                    indice,
                    out int numeroDisco))
                {
                    return "";
                }

                using (ManagementObjectSearcher searcher =
                    new ManagementObjectSearcher(
                        "SELECT Model, Manufacturer, " +
                        "PNPDeviceID, InterfaceType, MediaType " +
                        "FROM Win32_DiskDrive " +
                        "WHERE Index=" +
                        numeroDisco))
                {
                    foreach (ManagementObject disco
                        in searcher.Get())
                    {
                        string modelo =
                            disco["Model"]?.ToString()
                            ?? "";

                        string fabricante =
                            disco["Manufacturer"]?.ToString()
                            ?? "";

                        string pnp =
                            disco["PNPDeviceID"]?.ToString()
                            ?? "";

                        string interfaz =
                            disco["InterfaceType"]?.ToString()
                            ?? "";

                        string media =
                            disco["MediaType"]?.ToString()
                            ?? "";

                        return
                            modelo + " " +
                            fabricante + " " +
                            pnp + " " +
                            interfaz + " " +
                            media;
                    }
                }
            }
            catch
            {
            }

            return "";
        }


        // ============================================================
        // COMPROBAR SI ES UN SSD
        // ============================================================

        private bool EsModeloSSD(
            string informacion)
        {
            if (string.IsNullOrWhiteSpace(informacion))
                return false;

            string texto =
                informacion.ToUpperInvariant();


            string[] indicadores =
            {
                "SSD",
                "SOLID STATE",
                "NVME",

                // Tu SSD
                "W800S",

                // Fabricantes/modelos comunes
                "KINGSTON",
                "CRUCIAL",
                "SAMSUNG SSD",
                "WD BLUE SA",
                "WD GREEN",
                "WD BLACK SN",
                "870 EVO",
                "860 EVO",
                "870 QVO",
                "860 QVO",
                "MX500",
                "BX500",
                "SU650",
                "SU800",
                "SU900",
                "A400",
                "KC600",
                "P3",
                "P5",
                "P31",
                "P41"
            };


            foreach (string indicador
                in indicadores)
            {
                if (texto.Contains(indicador))
                {
                    return true;
                }
            }

            return false;
        }


        // ============================================================
        // OBTENER ÍNDICE PHYSICALDRIVE
        // ============================================================

        private string? ObtenerIndicePhysicalDrive(
            string deviceId)
        {
            try
            {
                const string prefijo =
                    @"\\.\PHYSICALDRIVE";

                if (deviceId.StartsWith(
                    prefijo,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return deviceId.Substring(
                        prefijo.Length);
                }
            }
            catch
            {
            }

            return null;
        }


        // ============================================================
        // ESCAPAR WMI
        // ============================================================

        private string EscaparWmi(
            string valor)
        {
            return valor
                .Replace("\\", "\\\\")
                .Replace("'", "\\'");
        }
    }
}