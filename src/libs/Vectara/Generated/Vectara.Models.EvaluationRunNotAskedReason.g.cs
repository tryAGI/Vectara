
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Why it was skipped.<br/>
    /// - `missing_expected`: the answer key is missing a field of its `expected_fields`, and either the run sets `skip_missing_expected` or the scenario was edited after the run started to drop the field.<br/>
    /// - `no_answer_key`: no simulation produced the session, so it has no answer key, and the criterion lists `expected_fields`.<br/>
    /// New values may be added in later versions; clients must treat an unrecognized value as opaque.
    /// </summary>
    public enum EvaluationRunNotAskedReason
    {
        /// <summary>
        /// the answer key is missing a field of its `expected_fields`, and either the run sets `skip_missing_expected` or the scenario was edited after the run started to drop the field.
        /// </summary>
        MissingExpected,
        /// <summary>
        /// no simulation produced the session, so it has no answer key, and the criterion lists `expected_fields`.
        /// </summary>
        NoAnswerKey,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EvaluationRunNotAskedReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EvaluationRunNotAskedReason value)
        {
            return value switch
            {
                EvaluationRunNotAskedReason.MissingExpected => "missing_expected",
                EvaluationRunNotAskedReason.NoAnswerKey => "no_answer_key",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EvaluationRunNotAskedReason? ToEnum(string value)
        {
            return value switch
            {
                "missing_expected" => EvaluationRunNotAskedReason.MissingExpected,
                "no_answer_key" => EvaluationRunNotAskedReason.NoAnswerKey,
                _ => null,
            };
        }
    }
}