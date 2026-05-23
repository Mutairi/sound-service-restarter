using System;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.ServiceProcess;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SoundServiceRestarter
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    internal sealed class MainForm : Form
    {
        private readonly Button restartButton;
        private readonly TextBox logBox;
        private readonly Label headerLabel;

        public MainForm()
        {
            Text = "Restart Sound Services";
            Width = 560;
            Height = 360;
            MinimumSize = new Size(500, 300);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F);

            headerLabel = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Top,
                Height = 48,
                Text = IsAdministrator()
                    ? "Ready to restart Windows sound services."
                    : "Administrator access is required to restart services.",
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 16, 0)
            };

            restartButton = new Button
            {
                Text = "Restart Sound Services",
                Dock = DockStyle.Top,
                Height = 48,
                Margin = new Padding(16),
                UseVisualStyleBackColor = true
            };
            restartButton.Click += async (sender, args) => await RestartServicesAsync();

            logBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 9.5F)
            };

            var content = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 0, 16, 16)
            };
            content.Controls.Add(logBox);

            Controls.Add(content);
            Controls.Add(restartButton);
            Controls.Add(headerLabel);

            Log("This app stops and starts only these services:");
            Log("  - Windows Audio (Audiosrv)");
            Log("  - Windows Audio Endpoint Builder (AudioEndpointBuilder)");
            Log("");
        }

        private async Task RestartServicesAsync()
        {
            restartButton.Enabled = false;
            logBox.Clear();

            try
            {
                Log("Checking services...");
                await Task.Run((Action)RestartAudioServices);
                Log("");
                Log("Done. Sound services restarted successfully.");
                headerLabel.Text = "Sound services restarted successfully.";
            }
            catch (Exception ex)
            {
                Log("");
                Log("Failed: " + ex.Message);
                Log("Trying to leave audio services running...");

                try
                {
                    RecoverAudioServices();
                    Log("Recovery check completed.");
                }
                catch (Exception recoveryEx)
                {
                    Log("Recovery failed: " + recoveryEx.Message);
                }

                headerLabel.Text = "Restart failed. See the log below.";
            }
            finally
            {
                restartButton.Enabled = true;
            }
        }

        private static void RestartAudioServices()
        {
            EnsureServiceExists("Audiosrv");
            EnsureServiceExists("AudioEndpointBuilder");

            StopService("Audiosrv");
            StopService("AudioEndpointBuilder");
            StartService("AudioEndpointBuilder");
            StartService("Audiosrv");
        }

        private static void RecoverAudioServices()
        {
            StartService("AudioEndpointBuilder");
            StartService("Audiosrv");
        }

        private static void EnsureServiceExists(string serviceName)
        {
            if (!ServiceController.GetServices().Any(service => service.ServiceName.Equals(serviceName, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Service not found: " + serviceName);
            }
        }

        private static void StopService(string serviceName)
        {
            using (var service = new ServiceController(serviceName))
            {
                if (service.Status == ServiceControllerStatus.Stopped)
                {
                    return;
                }

                if (service.Status != ServiceControllerStatus.StopPending)
                {
                    service.Stop();
                }

                service.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(30));
            }
        }

        private static void StartService(string serviceName)
        {
            using (var service = new ServiceController(serviceName))
            {
                if (service.Status == ServiceControllerStatus.Running)
                {
                    return;
                }

                if (service.Status != ServiceControllerStatus.StartPending)
                {
                    service.Start();
                }

                service.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(30));
            }
        }

        private void Log(string message)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(Log), message);
                return;
            }

            logBox.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + message + Environment.NewLine);
        }

        private static bool IsAdministrator()
        {
            using (var identity = WindowsIdentity.GetCurrent())
            {
                var principal = new WindowsPrincipal(identity);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
        }
    }
}
