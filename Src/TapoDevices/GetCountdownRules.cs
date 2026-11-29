using System.Text.Json.Serialization;

namespace TapoDevices
{
    public class GetCountdownRules
    {
        public class Params
        {

        }

        public class ResultStates
        {
            [JsonPropertyName("on")]
            public bool On { get; init; }
        }

        public class Result
        {
            [JsonPropertyName("enable")]
            public bool Enable { get; init; }

            [JsonPropertyName("countdown_rule_max_count")]
            public int RulesMaxCount { get; init; }

            [JsonPropertyName("rule_list")]
            public ResultRule[] Rules { get; init; } = [];
        }

        public class ResultRule
        {
            [JsonPropertyName("enable")]
            public bool Enable { get; init; }

            [JsonPropertyName("id")]
            public string Id { get; init; } = null!;

            /// <summary>
            /// Initially set delay before changing state, in seconds.
            /// </summary>
            [JsonPropertyName("delay")]
            public int Delay { get; init; }

            /// <summary>
            /// Currently remaining time before changing state, in seconds.
            /// </summary>
            [JsonPropertyName("remain")]
            public int Remain { get; init; }

            [JsonPropertyName("desired_states")]
            public ResultStates DesiredStates { get; init; } = null!;
        }

        internal static TapoRequest<Params> CreateRequest() =>
            Utils.CreateTapoRequest<Params>("get_countdown_rules", null);
    }
}
