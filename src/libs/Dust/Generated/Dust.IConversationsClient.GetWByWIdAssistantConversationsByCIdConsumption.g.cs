#nullable enable

namespace Dust
{
    public partial interface IConversationsClient
    {
        /// <summary>
        /// Get conversation consumption<br/>
        /// Get the same credit breakdown as the conversation consumption view for a conversation<br/>
        /// the caller can read. Returns the credits billed so far for every agent message, including<br/>
        /// superseded message versions, messages still running and accessible recursively spawned<br/>
        /// run-agent conversations.<br/>
        /// Details break down the bill of each billed message. They are null when no messages have<br/>
        /// positive billed credits, or when the bill of one message cannot be broken down, such as a<br/>
        /// message billed before breakdowns were available. Agent work and tool attributions<br/>
        /// partition the bill. Models and agents are alternative groupings of that bill, not additional charges. This endpoint does not return token counts<br/>
        /// or a cached-versus-uncached input breakdown.
        /// </summary>
        /// <param name="wId"></param>
        /// <param name="cId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Dust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Dust.ConversationConsumption> GetWByWIdAssistantConversationsByCIdConsumptionAsync(
            string wId,
            string cId,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get conversation consumption<br/>
        /// Get the same credit breakdown as the conversation consumption view for a conversation<br/>
        /// the caller can read. Returns the credits billed so far for every agent message, including<br/>
        /// superseded message versions, messages still running and accessible recursively spawned<br/>
        /// run-agent conversations.<br/>
        /// Details break down the bill of each billed message. They are null when no messages have<br/>
        /// positive billed credits, or when the bill of one message cannot be broken down, such as a<br/>
        /// message billed before breakdowns were available. Agent work and tool attributions<br/>
        /// partition the bill. Models and agents are alternative groupings of that bill, not additional charges. This endpoint does not return token counts<br/>
        /// or a cached-versus-uncached input breakdown.
        /// </summary>
        /// <param name="wId"></param>
        /// <param name="cId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Dust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Dust.AutoSDKHttpResponse<global::Dust.ConversationConsumption>> GetWByWIdAssistantConversationsByCIdConsumptionAsResponseAsync(
            string wId,
            string cId,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}