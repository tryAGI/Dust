
#nullable enable

namespace Dust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResourceAccessResponse
    {
        /// <summary>
        /// Who can access an agent or a skill. Each member and group appears once, under its role. `readers` and `readerGroups` are empty unless explicit sharing of agents and skills is enabled on the workspace.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("access")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Dust.ResourceAccessResponseAccess Access { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceAccessResponse" /> class.
        /// </summary>
        /// <param name="access">
        /// Who can access an agent or a skill. Each member and group appears once, under its role. `readers` and `readerGroups` are empty unless explicit sharing of agents and skills is enabled on the workspace.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResourceAccessResponse(
            global::Dust.ResourceAccessResponseAccess access)
        {
            this.Access = access ?? throw new global::System.ArgumentNullException(nameof(access));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceAccessResponse" /> class.
        /// </summary>
        public ResourceAccessResponse()
        {
        }

    }
}