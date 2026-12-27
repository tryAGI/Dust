
#nullable enable

namespace Dust
{
    public partial class AnalyticsClient
    {

        private static readonly global::Dust.AutoSDKServer[] s_CreateWByWIdAnalyticsConsumptionExportServers = new global::Dust.AutoSDKServer[]
        {            new global::Dust.AutoSDKServer(
                id: "https-dust-tt",
                name: "Dust.tt API (us-central1)",
                url: "https://dust.tt/",
                description: "Dust.tt API (us-central1)"),
            new global::Dust.AutoSDKServer(
                id: "https-eu-dust-tt",
                name: "Dust.tt API (europe-west1)",
                url: "https://eu.dust.tt/",
                description: "Dust.tt API (europe-west1)"),
        };


        private static readonly global::Dust.EndPointSecurityRequirement s_CreateWByWIdAnalyticsConsumptionExportSecurityRequirement0 =
            new global::Dust.EndPointSecurityRequirement
            {
                Authorizations = new global::Dust.EndPointAuthorizationRequirement[]
                {                    new global::Dust.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "BearerAuth",
                        Location = "Header",
                        Name = "Bearer",
                        FriendlyName = "Bearer",
                    },
                },
            };
        private static readonly global::Dust.EndPointSecurityRequirement[] s_CreateWByWIdAnalyticsConsumptionExportSecurityRequirements =
            new global::Dust.EndPointSecurityRequirement[]
            {                s_CreateWByWIdAnalyticsConsumptionExportSecurityRequirement0,
            };
        partial void PrepareCreateWByWIdAnalyticsConsumptionExportArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string wId,
            global::Dust.CreateWAnalyticsConsumptionExportRequest request);
        partial void PrepareCreateWByWIdAnalyticsConsumptionExportRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string wId,
            global::Dust.CreateWAnalyticsConsumptionExportRequest request);
        partial void ProcessCreateWByWIdAnalyticsConsumptionExportResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessCreateWByWIdAnalyticsConsumptionExportResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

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
        public async global::System.Threading.Tasks.Task<string> CreateWByWIdAnalyticsConsumptionExportAsync(
            string wId,

            global::Dust.CreateWAnalyticsConsumptionExportRequest request,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await CreateWByWIdAnalyticsConsumptionExportAsResponseAsync(
                wId: wId,

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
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
        public async global::System.Threading.Tasks.Task<global::Dust.AutoSDKHttpResponse<string>> CreateWByWIdAnalyticsConsumptionExportAsResponseAsync(
            string wId,

            global::Dust.CreateWAnalyticsConsumptionExportRequest request,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareCreateWByWIdAnalyticsConsumptionExportArguments(
                httpClient: HttpClient,
                wId: ref wId,
                request: request);


            var __authorizations = global::Dust.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_CreateWByWIdAnalyticsConsumptionExportSecurityRequirements,
                operationName: "CreateWByWIdAnalyticsConsumptionExportAsync");

            using var __timeoutCancellationTokenSource = global::Dust.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::Dust.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::Dust.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::Dust.PathBuilder(
                                path: $"/api/v1/w/{wId}/analytics/consumption/export",
                                baseUri: ResolveBaseUri(
                                servers: s_CreateWByWIdAnalyticsConsumptionExportServers,
                                defaultBaseUrl: "https://dust.tt/"));
                            var __path = __pathBuilder.ToString();
                __path = global::Dust.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

                __httpRequest.Headers.TryAddWithoutValidation(
                    "Accept",
                    "text/csv");

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }
                            var __httpRequestContentBody = request.ToJson(JsonSerializerContext);
                            var __httpRequestContent = new global::System.Net.Http.StringContent(
                                content: __httpRequestContentBody,
                                encoding: global::System.Text.Encoding.UTF8,
                                mediaType: "application/json");
                            __httpRequest.Content = __httpRequestContent;
                global::Dust.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareCreateWByWIdAnalyticsConsumptionExportRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    wId: wId,
                    request: request);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::Dust.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::Dust.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "createWByWIdAnalyticsConsumptionExport",
                                methodName: "CreateWByWIdAnalyticsConsumptionExportAsync",
                                pathTemplate: "$\"/api/v1/w/{wId}/analytics/consumption/export\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::Dust.AutoSDKRequestOptionsSupport.GetCompletionOption(clientOptions: Options, requestOptions: requestOptions, fallbackValue: global::System.Net.Http.HttpCompletionOption.ResponseContentRead),
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::Dust.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::Dust.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Dust.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "createWByWIdAnalyticsConsumptionExport",
                                methodName: "CreateWByWIdAnalyticsConsumptionExportAsync",
                                pathTemplate: "$\"/api/v1/w/{wId}/analytics/consumption/export\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::Dust.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        (requestOptions?.OnResponseHeadersAsync is not null ||
                         Options.OnResponseHeadersAsync is not null))
                    {
                        try
                        {
                            await global::Dust.AutoSDKRequestOptionsSupport.OnResponseHeadersAsync(
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                response: __response,
                                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        }
                        catch
                        {
                            __response.Dispose();
                            __response = null;
                            throw;
                        }
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::Dust.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::Dust.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::Dust.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Dust.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "createWByWIdAnalyticsConsumptionExport",
                                methodName: "CreateWByWIdAnalyticsConsumptionExportAsync",
                                pathTemplate: "$\"/api/v1/w/{wId}/analytics/consumption/export\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::Dust.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessCreateWByWIdAnalyticsConsumptionExportResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::Dust.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::Dust.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "createWByWIdAnalyticsConsumptionExport",
                                methodName: "CreateWByWIdAnalyticsConsumptionExportAsync",
                                pathTemplate: "$\"/api/v1/w/{wId}/analytics/consumption/export\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::Dust.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::Dust.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "createWByWIdAnalyticsConsumptionExport",
                                methodName: "CreateWByWIdAnalyticsConsumptionExportAsync",
                                pathTemplate: "$\"/api/v1/w/{wId}/analytics/consumption/export\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest ?? throw new global::System.InvalidOperationException("The HTTP request was not created before invoking a request hook."),
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            //
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::Dust.ApiException.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_400 is { Length: > 0 } ? __content_400 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_400,
                                    responseBody: __content_400,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            //
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::Dust.ApiException.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_403 is { Length: > 0 } ? __content_403 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_403,
                                    responseBody: __content_403,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            //
                            if ((int)__response.StatusCode == 429)
                            {
                                string? __content_429 = null;
                                global::System.Exception? __exception_429 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        __content_429 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_429 = __ex;
                                }


                                throw global::Dust.ApiException.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_429 is { Length: > 0 } ? __content_429 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_429,
                                    responseBody: __content_429,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            //
                            if ((int)__response.StatusCode == 500)
                            {
                                string? __content_500 = null;
                                global::System.Exception? __exception_500 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                    else
                                    {
                                        __content_500 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_500 = __ex;
                                }


                                throw global::Dust.ApiException.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_500 is { Length: > 0 } ? __content_500 : __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_500,
                                    responseBody: __content_500,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessCreateWByWIdAnalyticsConsumptionExportResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    return new global::Dust.AutoSDKHttpResponse<string>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Dust.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __content);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::Dust.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    return new global::Dust.AutoSDKHttpResponse<string>(
                                        statusCode: __response.StatusCode,
                                        headers: global::Dust.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __content);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::Dust.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content is { Length: > 0 } ? __content : __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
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
        public async global::System.Threading.Tasks.Task<string> CreateWByWIdAnalyticsConsumptionExportAsync(
            string wId,
            global::System.DateTime startDate,
            global::System.DateTime endDate,
            global::Dust.CreateWAnalyticsConsumptionExportRequestFormat? format = default,
            global::Dust.CreateWAnalyticsConsumptionExportRequestCsvDelimiter? csvDelimiter = default,
            global::Dust.CreateWAnalyticsConsumptionExportRequestFilter? filter = default,
            global::Dust.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::Dust.CreateWAnalyticsConsumptionExportRequest
            {
                StartDate = startDate,
                EndDate = endDate,
                Format = format,
                CsvDelimiter = csvDelimiter,
                Filter = filter,
            };

            return await CreateWByWIdAnalyticsConsumptionExportAsync(
                wId: wId,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}