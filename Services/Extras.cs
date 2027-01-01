using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;

namespace TecnoPCLuisOptimizer.Services
{
    public static class Extras
    {
        public static long BytesLiberados;

        // Devuelve true si se puede continuar con los cambios
        public static bool PuntoRestauracion()
        {
            var r = MessageBox.Show("¿Crear un punto de restauración antes de continuar? (recomendado)",
                "Seguridad", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
            if (r == MessageBoxResult.Cancel) return false;
            if (r == MessageBoxResult.No) return true;
            try
            {
                using var p = Process.Start(new ProcessStartInfo("powershell.exe",
                    "-NoProfile -Command \"$ErrorActionPreference='Stop'; try { Enable-ComputerRestore -Drive $env:SystemDrive; " +
                    "Checkpoint-Computer -Description 'Tecno PC Luis' -RestorePointType MODIFY_SETTINGS -WarningAction Stop } catch { exit 1 }\"")
                    { UseShellExecute = true, Verb = "runas" })!;
                p.WaitForExit();
                if (p.ExitCode == 0) return true;
            }
            catch (System.ComponentModel.Win32Exception) { }
            return MessageBox.Show("No se creó un punto nuevo (Windows permite uno cada 24 horas). ¿Continuar de todos modos?",
                "Seguridad", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes;
        }

        public static string CrearReporte()
        {
            var pc = new PCInfoService().ObtenerInformacionPC();
            var (cpu, gpu) = Temperaturas.Leer();
            var t = new StringBuilder($"REPORTE TECNO PC LUIS - {DateTime.Now:g}\n\n");
            foreach (var p in pc.GetType().GetProperties()) t.AppendLine($"{p.Name}: {p.GetValue(pc)}");
            t.AppendLine($"Temperatura CPU: {(cpu.HasValue ? $"{cpu:N0} °C" : "no disponible")}");
            t.AppendLine($"Temperatura GPU: {(gpu.HasValue ? $"{gpu:N0} °C" : "no disponible")}");
            t.AppendLine($"Espacio liberado en esta sesión: {BytesLiberados / 1048576.0:N0} MB\n\nAJUSTES");
            foreach (var a in Optimizador.Ajustes)
                t.AppendLine($"[{(Optimizador.EstaAplicado(a) ? "Aplicado" : "Sin aplicar")}] {a.Nombre}");
            string ruta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                $"Reporte-{DateTime.Now:yyyyMMdd-HHmmss}.txt");
            File.WriteAllText(ruta, t.ToString(), Encoding.UTF8);
            return ruta;
        }
    }
}
