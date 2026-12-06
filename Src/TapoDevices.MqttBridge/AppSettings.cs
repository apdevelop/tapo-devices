namespace TapoDevices.MqttBridge
{
    class AppSettings
    {
        public MqttSettings Mqtt { get; init; } = new();

        public DeviceSettings[] Devices { get; init; } = [];
    }
}
