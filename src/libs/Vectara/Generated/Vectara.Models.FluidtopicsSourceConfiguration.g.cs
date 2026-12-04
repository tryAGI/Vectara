#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// Configuration for ingesting content from a Fluid Topics tenant via the Knowledge Hub REST API.
    /// </summary>
    public readonly partial struct FluidtopicsSourceConfiguration : global::System.IEquatable<FluidtopicsSourceConfiguration>
    {
        /// <summary>
        /// Base Fluid Topics source configuration. Ingests content from a Fluid Topics tenant via the<br/>
        /// Knowledge Hub REST API. `content_scope` selects which layer to ingest:<br/>
        /// - `documents`: standalone items.<br/>
        /// - `topics`: the sections inside maps, each carrying its parent map's identity and classification.<br/>
        /// - `maps`: whole maps, one record each.<br/>
        /// Every record carries its full Fluid Topics metadata, including classification and entitlement<br/>
        /// fields, as document metadata for attribute-based filtering and access control. Requires a<br/>
        /// Fluid Topics API key with read access to the configured content. Incremental runs that read<br/>
        /// dataflow reports additionally require administration scope.<br/>
        /// Unless `query` is set to a value other than `*` in the `documents` or `topics` scope,<br/>
        /// incremental runs read the tenant's dataflow reports since the previous run's watermark and<br/>
        /// ingest the content those reports flag as created or updated, including metadata-only changes.<br/>
        /// Such a run fails when its watermark window holds more than 1000 reports, and a full refresh<br/>
        /// is required to resync. A report the tenant rejects with HTTP 400, 404, or 410 is skipped; the<br/>
        /// records it lists are not synced until they change again or a full refresh runs. If the window<br/>
        /// holds two or more reports and the tenant rejects more than half of them, the run fails.<br/>
        /// Content the reports flag as deleted, and content the reports flag as<br/>
        /// changed that the tenant no longer returns, is reported as a delete record (`operation: delete`)<br/>
        /// in the `documents` and `maps` scopes. A deletion is reported by record id, so `filters`,<br/>
        /// `locale`, `include_sources`, and `exclude_sources` do not apply to it. In the `topics` scope a<br/>
        /// deleted map's topics can no longer be listed, so they are not reported. Full-refresh runs — and<br/>
        /// the first run, which has no watermark yet — enumerate all content and report no deletions.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.BaseFluidtopicsSourceConfiguration? Base { get; init; }
#else
        public global::Vectara.BaseFluidtopicsSourceConfiguration? Base { get; }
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
            out global::Vectara.BaseFluidtopicsSourceConfiguration? value)
        {
            value = Base;
            return IsBase;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.BaseFluidtopicsSourceConfiguration PickBase() => Base is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Base' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public object? FluidtopicsSourceConfigurationVariant2 { get; init; }
#else
        public object? FluidtopicsSourceConfigurationVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(FluidtopicsSourceConfigurationVariant2))]
#endif
        public bool IsFluidtopicsSourceConfigurationVariant2 => FluidtopicsSourceConfigurationVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickFluidtopicsSourceConfigurationVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out object? value)
        {
            value = FluidtopicsSourceConfigurationVariant2;
            return IsFluidtopicsSourceConfigurationVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object PickFluidtopicsSourceConfigurationVariant2() => FluidtopicsSourceConfigurationVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'FluidtopicsSourceConfigurationVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator FluidtopicsSourceConfiguration(global::Vectara.BaseFluidtopicsSourceConfiguration value) => new FluidtopicsSourceConfiguration((global::Vectara.BaseFluidtopicsSourceConfiguration?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.BaseFluidtopicsSourceConfiguration?(FluidtopicsSourceConfiguration @this) => @this.Base;

        /// <summary>
        ///
        /// </summary>
        public FluidtopicsSourceConfiguration(global::Vectara.BaseFluidtopicsSourceConfiguration? value)
        {
            Base = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static FluidtopicsSourceConfiguration FromBase(global::Vectara.BaseFluidtopicsSourceConfiguration? value) => new FluidtopicsSourceConfiguration(value);

        /// <summary>
        ///
        /// </summary>
        public FluidtopicsSourceConfiguration(
            global::Vectara.BaseFluidtopicsSourceConfiguration? @base,
            object? fluidtopicsSourceConfigurationVariant2
            )
        {
            Base = @base;
            FluidtopicsSourceConfigurationVariant2 = fluidtopicsSourceConfigurationVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            FluidtopicsSourceConfigurationVariant2 as object ??
            Base as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Base?.ToString() ??
            FluidtopicsSourceConfigurationVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBase && IsFluidtopicsSourceConfigurationVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.BaseFluidtopicsSourceConfiguration, TResult>? @base = null,
            global::System.Func<object, TResult>? fluidtopicsSourceConfigurationVariant2 = null,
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
            else if (FluidtopicsSourceConfigurationVariant2 is { } __value1 && fluidtopicsSourceConfigurationVariant2 != null)
            {
                return fluidtopicsSourceConfigurationVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.BaseFluidtopicsSourceConfiguration>? @base = null,

            global::System.Action<object>? fluidtopicsSourceConfigurationVariant2 = null,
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
            else if (FluidtopicsSourceConfigurationVariant2 is { } __value1)
            {
                fluidtopicsSourceConfigurationVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.BaseFluidtopicsSourceConfiguration>? @base = null,
            global::System.Action<object>? fluidtopicsSourceConfigurationVariant2 = null,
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
            else if (FluidtopicsSourceConfigurationVariant2 is { } __value1)
            {
                fluidtopicsSourceConfigurationVariant2?.Invoke(__value1);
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
                typeof(global::Vectara.BaseFluidtopicsSourceConfiguration),
                FluidtopicsSourceConfigurationVariant2,
                typeof(object),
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
        public bool Equals(FluidtopicsSourceConfiguration other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.BaseFluidtopicsSourceConfiguration?>.Default.Equals(Base, other.Base) &&
                global::System.Collections.Generic.EqualityComparer<object?>.Default.Equals(FluidtopicsSourceConfigurationVariant2, other.FluidtopicsSourceConfigurationVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(FluidtopicsSourceConfiguration obj1, FluidtopicsSourceConfiguration obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<FluidtopicsSourceConfiguration>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(FluidtopicsSourceConfiguration obj1, FluidtopicsSourceConfiguration obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is FluidtopicsSourceConfiguration o && Equals(o);
        }
    }
}
