#nullable enable

namespace Dust
{
    public partial interface ISkillsClient
    {
        /// <summary>
        /// Get who can access a skill<br/>
        /// List the members and groups of the workspace that edit the skill identified by {skillId}, and, when explicit sharing of agents and skills is enabled on the workspace, those it is shared with as readers. Requires a workspace admin API key, or an access token of a workspace admin.
        /// </summary>
        /// <param name="wId"></param>
        /// <param name="skillId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Dust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Dust.ResourceAccessResponse> GetWByWIdSkillsBySkillIdAccessAsync(
            string wId,
            string skillId,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get who can access a skill<br/>
        /// List the members and groups of the workspace that edit the skill identified by {skillId}, and, when explicit sharing of agents and skills is enabled on the workspace, those it is shared with as readers. Requires a workspace admin API key, or an access token of a workspace admin.
        /// </summary>
        /// <param name="wId"></param>
        /// <param name="skillId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Dust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Dust.AutoSDKHttpResponse<global::Dust.ResourceAccessResponse>> GetWByWIdSkillsBySkillIdAccessAsResponseAsync(
            string wId,
            string skillId,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}