using System;
using System.Text.Json.Serialization;

namespace TapoDevices
{
    public class GetEnergyUsage
    {
        public const string Method = "get_energy_usage";

        public class Params
        {

        }

        public class Result
        {

        }

        public class ResultPlug : Result
        {
            /// <summary>
            /// Current day runtime, in minutes.
            /// </summary>
            [JsonPropertyName("today_runtime")]
            public int TodayRuntimeMinutes { get; init; }

            /// <summary>
            /// Current day runtime.
            /// </summary>
            [JsonIgnore]
            public TimeSpan TodayRuntime => TimeSpan.FromMinutes(TodayRuntimeMinutes);

            /// <summary>
            /// Current month runtime, in minutes.
            /// </summary>
            [JsonPropertyName("month_runtime")]
            public int MonthRuntimeMinutes { get; init; }

            /// <summary>
            /// Current month runtime.
            /// </summary>
            [JsonIgnore]
            public TimeSpan MonthRuntime => TimeSpan.FromMinutes(MonthRuntimeMinutes);

            /// <summary>
            /// Current day energy, Wh.
            /// </summary>
            [JsonPropertyName("today_energy")]
            public int TodayEnergy { get; init; }

            /// <summary>
            /// Current day energy, kWh.
            /// </summary>
            [JsonIgnore]
            public double TodayEnergykWh => TodayEnergy / 1000.0;

            /// <summary>
            /// Current month energy, Wh.
            /// </summary>
            [JsonPropertyName("month_energy")]
            public int MonthEnergy { get; init; }

            /// <summary>
            /// Current month energy, kWh.
            /// </summary>
            [JsonIgnore]
            public double MonthEnergykWh => MonthEnergy / 1000.0;

            /// <summary>
            /// Current power, mW.
            /// </summary>
            [JsonPropertyName("current_power")]
            public int CurrentPowerMilliwatts { get; init; }

            /// <summary>
            /// Current power, W.
            /// </summary>
            [JsonIgnore]
            public double CurrentPowerWatts => CurrentPowerMilliwatts / 1000.0;
        }

        internal static TapoRequest<Params> CreateRequest() =>
            Utils.CreateTapoRequest<Params>(Method, null);
    }
}
