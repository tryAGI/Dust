#nullable enable

namespace Dust
{
    public partial interface ISkillsClient
    {
        /// <summary>
        /// Import skills from uploaded files<br/>
        /// Imports skills from uploaded files or ZIP archives into the workspace.
        /// </summary>
        /// <param name="wId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Dust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Dust.CreateWSkillsResponse> CreateWByWIdSkillsAsync(
            string wId,

            global::Dust.CreateWSkillsRequest request,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Import skills from uploaded files<br/>
        /// Imports skills from uploaded files or ZIP archives into the workspace.
        /// </summary>
        /// <param name="wId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Dust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Dust.AutoSDKHttpResponse<global::Dust.CreateWSkillsResponse>> CreateWByWIdSkillsAsResponseAsync(
            string wId,

            global::Dust.CreateWSkillsRequest request,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Import skills from uploaded files<br/>
        /// Imports skills from uploaded files or ZIP archives into the workspace.
        /// </summary>
        /// <param name="wId"></param>
        /// <param name="files">
        /// Skill files or ZIP archives to import. Skill names must be at most 256 characters.
        /// </param>
        /// <param name="names">
        /// Optional skill names to import from the uploaded files.
        /// </param>
        /// <param name="onConflict">
        /// Strategy applied when a skill with the same name already exists in the workspace. error rejects the whole import, skip skips the skill and reports it in skipped, override updates the existing skill. Defaults to error.
        /// </param>
        /// <param name="editors">
        /// Editor email addresses to add to imported or updated skills. Editors must be active workspace members. Existing skills keep their current editors. Required when the import creates a skill and the request is authenticated with an API key, so that every new skill has at least one editor.
        /// </param>
        /// <param name="availability">
        /// Optional availability to apply to imported or updated skills. editors is unpublished, workspace_users is published, and users_and_agents is discoverable. New skills default to editors and existing skills keep their current availability when omitted.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Dust.CreateWSkillsResponse> CreateWByWIdSkillsAsync(
            string wId,
            global::System.Collections.Generic.IList<byte[]> files,
            global::System.Collections.Generic.IList<string>? names = default,
            global::Dust.CreateWSkillsRequestOnConflict? onConflict = default,
            global::System.Collections.Generic.IList<string>? editors = default,
            global::Dust.CreateWSkillsRequestAvailability? availability = default,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Import skills from uploaded files<br/>
        /// Imports skills from uploaded files or ZIP archives into the workspace.
        /// </summary>
        /// <param name="wId"></param>
        /// <param name="files">
        /// Skill files or ZIP archives to import. Skill names must be at most 256 characters.
        /// </param>
        /// <param name="filesFileNames">
        /// Optional file names to use for the multipart 'files' file parts.
        /// </param>
        /// <param name="names">
        /// Optional skill names to import from the uploaded files.
        /// </param>
        /// <param name="onConflict">
        /// Strategy applied when a skill with the same name already exists in the workspace. error rejects the whole import, skip skips the skill and reports it in skipped, override updates the existing skill. Defaults to error.
        /// </param>
        /// <param name="editors">
        /// Editor email addresses to add to imported or updated skills. Editors must be active workspace members. Existing skills keep their current editors. Required when the import creates a skill and the request is authenticated with an API key, so that every new skill has at least one editor.
        /// </param>
        /// <param name="availability">
        /// Optional availability to apply to imported or updated skills. editors is unpublished, workspace_users is published, and users_and_agents is discoverable. New skills default to editors and existing skills keep their current availability when omitted.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Dust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Dust.CreateWSkillsResponse> CreateWByWIdSkillsAsync(
            string wId,
            global::System.Collections.Generic.IReadOnlyList<global::System.IO.Stream> files,
            global::System.Collections.Generic.IReadOnlyList<string>? filesFileNames = default,
            global::System.Collections.Generic.IList<string>? names = default,
            global::Dust.CreateWSkillsRequestOnConflict? onConflict = default,
            global::System.Collections.Generic.IList<string>? editors = default,
            global::Dust.CreateWSkillsRequestAvailability? availability = default,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Import skills from uploaded files<br/>
        /// Imports skills from uploaded files or ZIP archives into the workspace.
        /// </summary>
        /// <param name="wId"></param>
        /// <param name="files">
        /// Skill files or ZIP archives to import. Skill names must be at most 256 characters.
        /// </param>
        /// <param name="filesFileNames">
        /// Optional file names to use for the multipart 'files' file parts.
        /// </param>
        /// <param name="names">
        /// Optional skill names to import from the uploaded files.
        /// </param>
        /// <param name="onConflict">
        /// Strategy applied when a skill with the same name already exists in the workspace. error rejects the whole import, skip skips the skill and reports it in skipped, override updates the existing skill. Defaults to error.
        /// </param>
        /// <param name="editors">
        /// Editor email addresses to add to imported or updated skills. Editors must be active workspace members. Existing skills keep their current editors. Required when the import creates a skill and the request is authenticated with an API key, so that every new skill has at least one editor.
        /// </param>
        /// <param name="availability">
        /// Optional availability to apply to imported or updated skills. editors is unpublished, workspace_users is published, and users_and_agents is discoverable. New skills default to editors and existing skills keep their current availability when omitted.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Dust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Dust.AutoSDKHttpResponse<global::Dust.CreateWSkillsResponse>> CreateWByWIdSkillsAsResponseAsync(
            string wId,
            global::System.Collections.Generic.IReadOnlyList<global::System.IO.Stream> files,
            global::System.Collections.Generic.IReadOnlyList<string>? filesFileNames = default,
            global::System.Collections.Generic.IList<string>? names = default,
            global::Dust.CreateWSkillsRequestOnConflict? onConflict = default,
            global::System.Collections.Generic.IList<string>? editors = default,
            global::Dust.CreateWSkillsRequestAvailability? availability = default,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Import skills from uploaded files<br/>
        /// Imports skills from uploaded files or ZIP archives into the workspace.
        /// </summary>
        /// <param name="wId"></param>
        /// <param name="files">
        /// The memory parts to send as multipart 'files' file parts without copying them into arrays. Keep them valid and unmodified until the call completes, including retries; they are resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filesFileNames">
        /// Optional file names to use for the multipart 'files' file parts.
        /// </param>
        /// <param name="names">
        /// Optional skill names to import from the uploaded files.
        /// </param>
        /// <param name="onConflict">
        /// Strategy applied when a skill with the same name already exists in the workspace. error rejects the whole import, skip skips the skill and reports it in skipped, override updates the existing skill. Defaults to error.
        /// </param>
        /// <param name="editors">
        /// Editor email addresses to add to imported or updated skills. Editors must be active workspace members. Existing skills keep their current editors. Required when the import creates a skill and the request is authenticated with an API key, so that every new skill has at least one editor.
        /// </param>
        /// <param name="availability">
        /// Optional availability to apply to imported or updated skills. editors is unpublished, workspace_users is published, and users_and_agents is discoverable. New skills default to editors and existing skills keep their current availability when omitted.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Dust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Dust.CreateWSkillsResponse> CreateWByWIdSkillsAsync(
            string wId,
            global::System.Collections.Generic.IReadOnlyList<global::System.ReadOnlyMemory<byte>> files,
            global::System.Collections.Generic.IReadOnlyList<string>? filesFileNames = default,
            global::System.Collections.Generic.IList<string>? names = default,
            global::Dust.CreateWSkillsRequestOnConflict? onConflict = default,
            global::System.Collections.Generic.IList<string>? editors = default,
            global::Dust.CreateWSkillsRequestAvailability? availability = default,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Import skills from uploaded files<br/>
        /// Imports skills from uploaded files or ZIP archives into the workspace.
        /// </summary>
        /// <param name="wId"></param>
        /// <param name="files">
        /// The sequence parts to send as multipart 'files' file parts without copying them into arrays. Keep them valid and unmodified until the call completes, including retries; they are resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="filesFileNames">
        /// Optional file names to use for the multipart 'files' file parts.
        /// </param>
        /// <param name="names">
        /// Optional skill names to import from the uploaded files.
        /// </param>
        /// <param name="onConflict">
        /// Strategy applied when a skill with the same name already exists in the workspace. error rejects the whole import, skip skips the skill and reports it in skipped, override updates the existing skill. Defaults to error.
        /// </param>
        /// <param name="editors">
        /// Editor email addresses to add to imported or updated skills. Editors must be active workspace members. Existing skills keep their current editors. Required when the import creates a skill and the request is authenticated with an API key, so that every new skill has at least one editor.
        /// </param>
        /// <param name="availability">
        /// Optional availability to apply to imported or updated skills. editors is unpublished, workspace_users is published, and users_and_agents is discoverable. New skills default to editors and existing skills keep their current availability when omitted.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Dust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Dust.CreateWSkillsResponse> CreateWByWIdSkillsAsync(
            string wId,
            global::System.Collections.Generic.IReadOnlyList<global::System.Buffers.ReadOnlySequence<byte>> files,
            global::System.Collections.Generic.IReadOnlyList<string>? filesFileNames = default,
            global::System.Collections.Generic.IList<string>? names = default,
            global::Dust.CreateWSkillsRequestOnConflict? onConflict = default,
            global::System.Collections.Generic.IList<string>? editors = default,
            global::Dust.CreateWSkillsRequestAvailability? availability = default,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}