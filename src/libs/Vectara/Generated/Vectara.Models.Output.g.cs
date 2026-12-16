#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// The shape of a criterion's answer. `binary` answers with a boolean. `number` answers with a number. `labels` answers with an array of label names. Each shape may carry one pass rule: `pass_if` on `binary`, `pass_range` on `number`, `pass_when` on `labels`. With a pass rule, each `ok` result carries `passed`. Without one, the criterion is a measurement: the answer is recorded, and `passed` is absent. New variants may be added in later versions; clients must treat an unrecognized variant as opaque.
    /// </summary>
    public readonly partial struct Output : global::System.IEquatable<Output>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Vectara.OutputDiscriminatorType? Type { get; }

        /// <summary>
        /// A yes or no answer. The value is a JSON boolean. With `pass_if`, `passed` is true when the value equals `pass_if`. Without `pass_if`, `passed` is absent.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.BinaryOutput? Binary { get; init; }
#else
        public global::Vectara.BinaryOutput? Binary { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Binary))]
#endif
        public bool IsBinary => Binary != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBinary(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.BinaryOutput? value)
        {
            value = Binary;
            return IsBinary;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.BinaryOutput PickBinary() => Binary is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Binary' but the value was {ToString()}.");

        /// <summary>
        /// A numeric answer. The value is a JSON number. With `integer` true, the value must be a whole number. With `min` or `max`, the value must lie inside the bounds; a value outside them is rejected. An integer output with both bounds is a scale. A scale spans at most 100 levels; an integer output whose bounds are further apart is rejected. A scale may describe its levels through `anchors`. With `pass_range`, `passed` is true when the value lies inside it. Without `pass_range`, `passed` is absent.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.NumberOutput? Number { get; init; }
#else
        public global::Vectara.NumberOutput? Number { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Number))]
#endif
        public bool IsNumber => Number != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickNumber(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.NumberOutput? value)
        {
            value = Number;
            return IsNumber;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.NumberOutput PickNumber() => Number is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Number' but the value was {ToString()}.");

        /// <summary>
        /// A classification. The value is an array of label names, also when one label is selected. Each label appears once. The array holds between `min_selected` and `max_selected` labels; exactly one when both are omitted. With `labels`, the vocabulary is closed: every selected label must be a declared one, and it is used as written. Without `labels`, the vocabulary is open: the judge coins labels, and each is normalized to `^[a-z][a-z0-9_]*$` and at most 64 characters. With `pass_when`, `passed` is derived from the selected labels. Without `pass_when`, `passed` is absent.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.LabelsOutput? Labels { get; init; }
#else
        public global::Vectara.LabelsOutput? Labels { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Labels))]
#endif
        public bool IsLabels => Labels != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickLabels(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.LabelsOutput? value)
        {
            value = Labels;
            return IsLabels;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.LabelsOutput PickLabels() => Labels is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Labels' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Output(global::Vectara.BinaryOutput value) => new Output((global::Vectara.BinaryOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.BinaryOutput?(Output @this) => @this.Binary;

        /// <summary>
        ///
        /// </summary>
        public Output(global::Vectara.BinaryOutput? value)
        {
            Binary = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Output FromBinary(global::Vectara.BinaryOutput? value) => new Output(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Output(global::Vectara.NumberOutput value) => new Output((global::Vectara.NumberOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.NumberOutput?(Output @this) => @this.Number;

        /// <summary>
        ///
        /// </summary>
        public Output(global::Vectara.NumberOutput? value)
        {
            Number = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Output FromNumber(global::Vectara.NumberOutput? value) => new Output(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Output(global::Vectara.LabelsOutput value) => new Output((global::Vectara.LabelsOutput?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.LabelsOutput?(Output @this) => @this.Labels;

        /// <summary>
        ///
        /// </summary>
        public Output(global::Vectara.LabelsOutput? value)
        {
            Labels = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Output FromLabels(global::Vectara.LabelsOutput? value) => new Output(value);

        /// <summary>
        ///
        /// </summary>
        public Output(
            global::Vectara.OutputDiscriminatorType? type,
            global::Vectara.BinaryOutput? binary,
            global::Vectara.NumberOutput? number,
            global::Vectara.LabelsOutput? labels
            )
        {
            Type = type;

            Binary = binary;
            Number = number;
            Labels = labels;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Labels as object ??
            Number as object ??
            Binary as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Binary?.ToString() ??
            Number?.ToString() ??
            Labels?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBinary && !IsNumber && !IsLabels || !IsBinary && IsNumber && !IsLabels || !IsBinary && !IsNumber && IsLabels;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.BinaryOutput, TResult>? binary = null,
            global::System.Func<global::Vectara.NumberOutput, TResult>? number = null,
            global::System.Func<global::Vectara.LabelsOutput, TResult>? labels = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Binary is { } __value0 && binary != null)
            {
                return binary(__value0);
            }
            else if (Number is { } __value1 && number != null)
            {
                return number(__value1);
            }
            else if (Labels is { } __value2 && labels != null)
            {
                return labels(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.BinaryOutput>? binary = null,

            global::System.Action<global::Vectara.NumberOutput>? number = null,

            global::System.Action<global::Vectara.LabelsOutput>? labels = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Binary is { } __value0)
            {
                binary?.Invoke(__value0);
            }
            else if (Number is { } __value1)
            {
                number?.Invoke(__value1);
            }
            else if (Labels is { } __value2)
            {
                labels?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.BinaryOutput>? binary = null,
            global::System.Action<global::Vectara.NumberOutput>? number = null,
            global::System.Action<global::Vectara.LabelsOutput>? labels = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Binary is { } __value0)
            {
                binary?.Invoke(__value0);
            }
            else if (Number is { } __value1)
            {
                number?.Invoke(__value1);
            }
            else if (Labels is { } __value2)
            {
                labels?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Binary,
                typeof(global::Vectara.BinaryOutput),
                Number,
                typeof(global::Vectara.NumberOutput),
                Labels,
                typeof(global::Vectara.LabelsOutput),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(Output other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.BinaryOutput?>.Default.Equals(Binary, other.Binary) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.NumberOutput?>.Default.Equals(Number, other.Number) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.LabelsOutput?>.Default.Equals(Labels, other.Labels)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Output obj1, Output obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Output>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Output obj1, Output obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Output o && Equals(o);
        }
    }
}
