using System.Text.Json.Serialization;

namespace TapoDevices
{
    public class TapoRequest<TParams>
        where TParams : class
    {
        [JsonPropertyName("method")]
        public string Method { get; init; } = null!;

        [JsonPropertyName("params")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public TParams? Parameters { get; init; }

        [JsonPropertyName("requestTimeMils")]
        public long RequestTimeMilliseconds { get; init; }
    }
}
