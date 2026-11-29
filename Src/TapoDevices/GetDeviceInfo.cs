using System;
using System.Text;
using System.Text.Json.Serialization;

namespace TapoDevices
{
    public class GetDeviceInfo
    {
        public const string Method = "get_device_info";

        public class Params
        {

        }

        public class Result
        {
            [JsonPropertyName("device_id")]
            public string DeviceId { get; init; } = null!;

            [JsonPropertyName("fw_ver")]
            public string FirmwareVersion { get; init; } = null!;

            [JsonPropertyName("hw_ver")]
            public string HardwareVersion { get; init; } = null!;

            [JsonPropertyName("type")]
            public string Type { get; init; } = null!;

            [JsonPropertyName("model")]
            public string Model { get; init; } = null!;

            [JsonPropertyName("mac")]
            public string MacAddress { get; init; } = null!;

            [JsonPropertyName("hw_id")]
            public string HardwareId { get; init; } = null!;

            [JsonPropertyName("fw_id")]
            public string FirmwareId { get; init; } = null!;

            [JsonPropertyName("oem_id")]
            public string OemId { get; init; } = null!;

            [JsonPropertyName("overheated")]
            public bool Overheated { get; init; }

            [JsonPropertyName("ip")]
            public string IPAddress { get; init; } = null!;

            [JsonPropertyName("time_diff")]
            public int TimeDifference { get; init; }

            [JsonPropertyName("ssid")]
            public string SSIDEncoded { get; init; } = null!;

            [JsonIgnore]
            public string SSID => Encoding.UTF8.GetString(Convert.FromBase64String(SSIDEncoded));

            [JsonPropertyName("rssi")]
            public int Rssi { get; init; }

            [JsonPropertyName("signal_level")]
            public int SignalLevel { get; init; }

            [JsonPropertyName("latitude")]
            public double Latitude { get; init; }

            [JsonPropertyName("longitude")]
            public double Longitude { get; init; }

            [JsonPropertyName("lang")]
            public string Language { get; init; } = null!;

            [JsonPropertyName("avatar")]
            public string Avatar { get; init; } = null!;

            [JsonPropertyName("region")]
            public string Region { get; init; } = null!;

            [JsonPropertyName("specs")]
            public string Specs { get; init; } = null!;

            [JsonPropertyName("nickname")]
            public string NicknameEncoded { get; init; } = null!;

            [JsonIgnore]
            public string Nickname => Encoding.UTF8.GetString(Convert.FromBase64String(NicknameEncoded));

            [JsonPropertyName("has_set_location_info")]
            public bool HasSetLocationInfo { get; init; }

            [JsonPropertyName("device_on")]
            public bool DeviceOn { get; init; }

            [JsonPropertyName("on_time")]
            public uint OnTimeSeconds { get; init; }

            [JsonIgnore]
            public TimeSpan OnTime => TimeSpan.FromSeconds(OnTimeSeconds);
        }

        public class ResultBulb : Result
        {
            [JsonPropertyName("brightness")]
            public int Brightness { get; init; }

            [JsonPropertyName("hue")]
            public int Hue { get; init; }

            [JsonPropertyName("saturation")]
            public int Saturation { get; init; }

            [JsonPropertyName("color_temp")]
            public int ColorTemperature { get; init; }

            [JsonPropertyName("color_temp_range")]
            public int[] ColorTemperatureRange { get; init; } = [];
        }

        internal static TapoRequest<Params> CreateRequest() =>
            Utils.CreateTapoRequest<Params>(Method, null);
    }
}
