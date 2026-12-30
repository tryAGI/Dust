#nullable enable

namespace Dust
{
    public partial interface IAnalyticsClient
    {
        /// <summary>
        /// Export the credit top-ups history<br/>
        /// Export the credit top-ups history of the workspace identified by {wId} in CSV format, as shown<br/>
        /// in Admin &gt; Credits &gt; Top-ups history: purchased credits, free credits, coupon credits and<br/>
        /// credits granted by Dust. Expired top-ups are included, future ones are not.
        /// </summary>
        /// <param name="wId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Dust.ApiException"></exception>
        global::System.Threading.Tasks.Task<string> GetWByWIdCreditsTopUpsExportAsync(
            string wId,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Export the credit top-ups history<br/>
        /// Export the credit top-ups history of the workspace identified by {wId} in CSV format, as shown<br/>
        /// in Admin &gt; Credits &gt; Top-ups history: purchased credits, free credits, coupon credits and<br/>
        /// credits granted by Dust. Expired top-ups are included, future ones are not.
        /// </summary>
        /// <param name="wId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Dust.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Dust.AutoSDKHttpResponse<string>> GetWByWIdCreditsTopUpsExportAsResponseAsync(
            string wId,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}