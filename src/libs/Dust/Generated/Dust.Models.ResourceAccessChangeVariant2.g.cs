
#nullable enable

namespace Dust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResourceAccessChangeVariant2
    {
        /// <summary>
        /// Exact name of a group of the workspace, such as "Workspace" for all its members (`reader` only)<br/>
        /// Example: Engineering
        /// </summary>
        /// <example>Engineering</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("groupName")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string GroupName { get; set; }

        /// <summary>
        /// The role to give, or `none` to remove access. `reader` requires explicit sharing of agents and skills to be enabled on the workspace.<br/>
        /// Example: reader
        /// </summary>
        /// <example>reader</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Dust.JsonConverters.ResourceAccessChangeVariant2RoleJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Dust.ResourceAccessChangeVariant2Role Role { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceAccessChangeVariant2" /> class.
        /// </summary>
        /// <param name="groupName">
        /// Exact name of a group of the workspace, such as "Workspace" for all its members (`reader` only)<br/>
        /// Example: Engineering
        /// </param>
        /// <param name="role">
        /// The role to give, or `none` to remove access. `reader` requires explicit sharing of agents and skills to be enabled on the workspace.<br/>
        /// Example: reader
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResourceAccessChangeVariant2(
            string groupName,
            global::Dust.ResourceAccessChangeVariant2Role role)
        {
            this.GroupName = groupName ?? throw new global::System.ArgumentNullException(nameof(groupName));
            this.Role = role;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceAccessChangeVariant2" /> class.
        /// </summary>
        public ResourceAccessChangeVariant2()
        {
        }

    }
}