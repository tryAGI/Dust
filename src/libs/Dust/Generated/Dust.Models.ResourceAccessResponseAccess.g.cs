
#nullable enable

namespace Dust
{
    /// <summary>
    /// Who can access an agent or a skill. Each member and group appears once, under its role. `readers` and `readerGroups` are empty unless explicit sharing of agents and skills is enabled on the workspace.
    /// </summary>
    public sealed partial class ResourceAccessResponseAccess
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("editors")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Dust.ResourceAccessUser> Editors { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("editorGroups")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Dust.ResourceAccessGroup> EditorGroups { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("readers")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Dust.ResourceAccessUser> Readers { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("readerGroups")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Dust.ResourceAccessGroup> ReaderGroups { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceAccessResponseAccess" /> class.
        /// </summary>
        /// <param name="editors"></param>
        /// <param name="editorGroups"></param>
        /// <param name="readers"></param>
        /// <param name="readerGroups"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResourceAccessResponseAccess(
            global::System.Collections.Generic.IList<global::Dust.ResourceAccessUser> editors,
            global::System.Collections.Generic.IList<global::Dust.ResourceAccessGroup> editorGroups,
            global::System.Collections.Generic.IList<global::Dust.ResourceAccessUser> readers,
            global::System.Collections.Generic.IList<global::Dust.ResourceAccessGroup> readerGroups)
        {
            this.Editors = editors ?? throw new global::System.ArgumentNullException(nameof(editors));
            this.EditorGroups = editorGroups ?? throw new global::System.ArgumentNullException(nameof(editorGroups));
            this.Readers = readers ?? throw new global::System.ArgumentNullException(nameof(readers));
            this.ReaderGroups = readerGroups ?? throw new global::System.ArgumentNullException(nameof(readerGroups));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceAccessResponseAccess" /> class.
        /// </summary>
        public ResourceAccessResponseAccess()
        {
        }

    }
}