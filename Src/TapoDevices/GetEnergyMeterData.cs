using System.Text.Json.Serialization;

namespace TapoDevices
{
    public class GetEnergyMeterData
    {
        public const string Method = "get_emeter_data";

        public class Params
        {

        }

        public class Result
        {

        }

        public class ResultPlug : Result
        {
            /// <summary>
            /// Current, mA.
            /// </summary>
            [JsonPropertyName("current_ma")]
            public int CurrentMilliamperes { get; init; }

            /// <summary>
            /// Current, A.
            /// </summary>
            [JsonIgnore]
            public double CurrentAmperes => CurrentMilliamperes / 1000.0;

            /// <summary>
            /// Voltage, mV.
            /// </summary>
            [JsonPropertyName("voltage_mv")]
            public int VoltageMillivolts { get; init; }

            /// <summary>
            /// Voltage, V.
            /// </summary>
            [JsonIgnore]
            public double VoltageVolts => VoltageMillivolts / 1000.0;

            /// <summary>
            /// Power, mW.
            /// </summary>
            [JsonPropertyName("power_mw")]
            public int PowerMilliwatts { get; init; }

            /// <summary>
            /// Power, W.
            /// </summary>
            [JsonIgnore]
            public double PowerWatts => PowerMilliwatts / 1000.0;

            /// <summary>
            /// Energy, Wh.
            /// </summary>
            [JsonPropertyName("energy_wh")]
            public int EnergyWattsHours { get; init; }
        }

        internal static TapoRequest<Params> CreateRequest() =>
            Utils.CreateTapoRequest<Params>(Method, null);
    }
}
