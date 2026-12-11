#nullable enable

namespace Dust
{
    public partial interface IAnalyticsClient
    {
        /// <summary>
        /// Export consumption analytics<br/>
        /// Export per-call consumption analytics for the workspace identified by {wId}.<br/>
        /// Each row represents one unit of billed credit consumption (an LLM call, a tool call, a Frame App charge or an inference hook charge).<br/>
        /// Frame App charge rows leave the agent and message columns empty, and fill the user columns with the user the charge is billed to, empty for workspace pool charges.<br/>
        /// Inference hook charge rows fill the agent, message and conversation columns from the hook checkpoint the charge names, leave<br/>
        /// them empty when that message no longer exists, and leave the user and space columns empty.<br/>
        /// The `budgetGroupId` and `budgetGroupName` columns name the group budget the row's credits counted against,<br/>
        /// as recorded when they were charged. They are empty when the credits did not count against a group budget,<br/>
        /// and for an API key that is not an admin key and may not read that group's usage.<br/>
        /// The export can be filtered by various dimensions (agents, users, API keys, groups, models, tools, skills, sources, tags).<br/>
        /// The export is limited to a maximum of 30 days per request and times out after 10 seconds: reduce the time range<br/>
        /// or apply filters to reduce the number of rows if you encounter a timeout.<br/>
        /// Results are streamed, if an error occurs, an error message is appended and the stream is closed.<br/>
        /// An admin API key can export the whole workspace. Any other API key must filter on `groups`, and<br/>
        /// must be allowed to read the analytics of every group listed. The rows then cover the messages of<br/>
        /// the users who were members of those groups when the message was sent, and the `userGroupIds`<br/>
        /// and `userGroupNames` columns only list the requested groups. Frame App and inference hook charges are not<br/>
        /// indexed with a message, so a `groups` filtered export never includes them.
        /// </summary>
        /// <param name="wId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Dust.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> CreateWByWIdAnalyticsConsumptionExportAsync(
            string wId,

            global::Dust.CreateWAnalyticsConsumptionExportRequest request,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Export consumption analytics<br/>
        /// Export per-call consumption analytics for the workspace identified by {wId}.<br/>
        /// Each row represents one unit of billed credit consumption (an LLM call, a tool call, a Frame App charge or an inference hook charge).<br/>
        /// Frame App charge rows leave the agent and message columns empty, and fill the user columns with the user the charge is billed to, empty for workspace pool charges.<br/>
        /// Inference hook charge rows fill the agent, message and conversation columns from the hook checkpoint the charge names, leave<br/>
        /// them empty when that message no longer exists, and leave the user and space columns empty.<br/>
        /// The `budgetGroupId` and `budgetGroupName` columns name the group budget the row's credits counted against,<br/>
        /// as recorded when they were charged. They are empty when the credits did not count against a group budget,<br/>
        /// and for an API key that is not an admin key and may not read that group's usage.<br/>
        /// The export can be filtered by various dimensions (agents, users, API keys, groups, models, tools, skills, sources, tags).<br/>
        /// The export is limited to a maximum of 30 days per request and times out after 10 seconds: reduce the time range<br/>
        /// or apply filters to reduce the number of rows if you encounter a timeout.<br/>
        /// Results are streamed, if an error occurs, an error message is appended and the stream is closed.<br/>
        /// An admin API key can export the whole workspace. Any other API key must filter on `groups`, and<br/>
        /// must be allowed to read the analytics of every group listed. The rows then cover the messages of<br/>
        /// the users who were members of those groups when the message was sent, and the `userGroupIds`<br/>
        /// and `userGroupNames` columns only list the requested groups. Frame App and inference hook charges are not<br/>
        /// indexed with a message, so a `groups` filtered export never includes them.
        /// </summary>
        /// <param name="wId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Dust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Dust.AutoSDKHttpResponse<string>> CreateWByWIdAnalyticsConsumptionExportAsResponseAsync(
            string wId,

            global::Dust.CreateWAnalyticsConsumptionExportRequest request,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Export consumption analytics<br/>
        /// Export per-call consumption analytics for the workspace identified by {wId}.<br/>
        /// Each row represents one unit of billed credit consumption (an LLM call, a tool call, a Frame App charge or an inference hook charge).<br/>
        /// Frame App charge rows leave the agent and message columns empty, and fill the user columns with the user the charge is billed to, empty for workspace pool charges.<br/>
        /// Inference hook charge rows fill the agent, message and conversation columns from the hook checkpoint the charge names, leave<br/>
        /// them empty when that message no longer exists, and leave the user and space columns empty.<br/>
        /// The `budgetGroupId` and `budgetGroupName` columns name the group budget the row's credits counted against,<br/>
        /// as recorded when they were charged. They are empty when the credits did not count against a group budget,<br/>
        /// and for an API key that is not an admin key and may not read that group's usage.<br/>
        /// The export can be filtered by various dimensions (agents, users, API keys, groups, models, tools, skills, sources, tags).<br/>
        /// The export is limited to a maximum of 30 days per request and times out after 10 seconds: reduce the time range<br/>
        /// or apply filters to reduce the number of rows if you encounter a timeout.<br/>
        /// Results are streamed, if an error occurs, an error message is appended and the stream is closed.<br/>
        /// An admin API key can export the whole workspace. Any other API key must filter on `groups`, and<br/>
        /// must be allowed to read the analytics of every group listed. The rows then cover the messages of<br/>
        /// the users who were members of those groups when the message was sent, and the `userGroupIds`<br/>
        /// and `userGroupNames` columns only list the requested groups. Frame App and inference hook charges are not<br/>
        /// indexed with a message, so a `groups` filtered export never includes them.
        /// </summary>
        /// <param name="wId"></param>
        /// <param name="startDate">
        /// Start of the time range (inclusive), ISO 8601 datetime<br/>
        /// Example: 2026-01-01T00:00:00Z
        /// </param>
        /// <param name="endDate">
        /// End of the time range (exclusive), ISO 8601 datetime. Must be after startDate, at most 30 days apart.<br/>
        /// Example: 2026-01-15T00:00:00Z
        /// </param>
        /// <param name="format">
        /// Output format (defaults to csv)
        /// </param>
        /// <param name="csvDelimiter">
        /// Delimiter of the csv format (defaults to comma). `semicolon` is meant for Excel in<br/>
        /// locales where the comma is the decimal separator: the file is delimited with `;`<br/>
        /// and starts with a UTF-8 byte order mark. Cells and columns are otherwise the same,<br/>
        /// and cells holding a `;`, such as the lists of `userGroupIds`, are quoted. Not<br/>
        /// accepted with the ndjson format.
        /// </param>
        /// <param name="filter">
        /// Optional dimension filters. Each key maps to an array of string identifiers to include.<br/>
        /// Each value must be at most 256 characters. The total number of values across all dimensions must not exceed 500.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<string> CreateWByWIdAnalyticsConsumptionExportAsync(
            string wId,
            global::System.DateTime startDate,
            global::System.DateTime endDate,
            global::Dust.CreateWAnalyticsConsumptionExportRequestFormat? format = default,
            global::Dust.CreateWAnalyticsConsumptionExportRequestCsvDelimiter? csvDelimiter = default,
            global::Dust.CreateWAnalyticsConsumptionExportRequestFilter? filter = default,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}