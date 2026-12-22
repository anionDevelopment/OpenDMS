using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Net.Http.Headers;
using OpenDMSBackend.Core.Constants;
using System;
using System.Text;
using System.Text.Json.Nodes;

namespace OpenDMSBackend.Core.MCP
{
    /// <inheritdoc cref="IMCPToolResultFactory"/>
    public class MCPToolResultFactory : IMCPToolResultFactory
    {
        /// <inheritdoc/>
        public JsonObject Create(ControllerActionResponse response)
        {
            bool isSuccess = 200 <= response.StatusCode && response.StatusCode < 300;
            string status = $"{response.StatusCode} ({ReasonPhrases.GetReasonPhrase(response.StatusCode)})";
            if (!isSuccess)
            {
                //a refused request has the same (possibly empty) explanation as the REST-endpoint gives: nothing is added to it.
                return this.CreateError($"The request was refused with the status {status}. {GetBodyAsText(response)}".Trim());
            }
            if (response.Body.Length == 0)
            {
                return CreateResult(CreateTextContent($"The request succeeded with the status {status}."), false);
            }
            if (IsText(response.ContentType))
            {
                return CreateResult(CreateTextContent(GetBodyAsText(response)), false);
            }
            if (response.Body.Length > CodeUnitSpecificConstants.MCPMaximalSizeOfBinaryToolResultInBytes)
            {
                return this.CreateError($"The request succeeded, but its result of {response.Body.Length} bytes is larger than the {CodeUnitSpecificConstants.MCPMaximalSizeOfBinaryToolResultInBytes} bytes a tool-result may have.");
            }
            return CreateResult(CreateBinaryContent(response), false);
        }

        /// <inheritdoc/>
        public JsonObject CreateError(string message)
        {
            return CreateResult(CreateTextContent(message), true);
        }

        private static JsonObject CreateResult(JsonObject content, bool isError)
        {
            return new JsonObject() { ["content"] = new JsonArray(content), ["isError"] = isError };
        }

        private static JsonObject CreateTextContent(string text)
        {
            return new JsonObject() { ["type"] = "text", ["text"] = text };
        }

        private static JsonObject CreateBinaryContent(ControllerActionResponse response)
        {
            string mediaType = MediaTypeHeaderValue.Parse(response.ContentType).MediaType.Value!;
            string data = Convert.ToBase64String(response.Body);
            if (mediaType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            {
                return new JsonObject() { ["type"] = "image", ["data"] = data, ["mimeType"] = mediaType };
            }
            return new JsonObject()
            {
                ["type"] = "resource",
                ["resource"] = new JsonObject() { ["uri"] = $"{CodeUnitSpecificConstants.MCPResourceScheme}://{response.RequestedResource}", ["mimeType"] = mediaType, ["blob"] = data },
            };
        }

        private static string GetBodyAsText(ControllerActionResponse response)
        {
            return new UTF8Encoding(false).GetString(response.Body);
        }

        /// <summary>Returns whether a body with the given content-type is text which an AI can read directly.</summary>
        private static bool IsText(string? contentType)
        {
            if (contentType == null)
            {
                return true;
            }
            string mediaType = MediaTypeHeaderValue.Parse(contentType).MediaType.Value!;
            return mediaType.StartsWith("text/", StringComparison.OrdinalIgnoreCase)
                || mediaType.EndsWith("json", StringComparison.OrdinalIgnoreCase)
                || mediaType.EndsWith("xml", StringComparison.OrdinalIgnoreCase);
        }
    }
}
