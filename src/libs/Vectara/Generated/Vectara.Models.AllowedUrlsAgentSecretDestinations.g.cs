
#nullable enable

namespace Vectara
{
    /// <summary>
    /// A tool sends the secret only to a URL whose scheme, host and port equal those of one of `urls` and whose path is that URL's<br/>
    /// path or continues it after a `/`; any other target fails the tool call before anything is sent.
    /// </summary>
    public sealed partial class AllowedUrlsAgentSecretDestinations
    {
        /// <summary>
        /// Discriminator selecting the kind of destinations. Always `allowed_urls`.<br/>
        /// Default Value: allowed_urls<br/>
        /// Example: allowed_urls
        /// </summary>
        /// <default>"allowed_urls"</default>
        /// <example>allowed_urls</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; } = "allowed_urls";

        /// <summary>
        /// The URLs a tool may send the secret to. Each must be an absolute `https` URL; `http` is accepted only for a loopback host or<br/>
        /// a URL under this deployment's own API base URL.<br/>
        /// Example: [https://kube.example.com]
        /// </summary>
        /// <example>[https://kube.example.com]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("urls")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Urls { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AllowedUrlsAgentSecretDestinations" /> class.
        /// </summary>
        /// <param name="type">
        /// Discriminator selecting the kind of destinations. Always `allowed_urls`.<br/>
        /// Default Value: allowed_urls<br/>
        /// Example: allowed_urls
        /// </param>
        /// <param name="urls">
        /// The URLs a tool may send the secret to. Each must be an absolute `https` URL; `http` is accepted only for a loopback host or<br/>
        /// a URL under this deployment's own API base URL.<br/>
        /// Example: [https://kube.example.com]
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AllowedUrlsAgentSecretDestinations(
            string type,
            global::System.Collections.Generic.IList<string> urls)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Urls = urls ?? throw new global::System.ArgumentNullException(nameof(urls));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AllowedUrlsAgentSecretDestinations" /> class.
        /// </summary>
        public AllowedUrlsAgentSecretDestinations()
        {
        }

    }
}