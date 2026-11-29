using System.Text.Json.Serialization;

namespace TapoDevices
{
    class TapoResponse<TResult>
    {
        [JsonPropertyName("error_code")]
        public int ErrorCode { get; init; }

        [JsonPropertyName("result")]
        public TResult Result { get; init; } = default!;
    }
}
