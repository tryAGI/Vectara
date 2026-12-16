#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// A routing rule evaluated after the target responds. The scenario evaluates the current<br/>
    /// input's `next` rules top to bottom and takes the first rule whose `condition` holds.<br/>
    /// A `goto` rule advances to its `input_name`; a `stop` rule ends the session.<br/>
    /// A rule without a `condition` is the catch-all: it always matches, must be the last entry,<br/>
    /// and at most one is allowed. If no rule matches, the session ends with end reason<br/>
    /// `no_next_matched`. A `goto` may target its own input (a self-edge). A catch-all self-edge<br/>
    /// on a `simulated` input keeps the simulator improvising, and the simulator can still end the session<br/>
    /// via its `stop` output.
    /// </summary>
    public readonly partial struct ScenarioNext : global::System.IEquatable<ScenarioNext>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Vectara.ScenarioNextDiscriminatorType? Type { get; }

        /// <summary>
        /// A routing rule that advances to the input named by `input_name` when its `condition`<br/>
        /// holds. May target its own input (a self-edge).
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.ScenarioGoto? Goto { get; init; }
#else
        public global::Vectara.ScenarioGoto? Goto { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Goto))]
#endif
        public bool IsGoto => Goto != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGoto(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.ScenarioGoto? value)
        {
            value = Goto;
            return IsGoto;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.ScenarioGoto PickGoto() => Goto is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Goto' but the value was {ToString()}.");

        /// <summary>
        /// A routing rule that ends the session when its `condition` holds. The session's end reason<br/>
        /// records the condition itself: a `deterministic` condition's `expression`, or the simulator's<br/>
        /// `reason` when a `semantic` condition fires. A catch-all `stop` records `catch_all_stop`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.ScenarioStop? Stop { get; init; }
#else
        public global::Vectara.ScenarioStop? Stop { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Stop))]
#endif
        public bool IsStop => Stop != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickStop(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.ScenarioStop? value)
        {
            value = Stop;
            return IsStop;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.ScenarioStop PickStop() => Stop is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Stop' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ScenarioNext(global::Vectara.ScenarioGoto value) => new ScenarioNext((global::Vectara.ScenarioGoto?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.ScenarioGoto?(ScenarioNext @this) => @this.Goto;

        /// <summary>
        ///
        /// </summary>
        public ScenarioNext(global::Vectara.ScenarioGoto? value)
        {
            Goto = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ScenarioNext FromGoto(global::Vectara.ScenarioGoto? value) => new ScenarioNext(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ScenarioNext(global::Vectara.ScenarioStop value) => new ScenarioNext((global::Vectara.ScenarioStop?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.ScenarioStop?(ScenarioNext @this) => @this.Stop;

        /// <summary>
        ///
        /// </summary>
        public ScenarioNext(global::Vectara.ScenarioStop? value)
        {
            Stop = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ScenarioNext FromStop(global::Vectara.ScenarioStop? value) => new ScenarioNext(value);

        /// <summary>
        ///
        /// </summary>
        public ScenarioNext(
            global::Vectara.ScenarioNextDiscriminatorType? type,
            global::Vectara.ScenarioGoto? @goto,
            global::Vectara.ScenarioStop? stop
            )
        {
            Type = type;

            Goto = @goto;
            Stop = stop;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Stop as object ??
            Goto as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Goto?.ToString() ??
            Stop?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsGoto && !IsStop || !IsGoto && IsStop;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.ScenarioGoto?, TResult>? @goto = null,
            global::System.Func<global::Vectara.ScenarioStop?, TResult>? stop = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Goto is { } __value0 && @goto != null)
            {
                return @goto(__value0);
            }
            else if (Stop is { } __value1 && stop != null)
            {
                return stop(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.ScenarioGoto?>? @goto = null,

            global::System.Action<global::Vectara.ScenarioStop?>? stop = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Goto is { } __value0)
            {
                @goto?.Invoke(__value0);
            }
            else if (Stop is { } __value1)
            {
                stop?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.ScenarioGoto?>? @goto = null,
            global::System.Action<global::Vectara.ScenarioStop?>? stop = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Goto is { } __value0)
            {
                @goto?.Invoke(__value0);
            }
            else if (Stop is { } __value1)
            {
                stop?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Goto,
                typeof(global::Vectara.ScenarioGoto),
                Stop,
                typeof(global::Vectara.ScenarioStop),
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
        public bool Equals(ScenarioNext other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.ScenarioGoto?>.Default.Equals(Goto, other.Goto) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.ScenarioStop?>.Default.Equals(Stop, other.Stop)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ScenarioNext obj1, ScenarioNext obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ScenarioNext>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ScenarioNext obj1, ScenarioNext obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ScenarioNext o && Equals(o);
        }
    }
}
