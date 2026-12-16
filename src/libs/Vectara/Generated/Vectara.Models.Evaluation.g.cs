#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// A saved evaluation: what a run plays or grades, which evaluators answer which criteria, and how results are read together. Saving it runs nothing. `createEvaluationRun` starts a run, which copies the evaluation as it stands, so a later save never changes an existing run.
    /// </summary>
    public readonly partial struct Evaluation : global::System.IEquatable<Evaluation>
    {
        /// <summary>
        /// The fields of a saved evaluation that a save sets: what a run plays or grades, which evaluators answer which criteria, and how results are read together.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.EvaluationBase? Base { get; init; }
#else
        public global::Vectara.EvaluationBase? Base { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Base))]
#endif
        public bool IsBase => Base != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBase(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.EvaluationBase? value)
        {
            value = Base;
            return IsBase;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.EvaluationBase PickBase() => Base is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Base' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.EvaluationVariant2? EvaluationVariant2 { get; init; }
#else
        public global::Vectara.EvaluationVariant2? EvaluationVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(EvaluationVariant2))]
#endif
        public bool IsEvaluationVariant2 => EvaluationVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEvaluationVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.EvaluationVariant2? value)
        {
            value = EvaluationVariant2;
            return IsEvaluationVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.EvaluationVariant2 PickEvaluationVariant2() => EvaluationVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'EvaluationVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Evaluation(global::Vectara.EvaluationBase value) => new Evaluation((global::Vectara.EvaluationBase?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.EvaluationBase?(Evaluation @this) => @this.Base;

        /// <summary>
        ///
        /// </summary>
        public Evaluation(global::Vectara.EvaluationBase? value)
        {
            Base = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Evaluation FromBase(global::Vectara.EvaluationBase? value) => new Evaluation(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Evaluation(global::Vectara.EvaluationVariant2 value) => new Evaluation((global::Vectara.EvaluationVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.EvaluationVariant2?(Evaluation @this) => @this.EvaluationVariant2;

        /// <summary>
        ///
        /// </summary>
        public Evaluation(global::Vectara.EvaluationVariant2? value)
        {
            EvaluationVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Evaluation FromEvaluationVariant2(global::Vectara.EvaluationVariant2? value) => new Evaluation(value);

        /// <summary>
        ///
        /// </summary>
        public Evaluation(
            global::Vectara.EvaluationBase? @base,
            global::Vectara.EvaluationVariant2? evaluationVariant2
            )
        {
            Base = @base;
            EvaluationVariant2 = evaluationVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            EvaluationVariant2 as object ??
            Base as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Base?.ToString() ??
            EvaluationVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBase && IsEvaluationVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.EvaluationBase, TResult>? @base = null,
            global::System.Func<global::Vectara.EvaluationVariant2, TResult>? evaluationVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Base is { } __value0 && @base != null)
            {
                return @base(__value0);
            }
            else if (EvaluationVariant2 is { } __value1 && evaluationVariant2 != null)
            {
                return evaluationVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.EvaluationBase>? @base = null,

            global::System.Action<global::Vectara.EvaluationVariant2>? evaluationVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Base is { } __value0)
            {
                @base?.Invoke(__value0);
            }
            else if (EvaluationVariant2 is { } __value1)
            {
                evaluationVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.EvaluationBase>? @base = null,
            global::System.Action<global::Vectara.EvaluationVariant2>? evaluationVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Base is { } __value0)
            {
                @base?.Invoke(__value0);
            }
            else if (EvaluationVariant2 is { } __value1)
            {
                evaluationVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Base,
                typeof(global::Vectara.EvaluationBase),
                EvaluationVariant2,
                typeof(global::Vectara.EvaluationVariant2),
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
        public bool Equals(Evaluation other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.EvaluationBase?>.Default.Equals(Base, other.Base) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.EvaluationVariant2?>.Default.Equals(EvaluationVariant2, other.EvaluationVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Evaluation obj1, Evaluation obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Evaluation>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Evaluation obj1, Evaluation obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Evaluation o && Equals(o);
        }
    }
}
