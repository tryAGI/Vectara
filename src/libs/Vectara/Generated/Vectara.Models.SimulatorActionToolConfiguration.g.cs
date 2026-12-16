#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// A reusable configuration for the `simulator_action` tool, through which an agent answers the simulation driving its session.<br/>
    /// It takes no `argument_override`: the call is the agent's decision, so hardcoding any of its arguments would answer for the agent.
    /// </summary>
    public readonly partial struct SimulatorActionToolConfiguration : global::System.IEquatable<SimulatorActionToolConfiguration>
    {
        /// <summary>
        /// Base properties shared by all tool configuration types.<br/>
        /// The identity properties (`key`, `name`, `description`, `enabled`, `metadata`) apply to reusable configurations managed via the `/v2/tool_configurations` endpoints; they are ignored when the configuration is defined inline in an agent's `tool_configurations` map, where the map key is the tool's name.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.ToolConfigurationBase? Base { get; init; }
#else
        public global::Vectara.ToolConfigurationBase? Base { get; }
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
            out global::Vectara.ToolConfigurationBase? value)
        {
            value = Base;
            return IsBase;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.ToolConfigurationBase PickBase() => Base is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Base' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.SimulatorActionToolConfigurationVariant2? SimulatorActionToolConfigurationVariant2 { get; init; }
#else
        public global::Vectara.SimulatorActionToolConfigurationVariant2? SimulatorActionToolConfigurationVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SimulatorActionToolConfigurationVariant2))]
#endif
        public bool IsSimulatorActionToolConfigurationVariant2 => SimulatorActionToolConfigurationVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSimulatorActionToolConfigurationVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Vectara.SimulatorActionToolConfigurationVariant2? value)
        {
            value = SimulatorActionToolConfigurationVariant2;
            return IsSimulatorActionToolConfigurationVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.SimulatorActionToolConfigurationVariant2 PickSimulatorActionToolConfigurationVariant2() => SimulatorActionToolConfigurationVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SimulatorActionToolConfigurationVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator SimulatorActionToolConfiguration(global::Vectara.ToolConfigurationBase value) => new SimulatorActionToolConfiguration((global::Vectara.ToolConfigurationBase?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.ToolConfigurationBase?(SimulatorActionToolConfiguration @this) => @this.Base;

        /// <summary>
        ///
        /// </summary>
        public SimulatorActionToolConfiguration(global::Vectara.ToolConfigurationBase? value)
        {
            Base = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static SimulatorActionToolConfiguration FromBase(global::Vectara.ToolConfigurationBase? value) => new SimulatorActionToolConfiguration(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator SimulatorActionToolConfiguration(global::Vectara.SimulatorActionToolConfigurationVariant2 value) => new SimulatorActionToolConfiguration((global::Vectara.SimulatorActionToolConfigurationVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.SimulatorActionToolConfigurationVariant2?(SimulatorActionToolConfiguration @this) => @this.SimulatorActionToolConfigurationVariant2;

        /// <summary>
        ///
        /// </summary>
        public SimulatorActionToolConfiguration(global::Vectara.SimulatorActionToolConfigurationVariant2? value)
        {
            SimulatorActionToolConfigurationVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static SimulatorActionToolConfiguration FromSimulatorActionToolConfigurationVariant2(global::Vectara.SimulatorActionToolConfigurationVariant2? value) => new SimulatorActionToolConfiguration(value);

        /// <summary>
        ///
        /// </summary>
        public SimulatorActionToolConfiguration(
            global::Vectara.ToolConfigurationBase? @base,
            global::Vectara.SimulatorActionToolConfigurationVariant2? simulatorActionToolConfigurationVariant2
            )
        {
            Base = @base;
            SimulatorActionToolConfigurationVariant2 = simulatorActionToolConfigurationVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            SimulatorActionToolConfigurationVariant2 as object ??
            Base as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Base?.ToString() ??
            SimulatorActionToolConfigurationVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBase && IsSimulatorActionToolConfigurationVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.ToolConfigurationBase, TResult>? @base = null,
            global::System.Func<global::Vectara.SimulatorActionToolConfigurationVariant2, TResult>? simulatorActionToolConfigurationVariant2 = null,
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
            else if (SimulatorActionToolConfigurationVariant2 is { } __value1 && simulatorActionToolConfigurationVariant2 != null)
            {
                return simulatorActionToolConfigurationVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.ToolConfigurationBase>? @base = null,

            global::System.Action<global::Vectara.SimulatorActionToolConfigurationVariant2>? simulatorActionToolConfigurationVariant2 = null,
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
            else if (SimulatorActionToolConfigurationVariant2 is { } __value1)
            {
                simulatorActionToolConfigurationVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.ToolConfigurationBase>? @base = null,
            global::System.Action<global::Vectara.SimulatorActionToolConfigurationVariant2>? simulatorActionToolConfigurationVariant2 = null,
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
            else if (SimulatorActionToolConfigurationVariant2 is { } __value1)
            {
                simulatorActionToolConfigurationVariant2?.Invoke(__value1);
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
                typeof(global::Vectara.ToolConfigurationBase),
                SimulatorActionToolConfigurationVariant2,
                typeof(global::Vectara.SimulatorActionToolConfigurationVariant2),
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
        public bool Equals(SimulatorActionToolConfiguration other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.ToolConfigurationBase?>.Default.Equals(Base, other.Base) &&
                global::System.Collections.Generic.EqualityComparer<global::Vectara.SimulatorActionToolConfigurationVariant2?>.Default.Equals(SimulatorActionToolConfigurationVariant2, other.SimulatorActionToolConfigurationVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(SimulatorActionToolConfiguration obj1, SimulatorActionToolConfiguration obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<SimulatorActionToolConfiguration>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(SimulatorActionToolConfiguration obj1, SimulatorActionToolConfiguration obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is SimulatorActionToolConfiguration o && Equals(o);
        }
    }
}
