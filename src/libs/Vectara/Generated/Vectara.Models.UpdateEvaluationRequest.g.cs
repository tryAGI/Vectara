#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// Full replacement of an existing evaluation, so a field left out is cleared. Accepts every field that evaluation creation accepts, and `revision`. `key`, `created_at` and `updated_at` may be included but are ignored, so the body `getEvaluation` returns can be sent back unchanged.
    /// </summary>
    public readonly partial struct UpdateEvaluationRequest : global::System.IEquatable<UpdateEvaluationRequest>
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
        public global::Vectara.UpdateEvaluationRequestVariant2? UpdateEvaluationRequestVariant2 { get; init; }
#else
        public global::Vectara.UpdateEvaluationRequestVariant2? UpdateEvaluationRequestVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UpdateEvaluationRequestVariant2))]
#endif
        public bool IsUpdateEvaluationRequestVariant2 => UpdateEvaluationRequestVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUpdateEvaluationRequestVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.UpdateEvaluationRequestVariant2? value)
        {
            value = UpdateEvaluationRequestVariant2;
            return IsUpdateEvaluationRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.UpdateEvaluationRequestVariant2 PickUpdateEvaluationRequestVariant2() => UpdateEvaluationRequestVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UpdateEvaluationRequestVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdateEvaluationRequest(global::Vectara.EvaluationBase value) => new UpdateEvaluationRequest((global::Vectara.EvaluationBase?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.EvaluationBase?(UpdateEvaluationRequest @this) => @this.Base;

        /// <summary>
        ///
        /// </summary>
        public UpdateEvaluationRequest(global::Vectara.EvaluationBase? value)
        {
            Base = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdateEvaluationRequest FromBase(global::Vectara.EvaluationBase? value) => new UpdateEvaluationRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdateEvaluationRequest(global::Vectara.UpdateEvaluationRequestVariant2 value) => new UpdateEvaluationRequest((global::Vectara.UpdateEvaluationRequestVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.UpdateEvaluationRequestVariant2?(UpdateEvaluationRequest @this) => @this.UpdateEvaluationRequestVariant2;

        /// <summary>
        ///
        /// </summary>
        public UpdateEvaluationRequest(global::Vectara.UpdateEvaluationRequestVariant2? value)
        {
            UpdateEvaluationRequestVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdateEvaluationRequest FromUpdateEvaluationRequestVariant2(global::Vectara.UpdateEvaluationRequestVariant2? value) => new UpdateEvaluationRequest(value);

        /// <summary>
        ///
        /// </summary>
        public UpdateEvaluationRequest(
            global::Vectara.EvaluationBase? @base,
            global::Vectara.UpdateEvaluationRequestVariant2? updateEvaluationRequestVariant2
            )
        {
            Base = @base;
            UpdateEvaluationRequestVariant2 = updateEvaluationRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            UpdateEvaluationRequestVariant2 as object ??
            Base as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Base?.ToString() ??
            UpdateEvaluationRequestVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBase && IsUpdateEvaluationRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.EvaluationBase, TResult>? @base = null,
            global::System.Func<global::Vectara.UpdateEvaluationRequestVariant2, TResult>? updateEvaluationRequestVariant2 = null,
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
            else if (UpdateEvaluationRequestVariant2 is { } __value1 && updateEvaluationRequestVariant2 != null)
            {
                return updateEvaluationRequestVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.EvaluationBase>? @base = null,

            global::System.Action<global::Vectara.UpdateEvaluationRequestVariant2>? updateEvaluationRequestVariant2 = null,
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
            else if (UpdateEvaluationRequestVariant2 is { } __value1)
            {
                updateEvaluationRequestVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.EvaluationBase>? @base = null,
            global::System.Action<global::Vectara.UpdateEvaluationRequestVariant2>? updateEvaluationRequestVariant2 = null,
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
            else if (UpdateEvaluationRequestVariant2 is { } __value1)
            {
                updateEvaluationRequestVariant2?.Invoke(__value1);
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
                UpdateEvaluationRequestVariant2,
                typeof(global::Vectara.UpdateEvaluationRequestVariant2),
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
        public bool Equals(UpdateEvaluationRequest other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.EvaluationBase?>.Default.Equals(Base, other.Base) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.UpdateEvaluationRequestVariant2?>.Default.Equals(UpdateEvaluationRequestVariant2, other.UpdateEvaluationRequestVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(UpdateEvaluationRequest obj1, UpdateEvaluationRequest obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<UpdateEvaluationRequest>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(UpdateEvaluationRequest obj1, UpdateEvaluationRequest obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is UpdateEvaluationRequest o && Equals(o);
        }
    }
}
