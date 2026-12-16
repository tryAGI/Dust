#nullable enable

namespace Dust
{
    public partial interface IAgentsClient
    {
        /// <summary>
        /// Change who can access an agent<br/>
        /// Give members and groups of the workspace a role on the agent identified by {sId}, or remove their access with `none`. Members and groups not listed keep their role. Requires a workspace admin API key, or an access token of a workspace admin. The `reader` role requires explicit agent sharing to be enabled on the workspace.
        /// </summary>
        /// <param name="wId"></param>
        /// <param name="sId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Dust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Dust.ResourceAccessResponse> EditWByWIdAssistantAgentConfigurationsBySIdAccessAsync(
            string wId,
            string sId,

            global::Dust.PatchWAssistantAgentConfigurationsAccessRequest request,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Change who can access an agent<br/>
        /// Give members and groups of the workspace a role on the agent identified by {sId}, or remove their access with `none`. Members and groups not listed keep their role. Requires a workspace admin API key, or an access token of a workspace admin. The `reader` role requires explicit agent sharing to be enabled on the workspace.
        /// </summary>
        /// <param name="wId"></param>
        /// <param name="sId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Dust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Dust.AutoSDKHttpResponse<global::Dust.ResourceAccessResponse>> EditWByWIdAssistantAgentConfigurationsBySIdAccessAsResponseAsync(
            string wId,
            string sId,

            global::Dust.PatchWAssistantAgentConfigurationsAccessRequest request,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Change who can access an agent<br/>
        /// Give members and groups of the workspace a role on the agent identified by {sId}, or remove their access with `none`. Members and groups not listed keep their role. Requires a workspace admin API key, or an access token of a workspace admin. The `reader` role requires explicit agent sharing to be enabled on the workspace.
        /// </summary>
        /// <param name="wId"></param>
        /// <param name="sId"></param>
        /// <param name="changes"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Dust.ResourceAccessResponse> EditWByWIdAssistantAgentConfigurationsBySIdAccessAsync(
            string wId,
            string sId,
            global::System.Collections.Generic.IList<global::Dust.ResourceAccessChange> changes,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}