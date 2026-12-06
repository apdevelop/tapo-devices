using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace TapoDevices.MqttBridge
{
    static class Program
    {
        static async Task Main(string[] args)
        {
            using var cts = new CancellationTokenSource();

            // TODO: Use Microsoft.Extensions.Hosting
            if (Environment.UserInteractive)
            {
                Console.CancelKeyPress += (object s, ConsoleCancelEventArgs e) =>
                {
                    e.Cancel = true;
                    cts.Cancel();
                };
            }
            else
            {
                AppDomain.CurrentDomain.ProcessExit += (sender, e) =>
                {
                    cts.Cancel();
                };
            }

            try
            {
                var settingsFile = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "appsettings.json"));
                var settings = JsonSerializer.Deserialize<AppSettings>(settingsFile);
                using var mqttBridge = new TapoToMqttBridge(
                    args[0], // Tapo account credentials (email and password) from command line arguments
                    args[1],
                    settings.Devices,
                    settings.Mqtt);

                await mqttBridge.RunAsync(cts.Token);

                while (!cts.Token.IsCancellationRequested)
                {
                    await Task.Delay(TimeSpan.FromSeconds(15), cts.Token);
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Execution cancelled");
            }
            finally
            {
                Console.WriteLine("Exiting");
            }
        }
    }
}
