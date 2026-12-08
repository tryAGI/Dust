
#nullable enable

namespace Dust
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateWAssistantConversationsMessagesValidateActionRequest
    {
        /// <summary>
        /// ID of the action to validate
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("actionId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ActionId { get; set; }

        /// <summary>
        /// Decision on the action. `always_approved` approves it and, when the tool allows it, stops asking for later calls of the same tool: any call for low-stake tools, only calls with the same approval-scoped argument values for medium-stake tools. For other tools it behaves like `approved`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("approved")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Dust.JsonConverters.CreateWAssistantConversationsMessagesValidateActionRequestApprovedJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Dust.CreateWAssistantConversationsMessagesValidateActionRequestApproved Approved { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateWAssistantConversationsMessagesValidateActionRequest" /> class.
        /// </summary>
        /// <param name="actionId">
        /// ID of the action to validate
        /// </param>
        /// <param name="approved">
        /// Decision on the action. `always_approved` approves it and, when the tool allows it, stops asking for later calls of the same tool: any call for low-stake tools, only calls with the same approval-scoped argument values for medium-stake tools. For other tools it behaves like `approved`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateWAssistantConversationsMessagesValidateActionRequest(
            string actionId,
            global::Dust.CreateWAssistantConversationsMessagesValidateActionRequestApproved approved)
        {
            this.ActionId = actionId ?? throw new global::System.ArgumentNullException(nameof(actionId));
            this.Approved = approved;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateWAssistantConversationsMessagesValidateActionRequest" /> class.
        /// </summary>
        public CreateWAssistantConversationsMessagesValidateActionRequest()
        {
        }

    }
}