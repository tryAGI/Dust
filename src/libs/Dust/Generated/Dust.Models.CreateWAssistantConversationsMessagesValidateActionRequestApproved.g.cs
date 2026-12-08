
#nullable enable

namespace Dust
{
    /// <summary>
    /// Decision on the action. `always_approved` approves it and, when the tool allows it, stops asking for later calls of the same tool: any call for low-stake tools, only calls with the same approval-scoped argument values for medium-stake tools. For other tools it behaves like `approved`.
    /// </summary>
    public enum CreateWAssistantConversationsMessagesValidateActionRequestApproved
    {
        /// <summary>
        /// any call for low-stake tools, only calls with the same approval-scoped argument values for medium-stake tools. For other tools it behaves like `approved`.
        /// </summary>
        AlwaysApproved,
        /// <summary>
        /// any call for low-stake tools, only calls with the same approval-scoped argument values for medium-stake tools. For other tools it behaves like `approved`.
        /// </summary>
        Approved,
        /// <summary>
        ///
        /// </summary>
        Rejected,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateWAssistantConversationsMessagesValidateActionRequestApprovedExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateWAssistantConversationsMessagesValidateActionRequestApproved value)
        {
            return value switch
            {
                CreateWAssistantConversationsMessagesValidateActionRequestApproved.AlwaysApproved => "always_approved",
                CreateWAssistantConversationsMessagesValidateActionRequestApproved.Approved => "approved",
                CreateWAssistantConversationsMessagesValidateActionRequestApproved.Rejected => "rejected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateWAssistantConversationsMessagesValidateActionRequestApproved? ToEnum(string value)
        {
            return value switch
            {
                "always_approved" => CreateWAssistantConversationsMessagesValidateActionRequestApproved.AlwaysApproved,
                "approved" => CreateWAssistantConversationsMessagesValidateActionRequestApproved.Approved,
                "rejected" => CreateWAssistantConversationsMessagesValidateActionRequestApproved.Rejected,
                _ => null,
            };
        }
    }
}