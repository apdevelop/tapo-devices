using System.Text.Json.Serialization;

namespace TapoDevices
{
    public class GetLedInfo
    {
        public class Params
        {

        }

        public class Result
        {

        }

        public class ResultPlug : Result
        {
            /// <summary>
            /// Current status of LED (on/off).
            /// </summary>
            [JsonPropertyName("led_status")]
            public bool LedStatus { get; init; }

            /// <summary>
            /// LED rule ("always", "never", "night_mode").
            /// </summary>
            [JsonPropertyName("led_rule")]
            public string LedRule { get; init; } = null!;

            [JsonPropertyName("night_mode")]
            public NightMode NightMode { get; init; } = null!;
        }

        public class NightMode
        {
            /// <summary>
            /// Night mode type ("sunrise_sunset", "custom").
            /// </summary>
            [JsonPropertyName("night_mode_type")]
            public string NightModeType { get; init; } = null!;

            /// <summary>
            /// Start time, in minutes from day start.
            /// </summary>
            [JsonPropertyName("start_time")]
            public int StartTime { get; init; }

            /// <summary>
            /// End time, in minutes from day start.
            /// </summary>
            [JsonPropertyName("end_time")]
            public int EndTime { get; init; }

            [JsonPropertyName("sunrise_offset")]
            public int SunriseOffset { get; init; }

            [JsonPropertyName("sunset_offset")]
            public int SunsetOffset { get; init; }
        }

        internal static TapoRequest<Params> CreateRequest() =>
            Utils.CreateTapoRequest<Params>("get_led_info", null);
    }
}
