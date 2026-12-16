
#nullable enable

namespace Vectara
{
    /// <summary>
    /// How a simulation stands.<br/>
    /// - `pending`: the simulation is accepted and has not opened its two sessions yet.<br/>
    /// - `running`: the simulation is driving its sessions.<br/>
    /// - `completed`: the graph reached a stop.<br/>
    /// - `cancelled`: the simulation was cancelled before it reached one.<br/>
    /// - `failed`: the simulation stopped without reaching a stop. `end_reason` names why.
    /// </summary>
    public enum SimulationStatus
    {
        /// <summary>
        /// the simulation was cancelled before it reached one.
        /// </summary>
        Cancelled,
        /// <summary>
        /// the graph reached a stop.
        /// </summary>
        Completed,
        /// <summary>
        /// the simulation stopped without reaching a stop. `end_reason` names why.
        /// </summary>
        Failed,
        /// <summary>
        /// the simulation is accepted and has not opened its two sessions yet.
        /// </summary>
        Pending,
        /// <summary>
        /// the simulation is driving its sessions.
        /// </summary>
        Running,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SimulationStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SimulationStatus value)
        {
            return value switch
            {
                SimulationStatus.Cancelled => "cancelled",
                SimulationStatus.Completed => "completed",
                SimulationStatus.Failed => "failed",
                SimulationStatus.Pending => "pending",
                SimulationStatus.Running => "running",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SimulationStatus? ToEnum(string value)
        {
            return value switch
            {
                "cancelled" => SimulationStatus.Cancelled,
                "completed" => SimulationStatus.Completed,
                "failed" => SimulationStatus.Failed,
                "pending" => SimulationStatus.Pending,
                "running" => SimulationStatus.Running,
                _ => null,
            };
        }
    }
}