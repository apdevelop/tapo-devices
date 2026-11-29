using System;
using System.Threading.Tasks;

namespace TapoDevices.DemoApp
{
    static class Program
    {
        static async Task Main(string[] args)
        {
            // Tapo account credentials (email and password) from command line arguments
            var factory = new TapoDeviceFactory(args[0], args[1]);

            var plug = factory.CreatePlug("192.168.1.234", TimeSpan.FromSeconds(3));
            var bulb = factory.CreateBulb("192.168.1.75");

            // 1. Simple control of devices
            await ControlPlug(plug);
            await ControlBulb(bulb);

            Console.ReadKey();
        }

        private static async Task ControlPlug(TapoPlug plug)
        {
            await plug.ConnectAsync();

            var plugInfo = await plug.GetInfoAsync();
            Console.WriteLine($"{plugInfo.Type}  {plugInfo.Model} [{plugInfo.Avatar}] '{plugInfo.Nickname}'");
            Console.WriteLine($"HW={plugInfo.HardwareVersion}  FW={plugInfo.FirmwareVersion}");
            Console.WriteLine($"IP={plugInfo.IPAddress}  MAC={plugInfo.MacAddress}  SSID ='{plugInfo.SSID}'  RSSI={plugInfo.Rssi}");
            Console.WriteLine($"Power ON={plugInfo.DeviceOn}    ON time={plugInfo.OnTime}");

            var deviceTime = await plug.GetDeviceTimeAsync();
            Console.WriteLine($"Time={DateTimeOffset.FromUnixTimeSeconds(deviceTime.Timestamp).LocalDateTime} UTC{(deviceTime.TimeDiff >= 0 ? "+" : "")}{deviceTime.TimeDiff / 60} '{deviceTime.Region}'");

            var ledInfo = await plug.GetLedInfoAsync();
            Console.WriteLine($"LED={ledInfo.LedStatus} RULE='{ledInfo.LedRule}'");

            var usage = await plug.GetDeviceUsageAsync();
            Console.WriteLine($"Usage={usage.TimeUsage.Today}/{usage.TimeUsage.Past7}/{usage.TimeUsage.Past30}");

            await plug.TurnOnAsync(); // TODO: P300 support with child devices

            if (plugInfo.Model == "P110") // P100 and P300 does not support Energy Usage
            {
                var energyMeterData = await plug.GetEnergyMeterDataAsync(); // Can be not supported in particular versions
                Console.WriteLine($"Voltage={energyMeterData.VoltageVolts:0.0} V  Current={energyMeterData.CurrentAmperes:0.000} A  Power={energyMeterData.PowerWatts:0.0} W  Energy={energyMeterData.EnergyWattsHours:0.0} Wh");

                var plugEnergy = await plug.GetEnergyUsageAsync(); // TODO: feature support checking inside TapoPlug class
                Console.WriteLine($"Power={plugEnergy.CurrentPowerWatts:0.0} W");
                Console.WriteLine($" Today: {plugEnergy.TodayEnergykWh:0.000} kWh  {plugEnergy.TodayRuntime.TotalHours:0.0} h");
                Console.WriteLine($" Month: {plugEnergy.MonthEnergykWh:0.000} kWh  {plugEnergy.MonthRuntime.TotalHours:0.0} h");
            }

            await plug.TurnOffAsync();
            await plug.TurnOnWithDelayAsync(TimeSpan.FromSeconds(5)); // TODO: ! P300 needs child control
            await Task.Delay(TimeSpan.FromSeconds(2));
            var rules = await plug.GetCountdownRulesAsync();
            if (rules.Rules.Length > 0)
            {
                Console.WriteLine($"Rule: '{rules.Rules[0].Id}' remain: {rules.Rules[0].Remain} s");
            }

            await Task.Delay(TimeSpan.FromSeconds(6));
            await plug.TurnOffWithDelayAsync(TimeSpan.FromSeconds(2));
            await Task.Delay(TimeSpan.FromSeconds(3));
        }

        private static async Task ControlBulb(TapoBulb bulb)
        {
            await bulb.ConnectAsync();

            // Read and display device information
            var info = await bulb.GetInfoAsync();
            Console.WriteLine($"{info.Type}  {info.Model}  '{info.Nickname}'");
            Console.WriteLine($"HW={info.HardwareVersion}  FW={info.FirmwareVersion}");
            Console.WriteLine($"IP={info.IPAddress}  MAC={info.MacAddress}  SSID ='{info.SSID}'  RSSI={info.Rssi}");
            Console.WriteLine($"Brightness={info.Brightness}  Color={info.ColorTemperature}" + (info.ColorTemperatureRange.Length == 2 ? $"  Color range={info.ColorTemperatureRange[0]}..{info.ColorTemperatureRange[1]}" : string.Empty));

            var deviceTime = await bulb.GetDeviceTimeAsync();
            Console.WriteLine($"Time={DateTimeOffset.FromUnixTimeSeconds(deviceTime.Timestamp).LocalDateTime} UTC{(deviceTime.TimeDiff >= 0 ? "+" : string.Empty)}{deviceTime.TimeDiff / 60} '{deviceTime.Region}'");

            var usage = await bulb.GetDeviceUsageAsync();
            Console.WriteLine($"Usage={usage.TimeUsage.Today}/{usage.TimeUsage.Past7}/{usage.TimeUsage.Past30}");

            // Controling the device - turn it on, set parameters and then turn off
            await bulb.TurnOnAsync();
            await bulb.SetColorTemperatureAsync(2700);
            await Task.Delay(TimeSpan.FromSeconds(2));
            await bulb.SetBrightnessAsync(50);
            await Task.Delay(TimeSpan.FromSeconds(2));
            await bulb.SetColorAsync(270, 50);
            await Task.Delay(TimeSpan.FromSeconds(2));

            await bulb.SetParametersAsync(
                new SetDeviceInfo.ParamsBulb
                {
                    Brightness = 5,
                    Hue = 120,
                    Saturation = 100,
                    ColorTemperature = 0, // To apply hue and saturation
                });

            await bulb.TurnOffAsync();
        }
    }
}
