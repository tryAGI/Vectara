
#nullable enable

namespace Vectara
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class WidgetConnectorConfigurationVariant2
    {
        /// <summary>
        /// The type of connector configuration.<br/>
        /// Default Value: widget<br/>
        /// Example: widget
        /// </summary>
        /// <default>"widget"</default>
        /// <example>widget</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "widget";

        /// <summary>
        /// Whether the widget admits anonymous visitors. Gated alongside the connector's `enabled`: the widget admits anonymous visitors only while both are `true`. Independent of `status`.<br/>
        /// While `false`, the public connector view is still served, but anonymous session creation naming this connector is refused and sessions bound to it refuse anonymous access. Visitor ids themselves stay valid on the customer's other open widgets; visitor minting (`POST /v2/visitors`) refuses only when no widget of the customer admits anonymous visitors.<br/>
        /// Default Value: false<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("public_access")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool PublicAccess { get; set; }

        /// <summary>
        /// Allowed browser origins. Entries must be unique.<br/>
        /// A non-empty list rejects unmatched `Origin` headers with `403`; requests without `Origin` are allowed.<br/>
        /// An empty list allows any origin.<br/>
        /// Example: [https://example.com, https://*.example.com]
        /// </summary>
        /// <example>[https://example.com, https://*.example.com]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("allowed_origins")]
        public global::System.Collections.Generic.IList<string>? AllowedOrigins { get; set; }

        /// <summary>
        /// The presentation configuration the widget client renders — branding, palette, welcome content, suggested prompts.<br/>
        /// Free-form apart from the required `version` and the image checks below; the platform stores it verbatim, serves it back uninterpreted, and caps its total size.<br/>
        /// Null-valued keys are accepted but are omitted from responses.<br/>
        /// Served to anonymous visitors by the unauthenticated public connector view, so widget clients must treat every value as untrusted data.<br/>
        /// Schema validation of the payload lands with the first Altera release; `version` is what lets clients render older payloads once the shape evolves.<br/>
        /// `logo_url` and `launcher.icon_url` are validated when they hold a data URI, meaning a value whose scheme is `data:` in any letter case, once leading whitespace and all tab and newline characters are ignored. Such a value is accepted only if, unmodified, it starts exactly with `data:image/png;base64,` or `data:image/webp;base64,`, and the decoded image must be at most 16384 bytes and match the declared media type. Otherwise the create or update fails with `400`, and `field_errors` has an entry keyed `configuration.presentation.logo_url` or `configuration.presentation.launcher.icon_url`. The check runs only when a configuration is written; stored payloads are served unchanged.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("presentation")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Vectara.WidgetPresentation Presentation { get; set; }

        /// <summary>
        /// How long a session created through this widget may sit idle before it is closed, in minutes.<br/>
        /// Applied to every session created through this widget connector, anonymous or signed-in, and reported as `tti_minutes` on those sessions.<br/>
        /// Set to 0 for sessions that never expire.<br/>
        /// Omit to use the platform default of 30 days.<br/>
        /// Default Value: 43200
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_tti_minutes")]
        public int? SessionTtiMinutes { get; set; }

        /// <summary>
        /// Agent output types included in the widget's end-user event projection; the final response is always visible.<br/>
        /// Applies to every session created through this widget connector, anonymous or signed-in.<br/>
        /// Omitted or empty reveals none.<br/>
        /// Default Value: []<br/>
        /// Example: [tool_calls]
        /// </summary>
        /// <example>[tool_calls]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("revealed_output_types")]
        public global::System.Collections.Generic.IList<global::Vectara.AgentOutputType>? RevealedOutputTypes { get; set; }

        /// <summary>
        /// Written into every session created through this widget connector, anonymous or signed-in, under `metadata.connector.&lt;connector_id&gt;` — namespaced by the connector's id, so connector-written values never collide with metadata from other writers and expressions can address the entry connector explicitly (e.g. `$.session.metadata.connector.con_abc123.instance`).<br/>
        /// Readable wherever session metadata is readable: instruction templates, `run_condition`, `session_enrichment` references, alias routing rules, and tool `argument_override` expressions.<br/>
        /// Not served by the public connector view and not returned on the end-user session object, though values reach the agent's context and may surface in its replies.<br/>
        /// Omitted or empty writes no session metadata.<br/>
        /// Default Value: {}<br/>
        /// Example: {"instance":"conversational-ai"}
        /// </summary>
        /// <example>{"instance":"conversational-ai"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_metadata")]
        public object? SessionMetadata { get; set; }

        /// <summary>
        /// Enables the widget's sign-in affordance and names the identity provider it authenticates users against.<br/>
        /// The host page supplies a token minted by the referenced trusted token issuer, and the widget presents it as the bearer credential on end-user session requests.<br/>
        /// The platform verifies the token by its `iss` claim against the globally-unique issuer registration — never against this connector — so the token stands on its own: it signs the caller in as an end user across the customer's aliases, not this widget's alone.<br/>
        /// The platform accepts the token when its signature verifies against the issuer's JWKS and it carries an `email` claim.<br/>
        /// The platform copies the claims listed in the issuer registration's `claims` onto each input the token sends, where the agent's tools read them as `inputs.user.latest.caller.claims`.<br/>
        /// The referenced registration must exist, or the connector write is rejected with `400`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_user_sign_in")]
        public global::Vectara.WidgetSignIn? EndUserSignIn { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="WidgetConnectorConfigurationVariant2" /> class.
        /// </summary>
        /// <param name="type">
        /// The type of connector configuration.<br/>
        /// Default Value: widget<br/>
        /// Example: widget
        /// </param>
        /// <param name="publicAccess">
        /// Whether the widget admits anonymous visitors. Gated alongside the connector's `enabled`: the widget admits anonymous visitors only while both are `true`. Independent of `status`.<br/>
        /// While `false`, the public connector view is still served, but anonymous session creation naming this connector is refused and sessions bound to it refuse anonymous access. Visitor ids themselves stay valid on the customer's other open widgets; visitor minting (`POST /v2/visitors`) refuses only when no widget of the customer admits anonymous visitors.<br/>
        /// Default Value: false<br/>
        /// Example: false
        /// </param>
        /// <param name="presentation">
        /// The presentation configuration the widget client renders — branding, palette, welcome content, suggested prompts.<br/>
        /// Free-form apart from the required `version` and the image checks below; the platform stores it verbatim, serves it back uninterpreted, and caps its total size.<br/>
        /// Null-valued keys are accepted but are omitted from responses.<br/>
        /// Served to anonymous visitors by the unauthenticated public connector view, so widget clients must treat every value as untrusted data.<br/>
        /// Schema validation of the payload lands with the first Altera release; `version` is what lets clients render older payloads once the shape evolves.<br/>
        /// `logo_url` and `launcher.icon_url` are validated when they hold a data URI, meaning a value whose scheme is `data:` in any letter case, once leading whitespace and all tab and newline characters are ignored. Such a value is accepted only if, unmodified, it starts exactly with `data:image/png;base64,` or `data:image/webp;base64,`, and the decoded image must be at most 16384 bytes and match the declared media type. Otherwise the create or update fails with `400`, and `field_errors` has an entry keyed `configuration.presentation.logo_url` or `configuration.presentation.launcher.icon_url`. The check runs only when a configuration is written; stored payloads are served unchanged.
        /// </param>
        /// <param name="allowedOrigins">
        /// Allowed browser origins. Entries must be unique.<br/>
        /// A non-empty list rejects unmatched `Origin` headers with `403`; requests without `Origin` are allowed.<br/>
        /// An empty list allows any origin.<br/>
        /// Example: [https://example.com, https://*.example.com]
        /// </param>
        /// <param name="sessionTtiMinutes">
        /// How long a session created through this widget may sit idle before it is closed, in minutes.<br/>
        /// Applied to every session created through this widget connector, anonymous or signed-in, and reported as `tti_minutes` on those sessions.<br/>
        /// Set to 0 for sessions that never expire.<br/>
        /// Omit to use the platform default of 30 days.<br/>
        /// Default Value: 43200
        /// </param>
        /// <param name="revealedOutputTypes">
        /// Agent output types included in the widget's end-user event projection; the final response is always visible.<br/>
        /// Applies to every session created through this widget connector, anonymous or signed-in.<br/>
        /// Omitted or empty reveals none.<br/>
        /// Default Value: []<br/>
        /// Example: [tool_calls]
        /// </param>
        /// <param name="sessionMetadata">
        /// Written into every session created through this widget connector, anonymous or signed-in, under `metadata.connector.&lt;connector_id&gt;` — namespaced by the connector's id, so connector-written values never collide with metadata from other writers and expressions can address the entry connector explicitly (e.g. `$.session.metadata.connector.con_abc123.instance`).<br/>
        /// Readable wherever session metadata is readable: instruction templates, `run_condition`, `session_enrichment` references, alias routing rules, and tool `argument_override` expressions.<br/>
        /// Not served by the public connector view and not returned on the end-user session object, though values reach the agent's context and may surface in its replies.<br/>
        /// Omitted or empty writes no session metadata.<br/>
        /// Default Value: {}<br/>
        /// Example: {"instance":"conversational-ai"}
        /// </param>
        /// <param name="endUserSignIn">
        /// Enables the widget's sign-in affordance and names the identity provider it authenticates users against.<br/>
        /// The host page supplies a token minted by the referenced trusted token issuer, and the widget presents it as the bearer credential on end-user session requests.<br/>
        /// The platform verifies the token by its `iss` claim against the globally-unique issuer registration — never against this connector — so the token stands on its own: it signs the caller in as an end user across the customer's aliases, not this widget's alone.<br/>
        /// The platform accepts the token when its signature verifies against the issuer's JWKS and it carries an `email` claim.<br/>
        /// The platform copies the claims listed in the issuer registration's `claims` onto each input the token sends, where the agent's tools read them as `inputs.user.latest.caller.claims`.<br/>
        /// The referenced registration must exist, or the connector write is rejected with `400`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public WidgetConnectorConfigurationVariant2(
            string type,
            bool publicAccess,
            global::Vectara.WidgetPresentation presentation,
            global::System.Collections.Generic.IList<string>? allowedOrigins,
            int? sessionTtiMinutes,
            global::System.Collections.Generic.IList<global::Vectara.AgentOutputType>? revealedOutputTypes,
            object? sessionMetadata,
            global::Vectara.WidgetSignIn? endUserSignIn)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.PublicAccess = publicAccess;
            this.AllowedOrigins = allowedOrigins;
            this.Presentation = presentation ?? throw new global::System.ArgumentNullException(nameof(presentation));
            this.SessionTtiMinutes = sessionTtiMinutes;
            this.RevealedOutputTypes = revealedOutputTypes;
            this.SessionMetadata = sessionMetadata;
            this.EndUserSignIn = endUserSignIn;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WidgetConnectorConfigurationVariant2" /> class.
        /// </summary>
        public WidgetConnectorConfigurationVariant2()
        {
        }

    }
}