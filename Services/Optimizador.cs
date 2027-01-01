using System.IO;
using Microsoft.Win32;

namespace TecnoPCLuisOptimizer.Services
{
    public record Ajuste(string Nombre, string Ruta, string Clave, object Valor, string Perfiles = "*")
    {
        public bool Sirve(string perfil) => Perfiles == "*" || Perfiles.Split(',').Contains(perfil);
    }

    public static class Optimizador
    {
        private const string Copia = @"Software\TecnoPCLuis\Copia";
        private const string Ver = @"Software\Microsoft\Windows\CurrentVersion\";
        private const string Juegos = "Gamer,Gamer + Streaming";

        // Todos son del usuario actual: no piden administrador
        public static readonly Ajuste[] Ajustes =
        {
            new("Desactivar grabación de Xbox en segundo plano", @"System\GameConfigStore", "GameDVR_Enabled", 0, "Gamer"),
            new("Desactivar capturas de Xbox", Ver + "GameDVR", "AppCaptureEnabled", 0, "Gamer"),
            new("Activar el Modo de juego", @"Software\Microsoft\GameBar", "AutoGameModeEnabled", 1, Juegos),
            new("Quitar transparencias", Ver + @"Themes\Personalize", "EnableTransparency", 0),
            new("Quitar animaciones de la barra de tareas", Ver + @"Explorer\Advanced", "TaskbarAnimations", 0),
            new("Abrir los menús más rápido", @"Control Panel\Desktop", "MenuShowDelay", "100"),
            new("Desactivar el ID de publicidad", Ver + "AdvertisingInfo", "Enabled", 0),
            new("Evitar instalación automática de apps sugeridas", Ver + "ContentDeliveryManager", "SilentInstalledAppsEnabled", 0),
            new("Quitar sugerencias del menú Inicio", Ver + "ContentDeliveryManager", "SystemPaneSuggestionsEnabled", 0),
        };

        public static bool EstaAplicado(Ajuste a)
        {
            using var key = Registry.CurrentUser.OpenSubKey(a.Ruta);
            return key?.GetValue(a.Clave)?.ToString() == a.Valor.ToString();
        }

        public static void Aplicar(Ajuste a)
        {
            using var copia = Registry.CurrentUser.CreateSubKey(Copia);
            using var key = Registry.CurrentUser.CreateSubKey(a.Ruta);
            string id = a.Ruta + "|" + a.Clave;

            // Guarda el valor original solo la primera vez
            if (copia.GetValue(id) == null)
            {
                object? antes = key.GetValue(a.Clave, null, RegistryValueOptions.DoNotExpandEnvironmentNames);
                if (antes == null) copia.SetValue(id, "NOEXISTE");
                else copia.SetValue(id, antes, key.GetValueKind(a.Clave));
            }

            key.SetValue(a.Clave, a.Valor);
        }

        public static int DeshacerTodo()
        {
            using var copia = Registry.CurrentUser.CreateSubKey(Copia);
            int total = 0;

            foreach (string id in copia.GetValueNames())
            {
                string[] partes = id.Split('|');
                using var key = Registry.CurrentUser.CreateSubKey(partes[0]);
                object antes = copia.GetValue(id, null, RegistryValueOptions.DoNotExpandEnvironmentNames)!;

                if (antes is string s && s == "NOEXISTE") key.DeleteValue(partes[1], false);
                else key.SetValue(partes[1], antes, copia.GetValueKind(id));

                copia.DeleteValue(id);
                total++;
            }
            return total;
        }

        // Temporales del usuario con más de 1 día
        public static List<FileInfo> BuscarTemporales()
        {
            var opciones = new EnumerationOptions
            {
                RecurseSubdirectories = true,
                IgnoreInaccessible = true,
                AttributesToSkip = FileAttributes.ReparsePoint
            };
            return new DirectoryInfo(Path.GetTempPath())
                .EnumerateFiles("*", opciones)
                .Where(f => f.LastWriteTime < DateTime.Now.AddDays(-1))
                .ToList();
        }

        public static int Borrar(List<FileInfo> archivos)
        {
            int borrados = 0;
            foreach (var f in archivos)
            {
                try { long n = f.Length; f.Delete(); Extras.BytesLiberados += n; borrados++; }
                catch (IOException) { }               // en uso
                catch (UnauthorizedAccessException) { }
            }
            return borrados;
        }
    }
}
