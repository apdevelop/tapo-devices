using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using MQTTnet;

namespace TapoDevices.MqttBridge
{
    /// <summary>
    /// Tapo devices to MQTT bridge, establishing connection between Tapo devices and MQTT broker.
    /// </summary>
    /// <remarks>
    /// MQTT messages has same JSON payload from Tapo device RPC call response.
    /// </remarks>
    class TapoToMqttBridge : IDisposable
    {
        private readonly TapoDeviceFactory tapoDeviceFactory;

        private readonly DeviceSettings[] devices;

        private readonly MqttSettings mqttSettings;

        private readonly IMqttClient mqttClient;

        public TapoToMqttBridge(
            string username,
            string password,
            IList<DeviceSettings> devices,
            MqttSettings mqttSettings)
        {
            tapoDeviceFactory = new TapoDeviceFactory(username, password);
            this.devices = devices.ToArray();
            this.mqttSettings = mqttSettings;
            mqttClient = new MqttClientFactory().CreateMqttClient();
        }

        /// <summary>
        /// Start MQTT client and device polling loops.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task RunAsync(CancellationToken cancellationToken)
        {
            await RunMqttClientAsync(cancellationToken);
            foreach (var deviceSettings in devices)
            {
                _ = RunDevicePollingLoopAsync(deviceSettings, cancellationToken);
            }
        }

        public async Task StopAsync()
        {
            await mqttClient.DisconnectAsync();
        }

        private async Task RunMqttClientAsync(CancellationToken cancellationToken)
        {
            var mqttClientOptions = new MqttClientOptionsBuilder()
                .WithTcpServer(mqttSettings.Host, mqttSettings.Port)
                .WithClientId(mqttSettings.ClientId)
                .WithKeepAlivePeriod(TimeSpan.FromSeconds(mqttSettings.KeepAliveSeconds))
                .WithCleanSession(true)
                .Build();

            mqttClient.DisconnectedAsync += async (e) =>
            {
                // TODO: Proper way of reconnecting
                await Task.Delay(TimeSpan.FromSeconds(mqttSettings.ReconnectIntervalSeconds));
                await mqttClient.ConnectAsync(mqttClientOptions);
            };

            await mqttClient.ConnectAsync(mqttClientOptions, cancellationToken);
        }

        private async Task RunDevicePollingLoopAsync(DeviceSettings deviceSettings, CancellationToken cancellationToken)
        {
            TapoDevice deviceConnection;
            if (deviceSettings.Model == "P110") // TODO: Support of other device types and use string consts for model identifiers
            {
                deviceConnection = tapoDeviceFactory.CreatePlug(deviceSettings.Host);
            }
            else
            {
                return;
            }

            // Reconnecting loop
            while (!cancellationToken.IsCancellationRequested)
            {
                await deviceConnection.ConnectAsync(); // TODO: Errors processing and logging

                // Initial read of device information
                var initialDeviceInfo = await deviceConnection.GetInfoAsync();
                var deviceId = string.IsNullOrEmpty(deviceSettings.Id) ? initialDeviceInfo.DeviceId : deviceSettings.Id;
                var topic = $"{mqttSettings.BaseTopic}/{deviceId}";

                // Polling loop
                while (!cancellationToken.IsCancellationRequested)
                {
                    try
                    {
                        // Regular polling device information to update dynamic state fields
                        var deviceInfo = await deviceConnection.GetInfoAsync();
                        var messageDeviceInfo = new MqttApplicationMessageBuilder()
                            .WithTopic(topic)
                            .WithPayload(JsonSerializer.Serialize(deviceInfo))
                            .WithQualityOfServiceLevel(MQTTnet.Protocol.MqttQualityOfServiceLevel.ExactlyOnce) // TODO: MQTT option (global or device level)
                            .WithRetainFlag(true) // TODO: MQTT option (global or device level)
                            .Build();

                        await mqttClient.PublishAsync(messageDeviceInfo, cancellationToken);

                        // Special polling depends on device model
                        if (deviceConnection is TapoPlug tapoPlug)
                        {
                            var energyMeterData = await tapoPlug.GetEnergyMeterDataAsync(); // TODO: Feature support checking inside TapoPlug class
                            var messageEnergyMeterData = new MqttApplicationMessageBuilder()
                                .WithTopic(topic)
                                .WithPayload(JsonSerializer.Serialize(energyMeterData))
                                .WithQualityOfServiceLevel(MQTTnet.Protocol.MqttQualityOfServiceLevel.AtMostOnce)
                                .WithRetainFlag(false)
                                .Build();

                            await mqttClient.PublishAsync(messageEnergyMeterData, cancellationToken);
                        }
                    }
                    catch (System.Net.Http.HttpRequestException ex)
                    {
                        // Catch 403s and re-authenticate
                        if (ex.StatusCode == System.Net.HttpStatusCode.Forbidden)
                        {
                            await deviceConnection.ConnectAsync();
                            continue;
                        }
                    }

                    await Task.Delay(TimeSpan.FromSeconds(deviceSettings.PollingIntervalSeconds), cancellationToken);
                }

                await Task.Delay(TimeSpan.FromSeconds(15), cancellationToken);
            }
        }

        public void Dispose()
        {
            mqttClient.Dispose(); // TODO: Proper implementation
        }
    }
}
