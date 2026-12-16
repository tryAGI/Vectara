
#nullable enable

namespace Vectara
{
    /// <summary>
    /// How the simulation arrived at an input.<br/>
    /// - `start`: the scenario's `first_input_name`.<br/>
    /// - `deterministic`: a rule on the previous input's `next` matched without an LLM call, either a `deterministic` condition or the catch-all.<br/>
    /// - `semantic`: the simulator selected a statement offered by the previous input's `next`.
    /// </summary>
    public enum SimulationPathVia
    {
        /// <summary>
        /// a rule on the previous input's `next` matched without an LLM call, either a `deterministic` condition or the catch-all.
        /// </summary>
        Deterministic,
        /// <summary>
        /// the simulator selected a statement offered by the previous input's `next`.
        /// </summary>
        Semantic,
        /// <summary>
        /// the scenario's `first_input_name`.
        /// </summary>
        Start,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SimulationPathViaExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SimulationPathVia value)
        {
            return value switch
            {
                SimulationPathVia.Deterministic => "deterministic",
                SimulationPathVia.Semantic => "semantic",
                SimulationPathVia.Start => "start",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SimulationPathVia? ToEnum(string value)
        {
            return value switch
            {
                "deterministic" => SimulationPathVia.Deterministic,
                "semantic" => SimulationPathVia.Semantic,
                "start" => SimulationPathVia.Start,
                _ => null,
            };
        }
    }
}