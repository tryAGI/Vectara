
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public enum ScenarioSelectionDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Keys,
        /// <summary>
        ///
        /// </summary>
        Metadata,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ScenarioSelectionDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ScenarioSelectionDiscriminatorType value)
        {
            return value switch
            {
                ScenarioSelectionDiscriminatorType.Keys => "keys",
                ScenarioSelectionDiscriminatorType.Metadata => "metadata",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ScenarioSelectionDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "keys" => ScenarioSelectionDiscriminatorType.Keys,
                "metadata" => ScenarioSelectionDiscriminatorType.Metadata,
                _ => null,
            };
        }
    }
}