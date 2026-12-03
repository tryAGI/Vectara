#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// Partial update for Google Sites source configuration. Only provided fields are merged. A<br/>
    /// provided `auth` replaces the stored credential as a whole, so rotating a secret resends<br/>
    /// every field of `auth`.
    /// </summary>
    public readonly partial struct UpdateGoogleSitesSourceConfiguration : global::System.IEquatable<UpdateGoogleSitesSourceConfiguration>
    {
        /// <summary>
        /// Base Google Sites source configuration. Ingests the pages of the listed sites through a<br/>
        /// Google Vault export in the given matter. Each run creates one export of all pages of the<br/>
        /// listed sites, and each page becomes one PDF record carrying the page's title, creation time,<br/>
        /// last modified time and access list, a link to the page, and the published URL of its site.<br/>
        /// Vault exports Sites pages only as PDF and has no HTML option.<br/>
        /// Items in the export that belong to no listed site are dropped. A page changed after the last<br/>
        /// publish of its site is an unpublished draft and is skipped until the site is published.<br/>
        /// Vault keeps each export for 15 days and allows 20 exports in progress per organization.<br/>
        /// The source authenticates with the credential in `auth`, which must act as a Google Workspace<br/>
        /// user who holds the Vault privileges Manage Searches and Manage Exports and has the matter<br/>
        /// shared with them. The privileges can be scoped to an organizational unit, as long as a user<br/>
        /// in that unit has access to the sites.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Vectara.BaseGoogleSitesSourceConfiguration? Base { get; init; }
#else
        public global::Vectara.BaseGoogleSitesSourceConfiguration? Base { get; }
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
            out global::Vectara.BaseGoogleSitesSourceConfiguration? value)
        {
            value = Base;
            return IsBase;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Vectara.BaseGoogleSitesSourceConfiguration PickBase() => Base is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Base' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator UpdateGoogleSitesSourceConfiguration(global::Vectara.BaseGoogleSitesSourceConfiguration value) => new UpdateGoogleSitesSourceConfiguration((global::Vectara.BaseGoogleSitesSourceConfiguration?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.BaseGoogleSitesSourceConfiguration?(UpdateGoogleSitesSourceConfiguration @this) => @this.Base;

        /// <summary>
        ///
        /// </summary>
        public UpdateGoogleSitesSourceConfiguration(global::Vectara.BaseGoogleSitesSourceConfiguration? value)
        {
            Base = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static UpdateGoogleSitesSourceConfiguration FromBase(global::Vectara.BaseGoogleSitesSourceConfiguration? value) => new UpdateGoogleSitesSourceConfiguration(value);

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Base as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Base?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBase;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.BaseGoogleSitesSourceConfiguration, TResult>? @base = null,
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

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.BaseGoogleSitesSourceConfiguration>? @base = null,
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
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.BaseGoogleSitesSourceConfiguration>? @base = null,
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
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Base,
                typeof(global::Vectara.BaseGoogleSitesSourceConfiguration),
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
        public bool Equals(UpdateGoogleSitesSourceConfiguration other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.BaseGoogleSitesSourceConfiguration?>.Default.Equals(Base, other.Base)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(UpdateGoogleSitesSourceConfiguration obj1, UpdateGoogleSitesSourceConfiguration obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<UpdateGoogleSitesSourceConfiguration>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(UpdateGoogleSitesSourceConfiguration obj1, UpdateGoogleSitesSourceConfiguration obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is UpdateGoogleSitesSourceConfiguration o && Equals(o);
        }
    }
}
