#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// Request object for creating a new evaluation.
    /// </summary>
    public readonly partial struct CreateEvaluationRequest : global::System.IEquatable<CreateEvaluationRequest>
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
        public global::Vectara.CreateEvaluationRequestVariant2? CreateEvaluationRequestVariant2 { get; init; }
#else
        public global::Vectara.CreateEvaluationRequestVariant2? CreateEvaluationRequestVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(CreateEvaluationRequestVariant2))]
#endif
        public bool IsCreateEvaluationRequestVariant2 => CreateEvaluationRequestVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCreateEvaluationRequestVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.CreateEvaluationRequestVariant2? value)
        {
            value = CreateEvaluationRequestVariant2;
            return IsCreateEvaluationRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.CreateEvaluationRequestVariant2 PickCreateEvaluationRequestVariant2() => CreateEvaluationRequestVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'CreateEvaluationRequestVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreateEvaluationRequest(global::Vectara.EvaluationBase value) => new CreateEvaluationRequest((global::Vectara.EvaluationBase?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.EvaluationBase?(CreateEvaluationRequest @this) => @this.Base;

        /// <summary>
        ///
        /// </summary>
        public CreateEvaluationRequest(global::Vectara.EvaluationBase? value)
        {
            Base = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreateEvaluationRequest FromBase(global::Vectara.EvaluationBase? value) => new CreateEvaluationRequest(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator CreateEvaluationRequest(global::Vectara.CreateEvaluationRequestVariant2 value) => new CreateEvaluationRequest((global::Vectara.CreateEvaluationRequestVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.CreateEvaluationRequestVariant2?(CreateEvaluationRequest @this) => @this.CreateEvaluationRequestVariant2;

        /// <summary>
        ///
        /// </summary>
        public CreateEvaluationRequest(global::Vectara.CreateEvaluationRequestVariant2? value)
        {
            CreateEvaluationRequestVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static CreateEvaluationRequest FromCreateEvaluationRequestVariant2(global::Vectara.CreateEvaluationRequestVariant2? value) => new CreateEvaluationRequest(value);

        /// <summary>
        ///
        /// </summary>
        public CreateEvaluationRequest(
            global::Vectara.EvaluationBase? @base,
            global::Vectara.CreateEvaluationRequestVariant2? createEvaluationRequestVariant2
            )
        {
            Base = @base;
            CreateEvaluationRequestVariant2 = createEvaluationRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            CreateEvaluationRequestVariant2 as object ??
            Base as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Base?.ToString() ??
            CreateEvaluationRequestVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBase && IsCreateEvaluationRequestVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.EvaluationBase, TResult>? @base = null,
            global::System.Func<global::Vectara.CreateEvaluationRequestVariant2, TResult>? createEvaluationRequestVariant2 = null,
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
            else if (CreateEvaluationRequestVariant2 is { } __value1 && createEvaluationRequestVariant2 != null)
            {
                return createEvaluationRequestVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.EvaluationBase>? @base = null,

            global::System.Action<global::Vectara.CreateEvaluationRequestVariant2>? createEvaluationRequestVariant2 = null,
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
            else if (CreateEvaluationRequestVariant2 is { } __value1)
            {
                createEvaluationRequestVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.EvaluationBase>? @base = null,
            global::System.Action<global::Vectara.CreateEvaluationRequestVariant2>? createEvaluationRequestVariant2 = null,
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
            else if (CreateEvaluationRequestVariant2 is { } __value1)
            {
                createEvaluationRequestVariant2?.Invoke(__value1);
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
                CreateEvaluationRequestVariant2,
                typeof(global::Vectara.CreateEvaluationRequestVariant2),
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
        public bool Equals(CreateEvaluationRequest other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.EvaluationBase?>.Default.Equals(Base, other.Base) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.CreateEvaluationRequestVariant2?>.Default.Equals(CreateEvaluationRequestVariant2, other.CreateEvaluationRequestVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(CreateEvaluationRequest obj1, CreateEvaluationRequest obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<CreateEvaluationRequest>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(CreateEvaluationRequest obj1, CreateEvaluationRequest obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is CreateEvaluationRequest o && Equals(o);
        }
    }
}
