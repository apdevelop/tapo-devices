using System.Text.Json.Serialization;

namespace TapoDevices
{
    public class GetDeviceTime
    {
        public class Params
        {

        }

        public class Result
        {
            /// <summary>
            /// Device time, in Unix seconds.
            /// </summary>
            [JsonPropertyName("timestamp")]
            public long Timestamp { get; init; }

            /// <summary>
            /// Offset from UTC, in minutes.
            /// </summary>
            [JsonPropertyName("time_diff")]
            public int TimeDiff { get; init; }

            /// <summary>
            /// Timezone name.
            /// </summary>
            [JsonPropertyName("region")]
            public string Region { get; init; } = null!;
        }

        internal static TapoRequest<Params> CreateRequest() =>
            Utils.CreateTapoRequest<Params>("get_device_time", null);
    }
}
