
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public enum ScenarioNextDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Goto,
        /// <summary>
        ///
        /// </summary>
        Stop,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ScenarioNextDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ScenarioNextDiscriminatorType value)
        {
            return value switch
            {
                ScenarioNextDiscriminatorType.Goto => "goto",
                ScenarioNextDiscriminatorType.Stop => "stop",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ScenarioNextDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "goto" => ScenarioNextDiscriminatorType.Goto,
                "stop" => ScenarioNextDiscriminatorType.Stop,
                _ => null,
            };
        }
    }
}