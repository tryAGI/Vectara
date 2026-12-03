#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Vectara
{
    /// <summary>
    /// Configuration for ingesting the pages of Google Sites through a Google Vault export, using a<br/>
    /// Google Workspace user's OAuth credentials.
    /// </summary>
    public readonly partial struct GoogleSitesSourceConfiguration : global::System.IEquatable<GoogleSitesSourceConfiguration>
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
#if NET6_0_OR_GREATER
        public object? GoogleSitesSourceConfigurationVariant2 { get; init; }
#else
        public object? GoogleSitesSourceConfigurationVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(GoogleSitesSourceConfigurationVariant2))]
#endif
        public bool IsGoogleSitesSourceConfigurationVariant2 => GoogleSitesSourceConfigurationVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickGoogleSitesSourceConfigurationVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out object? value)
        {
            value = GoogleSitesSourceConfigurationVariant2;
            return IsGoogleSitesSourceConfigurationVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object PickGoogleSitesSourceConfigurationVariant2() => GoogleSitesSourceConfigurationVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'GoogleSitesSourceConfigurationVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator GoogleSitesSourceConfiguration(global::Vectara.BaseGoogleSitesSourceConfiguration value) => new GoogleSitesSourceConfiguration((global::Vectara.BaseGoogleSitesSourceConfiguration?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Vectara.BaseGoogleSitesSourceConfiguration?(GoogleSitesSourceConfiguration @this) => @this.Base;

        /// <summary>
        ///
        /// </summary>
        public GoogleSitesSourceConfiguration(global::Vectara.BaseGoogleSitesSourceConfiguration? value)
        {
            Base = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static GoogleSitesSourceConfiguration FromBase(global::Vectara.BaseGoogleSitesSourceConfiguration? value) => new GoogleSitesSourceConfiguration(value);

        /// <summary>
        ///
        /// </summary>
        public GoogleSitesSourceConfiguration(
            global::Vectara.BaseGoogleSitesSourceConfiguration? @base,
            object? googleSitesSourceConfigurationVariant2
            )
        {
            Base = @base;
            GoogleSitesSourceConfigurationVariant2 = googleSitesSourceConfigurationVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            GoogleSitesSourceConfigurationVariant2 as object ??
            Base as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Base?.ToString() ??
            GoogleSitesSourceConfigurationVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBase && IsGoogleSitesSourceConfigurationVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Vectara.BaseGoogleSitesSourceConfiguration, TResult>? @base = null,
            global::System.Func<object, TResult>? googleSitesSourceConfigurationVariant2 = null,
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
            else if (GoogleSitesSourceConfigurationVariant2 is { } __value1 && googleSitesSourceConfigurationVariant2 != null)
            {
                return googleSitesSourceConfigurationVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Vectara.BaseGoogleSitesSourceConfiguration>? @base = null,

            global::System.Action<object>? googleSitesSourceConfigurationVariant2 = null,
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
            else if (GoogleSitesSourceConfigurationVariant2 is { } __value1)
            {
                googleSitesSourceConfigurationVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Vectara.BaseGoogleSitesSourceConfiguration>? @base = null,
            global::System.Action<object>? googleSitesSourceConfigurationVariant2 = null,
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
            else if (GoogleSitesSourceConfigurationVariant2 is { } __value1)
            {
                googleSitesSourceConfigurationVariant2?.Invoke(__value1);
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
                GoogleSitesSourceConfigurationVariant2,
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
        public bool Equals(GoogleSitesSourceConfiguration other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Vectara.BaseGoogleSitesSourceConfiguration?>.Default.Equals(Base, other.Base) &&
                global::System.Collections.Generic.EqualityComparer<object?>.Default.Equals(GoogleSitesSourceConfigurationVariant2, other.GoogleSitesSourceConfigurationVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(GoogleSitesSourceConfiguration obj1, GoogleSitesSourceConfiguration obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<GoogleSitesSourceConfiguration>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(GoogleSitesSourceConfiguration obj1, GoogleSitesSourceConfiguration obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is GoogleSitesSourceConfiguration o && Equals(o);
        }
    }
}
