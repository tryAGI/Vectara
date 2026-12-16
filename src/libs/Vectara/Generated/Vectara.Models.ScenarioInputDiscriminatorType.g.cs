
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public enum ScenarioInputDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Exact,
        /// <summary>
        ///
        /// </summary>
        Simulated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ScenarioInputDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ScenarioInputDiscriminatorType value)
        {
            return value switch
            {
                ScenarioInputDiscriminatorType.Exact => "exact",
                ScenarioInputDiscriminatorType.Simulated => "simulated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ScenarioInputDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "exact" => ScenarioInputDiscriminatorType.Exact,
                "simulated" => ScenarioInputDiscriminatorType.Simulated,
                _ => null,
            };
        }
    }
}