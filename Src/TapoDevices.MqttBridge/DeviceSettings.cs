namespace TapoDevices.MqttBridge
{
    class DeviceSettings
    {
        public string Id { get; init; } = string.Empty;

        public string Model { get; init; } = string.Empty;

        public string Host { get; init; } = string.Empty;

        public int PollingIntervalSeconds { get; init; } = 60;
    }
}
