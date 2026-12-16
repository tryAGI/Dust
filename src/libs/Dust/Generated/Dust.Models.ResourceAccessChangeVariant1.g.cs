
#nullable enable

namespace Dust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ResourceAccessChangeVariant1
    {
        /// <summary>
        /// Email of a member of the workspace<br/>
        /// Example: jane@example.com
        /// </summary>
        /// <example>jane@example.com</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Email { get; set; }

        /// <summary>
        /// The role to give, or `none` to remove access. `reader` requires explicit sharing of agents and skills to be enabled on the workspace.<br/>
        /// Example: editor
        /// </summary>
        /// <example>editor</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("role")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Dust.JsonConverters.ResourceAccessChangeVariant1RoleJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Dust.ResourceAccessChangeVariant1Role Role { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceAccessChangeVariant1" /> class.
        /// </summary>
        /// <param name="email">
        /// Email of a member of the workspace<br/>
        /// Example: jane@example.com
        /// </param>
        /// <param name="role">
        /// The role to give, or `none` to remove access. `reader` requires explicit sharing of agents and skills to be enabled on the workspace.<br/>
        /// Example: editor
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ResourceAccessChangeVariant1(
            string email,
            global::Dust.ResourceAccessChangeVariant1Role role)
        {
            this.Email = email ?? throw new global::System.ArgumentNullException(nameof(email));
            this.Role = role;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceAccessChangeVariant1" /> class.
        /// </summary>
        public ResourceAccessChangeVariant1()
        {
        }

    }
}