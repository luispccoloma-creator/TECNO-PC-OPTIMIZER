using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace TecnoPCLuisOptimizer.Views
{
    public class VentanaBackup : Window
    {
        public VentanaBackup()
        {
            Title = "Backup";
            Width = 380;
            SizeToContent = SizeToContent.Height;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = new SolidColorBrush(Color.FromRgb(15, 23, 42));

            var panel = new StackPanel { Margin = new Thickness(20) };
            panel.Children.Add(new TextBlock { Text = "Puntos de restauración", FontSize = 20, Foreground = Brushes.DeepSkyBlue });

            // Activa la protección de C: y crea el punto
            Agregar(panel, "🛡 Crear punto de restauración", "#2E7D32", () => PowerShell(
                "Enable-ComputerRestore -Drive $env:SystemDrive; " +
                "Checkpoint-Computer -Description 'Tecno PC Luis' -RestorePointType MODIFY_SETTINGS; " +
                "Get-ComputerRestorePoint | Format-Table SequenceNumber, Description"));
            Agregar(panel, "📋 Ver puntos creados", "#1565C0", () => PowerShell(
                "Get-ComputerRestorePoint | Format-Table SequenceNumber, Description"));
            Agregar(panel, "↩ Restaurar el sistema", "#B45309", () => Abrir("rstrui.exe", "", ""));
            Agregar(panel, "⚙ Copia de seguridad de Windows", "#455A64", () => Abrir("ms-settings:backup", "", ""));
            Content = panel;
        }

        private static void PowerShell(string comando) =>
            Abrir("powershell.exe", $"-NoProfile -NoExit -Command \"{comando}\"", "runas");

        private static void Abrir(string archivo, string argumentos, string verbo) =>
            Process.Start(new ProcessStartInfo(archivo, argumentos) { UseShellExecute = true, Verb = verbo });

        private static void Agregar(Panel panel, string texto, string color, Action accion)
        {
            var b = new Button
            {
                Content = texto, Height = 34, Margin = new Thickness(0, 10, 0, 0),
                Foreground = Brushes.White,
                Background = (SolidColorBrush)new BrushConverter().ConvertFromString(color)!
            };
            b.Click += (s, e) =>
            {
                try { accion(); }
                catch (Exception ex) { MessageBox.Show("No se pudo abrir: " + ex.Message); }
            };
            panel.Children.Add(b);
        }
    }
}
