
#nullable enable

namespace Vectara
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
    public sealed partial class BaseGoogleSitesSourceConfiguration
    {
        /// <summary>
        /// Default Value: google_sites<br/>
        /// Example: google_sites
        /// </summary>
        /// <default>"google_sites"</default>
        /// <example>google_sites</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "google_sites";

        /// <summary>
        /// Google Drive file IDs of the sites to ingest, one per site. The ID is the part after<br/>
        /// `/d/` in the address of the site's editor<br/>
        /// (`https://sites.google.com/d/&lt;site-id&gt;/edit`). At least one is required.<br/>
        /// Example: [1Zk3hQx7Vn2Lr8Wd5Tb0Yc4Mf6Js9Pg1Ae]
        /// </summary>
        /// <example>[1Zk3hQx7Vn2Lr8Wd5Tb0Yc4Mf6Js9Pg1Ae]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("site_ids")]
        public global::System.Collections.Generic.IList<string>? SiteIds { get; set; }

        /// <summary>
        /// ID of the Vault matter the connector creates its exports in. A matter is the Vault<br/>
        /// workspace that holds searches and exports. Use a matter that only this source uses, and<br/>
        /// share it with the user that `auth` acts as. The ID is the part after `/matter/` in the<br/>
        /// address of the matter in Vault (`https://vault.google.com/matter/&lt;matter-id&gt;`).<br/>
        /// Example: 1a2b3c4d-5e6f-7a8b-9c0d-1e2f3a4b5c6d
        /// </summary>
        /// <example>1a2b3c4d-5e6f-7a8b-9c0d-1e2f3a4b5c6d</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("matter_id")]
        public string? MatterId { get; set; }

        /// <summary>
        /// If true, a listed site is ingested only while it is shared with the whole organization.<br/>
        /// The pages of a listed site that is not shared that way are not ingested, and the next<br/>
        /// incremental run removes the pages that earlier runs ingested from it. Off when omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("org_wide_sites_only")]
        public bool? OrgWideSitesOnly { get; set; }

        /// <summary>
        /// Credential for the Google Sites source, discriminated by `type`. `oauth_refresh_token`<br/>
        /// authenticates as a Google Workspace user with that user's refresh token. New types may be<br/>
        /// added. Clients should ignore unknown values.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auth")]
        public global::Vectara.GoogleSitesOAuthRefreshTokenAuth? Auth { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseGoogleSitesSourceConfiguration" /> class.
        /// </summary>
        /// <param name="type">
        /// Default Value: google_sites<br/>
        /// Example: google_sites
        /// </param>
        /// <param name="siteIds">
        /// Google Drive file IDs of the sites to ingest, one per site. The ID is the part after<br/>
        /// `/d/` in the address of the site's editor<br/>
        /// (`https://sites.google.com/d/&lt;site-id&gt;/edit`). At least one is required.<br/>
        /// Example: [1Zk3hQx7Vn2Lr8Wd5Tb0Yc4Mf6Js9Pg1Ae]
        /// </param>
        /// <param name="matterId">
        /// ID of the Vault matter the connector creates its exports in. A matter is the Vault<br/>
        /// workspace that holds searches and exports. Use a matter that only this source uses, and<br/>
        /// share it with the user that `auth` acts as. The ID is the part after `/matter/` in the<br/>
        /// address of the matter in Vault (`https://vault.google.com/matter/&lt;matter-id&gt;`).<br/>
        /// Example: 1a2b3c4d-5e6f-7a8b-9c0d-1e2f3a4b5c6d
        /// </param>
        /// <param name="orgWideSitesOnly">
        /// If true, a listed site is ingested only while it is shared with the whole organization.<br/>
        /// The pages of a listed site that is not shared that way are not ingested, and the next<br/>
        /// incremental run removes the pages that earlier runs ingested from it. Off when omitted.
        /// </param>
        /// <param name="auth">
        /// Credential for the Google Sites source, discriminated by `type`. `oauth_refresh_token`<br/>
        /// authenticates as a Google Workspace user with that user's refresh token. New types may be<br/>
        /// added. Clients should ignore unknown values.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BaseGoogleSitesSourceConfiguration(
            string type,
            global::System.Collections.Generic.IList<string>? siteIds,
            string? matterId,
            bool? orgWideSitesOnly,
            global::Vectara.GoogleSitesOAuthRefreshTokenAuth? auth)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.SiteIds = siteIds;
            this.MatterId = matterId;
            this.OrgWideSitesOnly = orgWideSitesOnly;
            this.Auth = auth;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseGoogleSitesSourceConfiguration" /> class.
        /// </summary>
        public BaseGoogleSitesSourceConfiguration()
        {
        }

    }
}