using System.Text.Json.Serialization;

namespace TapoDevices
{
    class LoginDevice
    {
        public class Params
        {
            [JsonPropertyName("username")]
            public string Username { get; init; } = null!;

            [JsonPropertyName("password")]
            public string Password { get; init; } = null!;
        }

        public class Result
        {
            [JsonPropertyName("token")]
            public string Token { get; init; } = null!;
        }

        internal static TapoRequest<Params> CreateRequest(Params parameters) =>
            Utils.CreateTapoRequest("login_device", parameters);
    }
}
