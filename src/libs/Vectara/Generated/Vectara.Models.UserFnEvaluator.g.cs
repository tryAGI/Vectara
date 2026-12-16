#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// Criteria the run checks on its own, with no judge: each is a UserFn expression over the whole session, evaluated without an LLM call. Grouping checks in one evaluator, such as every check on which tools the agent called, gives them one label and one scope. Each criterion still has its own scope and `expected_fields`, so one evaluator can hold checks that apply in different scenarios.
    /// </summary>
    public readonly partial struct UserFnEvaluator : global::System.IEquatable<UserFnEvaluator>
    {
        /// <summary>
        /// The fields common to every evaluator. The kind adds its criteria and how they are answered.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.EvaluatorBase? Base { get; init; }
#else
        public global::Vectara.EvaluatorBase? Base { get; }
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
            out global::Vectara.EvaluatorBase? value)
        {
            value = Base;
            return IsBase;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.EvaluatorBase PickBase() => Base is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Base' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.UserFnEvaluatorVariant2? UserFnEvaluatorVariant2 { get; init; }
#else
        public global::Vectara.UserFnEvaluatorVariant2? UserFnEvaluatorVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(UserFnEvaluatorVariant2))]
#endif
        public bool IsUserFnEvaluatorVariant2 => UserFnEvaluatorVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUserFnEvaluatorVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.UserFnEvaluatorVariant2? value)
        {
            value = UserFnEvaluatorVariant2;
            return IsUserFnEvaluatorVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.UserFnEvaluatorVariant2 PickUserFnEvaluatorVariant2() => UserFnEvaluatorVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'UserFnEvaluatorVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator UserFnEvaluator(global::Vectara.EvaluatorBase value) => new UserFnEvaluator((global::Vectara.EvaluatorBase?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.EvaluatorBase?(UserFnEvaluator @this) => @this.Base;

        /// <summary>
        ///
        /// </summary>
        public UserFnEvaluator(global::Vectara.EvaluatorBase? value)
        {
            Base = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UserFnEvaluator FromBase(global::Vectara.EvaluatorBase? value) => new UserFnEvaluator(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator UserFnEvaluator(global::Vectara.UserFnEvaluatorVariant2 value) => new UserFnEvaluator((global::Vectara.UserFnEvaluatorVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.UserFnEvaluatorVariant2?(UserFnEvaluator @this) => @this.UserFnEvaluatorVariant2;

        /// <summary>
        ///
        /// </summary>
        public UserFnEvaluator(global::Vectara.UserFnEvaluatorVariant2? value)
        {
            UserFnEvaluatorVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UserFnEvaluator FromUserFnEvaluatorVariant2(global::Vectara.UserFnEvaluatorVariant2? value) => new UserFnEvaluator(value);

        /// <summary>
        ///
        /// </summary>
        public UserFnEvaluator(
            global::Vectara.EvaluatorBase? @base,
            global::Vectara.UserFnEvaluatorVariant2? userFnEvaluatorVariant2
            )
        {
            Base = @base;
            UserFnEvaluatorVariant2 = userFnEvaluatorVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            UserFnEvaluatorVariant2 as object ??
            Base as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Base?.ToString() ??
            UserFnEvaluatorVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBase && IsUserFnEvaluatorVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.EvaluatorBase, TResult>? @base = null,
            global::System.Func<global::Vectara.UserFnEvaluatorVariant2, TResult>? userFnEvaluatorVariant2 = null,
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
            else if (UserFnEvaluatorVariant2 is { } __value1 && userFnEvaluatorVariant2 != null)
            {
                return userFnEvaluatorVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.EvaluatorBase>? @base = null,

            global::System.Action<global::Vectara.UserFnEvaluatorVariant2>? userFnEvaluatorVariant2 = null,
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
            else if (UserFnEvaluatorVariant2 is { } __value1)
            {
                userFnEvaluatorVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.EvaluatorBase>? @base = null,
            global::System.Action<global::Vectara.UserFnEvaluatorVariant2>? userFnEvaluatorVariant2 = null,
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
            else if (UserFnEvaluatorVariant2 is { } __value1)
            {
                userFnEvaluatorVariant2?.Invoke(__value1);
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
                typeof(global::Vectara.EvaluatorBase),
                UserFnEvaluatorVariant2,
                typeof(global::Vectara.UserFnEvaluatorVariant2),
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
        public bool Equals(UserFnEvaluator other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.EvaluatorBase?>.Default.Equals(Base, other.Base) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.UserFnEvaluatorVariant2?>.Default.Equals(UserFnEvaluatorVariant2, other.UserFnEvaluatorVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(UserFnEvaluator obj1, UserFnEvaluator obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<UserFnEvaluator>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(UserFnEvaluator obj1, UserFnEvaluator obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is UserFnEvaluator o && Equals(o);
        }
    }
}
