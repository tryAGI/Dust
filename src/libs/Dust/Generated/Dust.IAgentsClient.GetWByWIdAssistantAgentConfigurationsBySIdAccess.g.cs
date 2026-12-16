#nullable enable

namespace Dust
{
    public partial interface IAgentsClient
    {
        /// <summary>
        /// Get who can access an agent<br/>
        /// List the members and groups of the workspace that edit the agent identified by {sId}, and, when explicit agent sharing is enabled on the workspace, those it is shared with as readers. Requires a workspace admin API key, or an access token of a workspace admin.
        /// </summary>
        /// <param name="wId"></param>
        /// <param name="sId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Dust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Dust.ResourceAccessResponse> GetWByWIdAssistantAgentConfigurationsBySIdAccessAsync(
            string wId,
            string sId,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get who can access an agent<br/>
        /// List the members and groups of the workspace that edit the agent identified by {sId}, and, when explicit agent sharing is enabled on the workspace, those it is shared with as readers. Requires a workspace admin API key, or an access token of a workspace admin.
        /// </summary>
        /// <param name="wId"></param>
        /// <param name="sId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Dust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Dust.AutoSDKHttpResponse<global::Dust.ResourceAccessResponse>> GetWByWIdAssistantAgentConfigurationsBySIdAccessAsResponseAsync(
            string wId,
            string sId,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}