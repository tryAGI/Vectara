
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public enum EvaluatorDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Agent,
        /// <summary>
        ///
        /// </summary>
        Userfn,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EvaluatorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluatorDiscriminatorType value)
        {
            return value switch
            {
                EvaluatorDiscriminatorType.Agent => "agent",
                EvaluatorDiscriminatorType.Userfn => "userfn",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluatorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "agent" => EvaluatorDiscriminatorType.Agent,
                "userfn" => EvaluatorDiscriminatorType.Userfn,
                _ => null,
            };
        }
    }
}