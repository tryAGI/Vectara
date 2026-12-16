
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public enum ScenarioConditionDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Deterministic,
        /// <summary>
        ///
        /// </summary>
        Semantic,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ScenarioConditionDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ScenarioConditionDiscriminatorType value)
        {
            return value switch
            {
                ScenarioConditionDiscriminatorType.Deterministic => "deterministic",
                ScenarioConditionDiscriminatorType.Semantic => "semantic",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ScenarioConditionDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "deterministic" => ScenarioConditionDiscriminatorType.Deterministic,
                "semantic" => ScenarioConditionDiscriminatorType.Semantic,
                _ => null,
            };
        }
    }
}