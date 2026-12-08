#nullable enable

namespace Dust
{
    public partial interface IConversationsClient
    {
        /// <summary>
        /// Validate an action in a conversation message<br/>
        /// Approves or rejects an action taken in a specific message in a conversation
        /// </summary>
        /// <param name="wId"></param>
        /// <param name="cId"></param>
        /// <param name="mId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Dust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Dust.CreateWAssistantConversationsMessagesValidateActionResponse> CreateWByWIdAssistantConversationsByCIdMessagesByMIdValidateActionAsync(
            string wId,
            string cId,
            string mId,

            global::Dust.CreateWAssistantConversationsMessagesValidateActionRequest request,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Validate an action in a conversation message<br/>
        /// Approves or rejects an action taken in a specific message in a conversation
        /// </summary>
        /// <param name="wId"></param>
        /// <param name="cId"></param>
        /// <param name="mId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Dust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Dust.AutoSDKHttpResponse<global::Dust.CreateWAssistantConversationsMessagesValidateActionResponse>> CreateWByWIdAssistantConversationsByCIdMessagesByMIdValidateActionAsResponseAsync(
            string wId,
            string cId,
            string mId,

            global::Dust.CreateWAssistantConversationsMessagesValidateActionRequest request,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Validate an action in a conversation message<br/>
        /// Approves or rejects an action taken in a specific message in a conversation
        /// </summary>
        /// <param name="wId"></param>
        /// <param name="cId"></param>
        /// <param name="mId"></param>
        /// <param name="actionId">
        /// ID of the action to validate
        /// </param>
        /// <param name="approved">
        /// Decision on the action. `always_approved` approves it and, when the tool allows it, stops asking for later calls of the same tool: any call for low-stake tools, only calls with the same approval-scoped argument values for medium-stake tools. For other tools it behaves like `approved`.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Dust.CreateWAssistantConversationsMessagesValidateActionResponse> CreateWByWIdAssistantConversationsByCIdMessagesByMIdValidateActionAsync(
            string wId,
            string cId,
            string mId,
            string actionId,
            global::Dust.CreateWAssistantConversationsMessagesValidateActionRequestApproved approved,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}