using LibreHardwareMonitor.Hardware;

namespace TecnoPCLuisOptimizer.Services
{
    public static class Temperaturas
    {
        private static Computer? pc;
        private static readonly object candado = new();

        // Devuelve null si no hay lectura
        public static (float? cpu, float? gpu) Leer()
        {
            lock (candado)
            {
                if (pc == null)
                {
                    var nuevo = new Computer { IsCpuEnabled = true, IsGpuEnabled = true };
                    nuevo.Open();
                    pc = nuevo;
                }

                float? cpu = null, gpu = null;
                foreach (var h in pc.Hardware)
                {
                    h.Update();
                    var t = h.Sensors
                        .Where(s => s.SensorType == SensorType.Temperature && s.Value > 0)
                        .OrderByDescending(s => s.Name.Contains("Package") || s.Name.Contains("Core"))
                        .FirstOrDefault()?.Value;

                    if (h.HardwareType == HardwareType.Cpu) cpu = t;
                    else gpu ??= t;
                }
                return (cpu, gpu);
            }
        }
    }
}
