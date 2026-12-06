namespace TapoDevices.MqttBridge
{
    class MqttSettings
    {
        public string Host { get; init; } = "localhost";

        public int Port { get; init; } = 1883;

        public string ClientId { get; init; } = "tapo-devices-mqtt-bridge";

        public int KeepAliveSeconds { get; init; } = 60;

        public int ReconnectIntervalSeconds { get; init; } = 15;

        public string BaseTopic { get; init; } = "tapo2mqtt";
    }
}
