using System.Text.Json.Serialization;

namespace TapoDevices
{
    class SecurePassthrough
    {
        public class Params
        {
            [JsonPropertyName("request")]
            public string Request { get; init; } = null!;
        }

        public class Result
        {
            [JsonPropertyName("response")]
            public string Response { get; init; } = null!;
        }

        internal static TapoRequest<Params> CreateRequest(Params parameters) =>
            Utils.CreateTapoRequest("securePassthrough", parameters);
    }
}
