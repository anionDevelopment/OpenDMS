using GRYLibrary.Core.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Primitives;
using Microsoft.Net.Http.Headers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace OpenDMSBackend.Core.MCP
{
    /// <inheritdoc cref="IControllerActionCaller"/>
    public partial class ControllerActionCaller : IControllerActionCaller
    {
        /// <summary>The headers of the calling request which describe its own body or the format of its own response. They do not apply to the call of the action.</summary>
        private static readonly ISet<string> _HeadersWhichAreNotPassedOn = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { HeaderNames.ContentType, HeaderNames.ContentLength, HeaderNames.TransferEncoding, HeaderNames.Accept };

        /// <summary>The entries of <see cref="HttpContext.Items"/> which the first middleware of the application sets for every request and which the following middlewares expect.</summary>
        private static readonly string[] _GeneralRequestInformationNames = new string[] { "RequestId", "ClientIPAddress" };

        private readonly IInternalRequestPipeline _InternalRequestPipeline;
        private readonly EndpointDataSource _EndpointDataSource;

        public ControllerActionCaller(IInternalRequestPipeline internalRequestPipeline, EndpointDataSource endpointDataSource)
        {
            this._InternalRequestPipeline = internalRequestPipeline;
            this._EndpointDataSource = endpointDataSource;
        }

        /// <summary>Matches a parameter in a route-template, for example "{id}" or "{id:int}".</summary>
        [GeneratedRegex(@"\{\*{0,2}(?<name>[A-Za-z0-9_]+)[^}]*\}")]
        private static partial Regex RouteParameterRegex();

        /// <inheritdoc/>
        public async Task<ControllerActionResponse> Call(HttpContext callingContext, ApiDescription action, JsonObject arguments)
        {
            EnsureEveryArgumentBelongsToAParameter(action, arguments);
            ControllerActionDescriptor descriptor = (ControllerActionDescriptor)action.ActionDescriptor;
            DefaultHttpContext context = new DefaultHttpContext() { RequestServices = callingContext.RequestServices };
            context.Connection.RemoteIpAddress = callingContext.Connection.RemoteIpAddress;
            foreach (string name in _GeneralRequestInformationNames)
            {
                if (callingContext.Items.TryGetValue(name, out object? value))
                {
                    context.Items[name] = value;
                }
            }
            HttpRequest request = context.Request;
            request.Method = action.HttpMethod!;
            request.Scheme = callingContext.Request.Scheme;
            request.Host = callingContext.Request.Host;
            //the credentials are passed on unchanged, so the call is authenticated as the calling request was.
            foreach (KeyValuePair<string, StringValues> header in callingContext.Request.Headers.Where(header => !_HeadersWhichAreNotPassedOn.Contains(header.Key)))
            {
                request.Headers[header.Key] = header.Value;
            }
            RouteValueDictionary routeValues = new RouteValueDictionary(descriptor.RouteValues);
            request.Path = GetPath(action, arguments, routeValues);
            request.RouteValues = routeValues;
            request.QueryString = GetQuery(action, arguments);
            foreach (ApiParameterDescription parameter in GetParameters(action, BindingSource.Header))
            {
                if (arguments[parameter.Name] is JsonNode value)
                {
                    request.Headers[parameter.Name] = ToText(value);
                }
            }
            SetBody(request, action, arguments);
            context.SetEndpoint(this.GetEndpoint(descriptor));
            using MemoryStream responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            await this._InternalRequestPipeline.GetEntryPoint()(context);
            await context.Response.CompleteAsync();

            return new ControllerActionResponse($"{request.Path}{request.QueryString}", context.Response.StatusCode, context.Response.ContentType, responseBody.ToArray());
        }

        private static IEnumerable<ApiParameterDescription> GetParameters(ApiDescription action, BindingSource source)
        {
            return action.ParameterDescriptions.Where(parameter => parameter.Source == source);
        }

        private static void EnsureEveryArgumentBelongsToAParameter(ApiDescription action, JsonObject arguments)
        {
            ISet<string> parameterNames = action.ParameterDescriptions.Select(parameter => parameter.Name).ToHashSet();
            string[] unknownArguments = arguments.Select(argument => argument.Key).Where(name => !parameterNames.Contains(name)).ToArray();
            if (unknownArguments.Length > 0)
            {
                throw new InvalidToolArgumentsException($"Unknown arguments: {string.Join(", ", unknownArguments)}");
            }
        }

        private static PathString GetPath(ApiDescription action, JsonObject arguments, RouteValueDictionary routeValues)
        {
            string path = RouteParameterRegex().Replace(action.RelativePath!, match =>
            {
                string name = match.Groups["name"].Value;
                if (arguments[name] is not JsonNode argument)
                {
                    throw new InvalidToolArgumentsException($"The argument '{name}' is required.");
                }
                string value = ToText(argument);
                routeValues[name] = value;
                return Uri.EscapeDataString(value);
            });
            return new PathString($"/{path}");
        }

        private static QueryString GetQuery(ApiDescription action, JsonObject arguments)
        {
            QueryBuilder query = new QueryBuilder();
            foreach (ApiParameterDescription parameter in GetParameters(action, BindingSource.Query))
            {
                JsonNode? argument = arguments[parameter.Name];
                if (argument is JsonArray values)
                {
                    query.Add(parameter.Name, values.Where(value => value != null).Select(value => ToText(value!)));
                }
                else if (argument != null)
                {
                    query.Add(parameter.Name, ToText(argument));
                }
            }
            return query.ToQueryString();
        }

        private static void SetBody(HttpRequest request, ApiDescription action, JsonObject arguments)
        {
            ApiParameterDescription? parameter = GetParameters(action, BindingSource.Body).SingleOrDefault();
            if (parameter == null || arguments[parameter.Name] is not JsonNode argument)
            {
                return;
            }
            byte[] body;
            if (MCPToolFactory.IsBinaryBody(parameter))
            {
                body = DecodeBase64(parameter.Name, argument);
                request.ContentType = "application/octet-stream";
            }
            else
            {
                body = Encoding.UTF8.GetBytes(argument.ToJsonString());
                request.ContentType = "application/json";
            }
            request.Body = new MemoryStream(body);
            request.ContentLength = body.Length;
        }

        private static byte[] DecodeBase64(string parameterName, JsonNode argument)
        {
            try
            {
                return Convert.FromBase64String(ToText(argument));
            }
            catch (FormatException)
            {
                throw new InvalidToolArgumentsException($"The argument '{parameterName}' has to be encoded as base64.");
            }
        }

        /// <summary>Returns the value as it is written in a path, a query or a header: a string without its quotes, every other value as json.</summary>
        private static string ToText(JsonNode value)
        {
            if (value is JsonValue jsonValue && jsonValue.TryGetValue(out string? text))
            {
                return text;
            }
            return value.ToJsonString();
        }

        private Endpoint GetEndpoint(ControllerActionDescriptor descriptor)
        {
            return this._EndpointDataSource.Endpoints.FirstOrDefault(endpoint => endpoint.Metadata.GetMetadata<ControllerActionDescriptor>()?.Id == descriptor.Id)
                ?? throw new InternalAlgorithmException($"The action {descriptor.DisplayName} has no endpoint.");
        }
    }
}
