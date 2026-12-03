
#nullable enable

namespace Vectara
{
    /// <summary>
    /// Partial update of a widget connector's configuration: an omitted field keeps its stored value; `presentation` is replaced whole when supplied.
    /// </summary>
    public sealed partial class UpdateWidgetConnectorConfiguration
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
        /// Whether the widget admits anonymous visitors. Omitted leaves the current value unchanged.<br/>
        /// Setting it to `false` closes the widget to anonymous visitors: anonymous session creation naming it is refused, and sessions bound to it refuse anonymous access. Visitor ids themselves stay valid on the customer's other open widgets. The change takes effect within a few seconds.<br/>
        /// Gates anonymous admission only; authenticated callers presenting this connector are governed by `enabled`.<br/>
        /// Example: false
        /// </summary>
        /// <example>false</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("public_access")]
        public bool? PublicAccess { get; set; }

        /// <summary>
        /// Allowed browser origins. Entries must be unique.<br/>
        /// A non-empty list rejects unmatched `Origin` headers with `403`; requests without `Origin` are allowed.<br/>
        /// Omitted preserves the current list. Set to null or an empty array to clear. Null entries are rejected.<br/>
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
        public global::Vectara.WidgetPresentation? Presentation { get; set; }

        /// <summary>
        /// How long a session created through this widget may sit idle before it is closed, in minutes. Set to 0 for sessions that never expire.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_tti_minutes")]
        public int? SessionTtiMinutes { get; set; }

        /// <summary>
        /// Agent output types included in the widget's end-user event projection; the final response is always visible.<br/>
        /// Example: [tool_calls]
        /// </summary>
        /// <example>[tool_calls]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("revealed_output_types")]
        public global::System.Collections.Generic.IList<global::Vectara.AgentOutputType>? RevealedOutputTypes { get; set; }

        /// <summary>
        /// Written into every session created through this widget connector, under `metadata.connector.&lt;connector_id&gt;`.<br/>
        /// Example: {"instance":"conversational-ai"}
        /// </summary>
        /// <example>{"instance":"conversational-ai"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_metadata")]
        public object? SessionMetadata { get; set; }

        /// <summary>
        /// The sign-in to apply. Omitted leaves the current sign-in unchanged, and `null` removes it so the widget no longer offers sign-in.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_user_sign_in")]
        public global::Vectara.WidgetSignIn? EndUserSignIn { get; set; }

        /// <summary>
        /// Present on the read view for consistency with other connector types; widget connectors ignore it and control end-user visibility through `revealed_output_types`. Accepted on update so a read-modify-write round trip is not rejected.<br/>
        /// Example: [tool_calls]
        /// </summary>
        /// <example>[tool_calls]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("hidden_output_types")]
        public global::System.Collections.Generic.IList<global::Vectara.AgentOutputType>? HiddenOutputTypes { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateWidgetConnectorConfiguration" /> class.
        /// </summary>
        /// <param name="type">
        /// The type of connector configuration.<br/>
        /// Default Value: widget<br/>
        /// Example: widget
        /// </param>
        /// <param name="publicAccess">
        /// Whether the widget admits anonymous visitors. Omitted leaves the current value unchanged.<br/>
        /// Setting it to `false` closes the widget to anonymous visitors: anonymous session creation naming it is refused, and sessions bound to it refuse anonymous access. Visitor ids themselves stay valid on the customer's other open widgets. The change takes effect within a few seconds.<br/>
        /// Gates anonymous admission only; authenticated callers presenting this connector are governed by `enabled`.<br/>
        /// Example: false
        /// </param>
        /// <param name="allowedOrigins">
        /// Allowed browser origins. Entries must be unique.<br/>
        /// A non-empty list rejects unmatched `Origin` headers with `403`; requests without `Origin` are allowed.<br/>
        /// Omitted preserves the current list. Set to null or an empty array to clear. Null entries are rejected.<br/>
        /// Example: [https://example.com, https://*.example.com]
        /// </param>
        /// <param name="presentation">
        /// The presentation configuration the widget client renders — branding, palette, welcome content, suggested prompts.<br/>
        /// Free-form apart from the required `version` and the image checks below; the platform stores it verbatim, serves it back uninterpreted, and caps its total size.<br/>
        /// Null-valued keys are accepted but are omitted from responses.<br/>
        /// Served to anonymous visitors by the unauthenticated public connector view, so widget clients must treat every value as untrusted data.<br/>
        /// Schema validation of the payload lands with the first Altera release; `version` is what lets clients render older payloads once the shape evolves.<br/>
        /// `logo_url` and `launcher.icon_url` are validated when they hold a data URI, meaning a value whose scheme is `data:` in any letter case, once leading whitespace and all tab and newline characters are ignored. Such a value is accepted only if, unmodified, it starts exactly with `data:image/png;base64,` or `data:image/webp;base64,`, and the decoded image must be at most 16384 bytes and match the declared media type. Otherwise the create or update fails with `400`, and `field_errors` has an entry keyed `configuration.presentation.logo_url` or `configuration.presentation.launcher.icon_url`. The check runs only when a configuration is written; stored payloads are served unchanged.
        /// </param>
        /// <param name="sessionTtiMinutes">
        /// How long a session created through this widget may sit idle before it is closed, in minutes. Set to 0 for sessions that never expire.
        /// </param>
        /// <param name="revealedOutputTypes">
        /// Agent output types included in the widget's end-user event projection; the final response is always visible.<br/>
        /// Example: [tool_calls]
        /// </param>
        /// <param name="sessionMetadata">
        /// Written into every session created through this widget connector, under `metadata.connector.&lt;connector_id&gt;`.<br/>
        /// Example: {"instance":"conversational-ai"}
        /// </param>
        /// <param name="endUserSignIn">
        /// The sign-in to apply. Omitted leaves the current sign-in unchanged, and `null` removes it so the widget no longer offers sign-in.
        /// </param>
        /// <param name="hiddenOutputTypes">
        /// Present on the read view for consistency with other connector types; widget connectors ignore it and control end-user visibility through `revealed_output_types`. Accepted on update so a read-modify-write round trip is not rejected.<br/>
        /// Example: [tool_calls]
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateWidgetConnectorConfiguration(
            string type,
            bool? publicAccess,
            global::System.Collections.Generic.IList<string>? allowedOrigins,
            global::Vectara.WidgetPresentation? presentation,
            int? sessionTtiMinutes,
            global::System.Collections.Generic.IList<global::Vectara.AgentOutputType>? revealedOutputTypes,
            object? sessionMetadata,
            global::Vectara.WidgetSignIn? endUserSignIn,
            global::System.Collections.Generic.IList<global::Vectara.AgentOutputType>? hiddenOutputTypes)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.PublicAccess = publicAccess;
            this.AllowedOrigins = allowedOrigins;
            this.Presentation = presentation;
            this.SessionTtiMinutes = sessionTtiMinutes;
            this.RevealedOutputTypes = revealedOutputTypes;
            this.SessionMetadata = sessionMetadata;
            this.EndUserSignIn = endUserSignIn;
            this.HiddenOutputTypes = hiddenOutputTypes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateWidgetConnectorConfiguration" /> class.
        /// </summary>
        public UpdateWidgetConnectorConfiguration()
        {
        }

    }
}