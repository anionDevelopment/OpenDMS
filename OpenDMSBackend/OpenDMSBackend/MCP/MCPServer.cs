using OpenDMSBackend.Core.Constants;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace OpenDMSBackend.Core.MCP
{
    /// <inheritdoc cref="IMCPServer"/>
    public class MCPServer : IMCPServer
    {
        /// <summary>The revisions of the protocol this server speaks, the newest one first.</summary>
        internal static readonly string[] SupportedProtocolVersions = new string[] { "2025-11-25", "2025-06-18", "2025-03-26" };

        private const int ErrorCodeParseError = -32700;
        private const int ErrorCodeInvalidRequest = -32600;
        private const int ErrorCodeMethodNotFound = -32601;
        private const int ErrorCodeInvalidParameters = -32602;

        private readonly IMCPToolCatalog _ToolCatalog;
        private readonly IControllerActionCaller _ControllerActionCaller;
        private readonly IMCPToolResultFactory _ToolResultFactory;

        public MCPServer(IMCPToolCatalog toolCatalog, IControllerActionCaller controllerActionCaller, IMCPToolResultFactory toolResultFactory)
        {
            this._ToolCatalog = toolCatalog;
            this._ControllerActionCaller = controllerActionCaller;
            this._ToolResultFactory = toolResultFactory;
        }

        /// <inheritdoc/>
        public JsonObject GetResponseForUnparsableMessage()
        {
            return CreateErrorResponse(null, ErrorCodeParseError, "The message is not valid json.");
        }

        /// <inheritdoc/>
        public async Task<JsonObject?> HandleMessage(JsonNode? message, HttpContext context)
        {
            if (message is not JsonObject request)
            {
                return CreateErrorResponse(null, ErrorCodeInvalidRequest, "The message has to be one json-rpc-object.");
            }
            if (!TryGetString(request["method"], out string? method))
            {
                if (request.ContainsKey("result") || request.ContainsKey("error"))
                {
                    //a response of the client. The server sends no requests, so there is nothing it could belong to.
                    return null;
                }
                return CreateErrorResponse(request["id"], ErrorCodeInvalidRequest, "The message has no method.");
            }
            if (!request.ContainsKey("id"))
            {
                //a notification expects no response.
                return null;
            }
            JsonNode? id = request["id"];
            JsonObject parameters = request["params"] as JsonObject ?? new JsonObject();
            switch (method)
            {
                case "initialize":
                    return CreateResponse(id, GetInitializeResult(parameters));
                case "ping":
                    return CreateResponse(id, new JsonObject());
                case "tools/list":
                    return CreateResponse(id, this.GetToolsListResult());
                case "tools/call":
                    return await this.CallTool(id, parameters, context);
                default:
                    return CreateErrorResponse(id, ErrorCodeMethodNotFound, $"The method '{method}' is not supported.");
            }
        }

        private static JsonObject GetInitializeResult(JsonObject parameters)
        {
            //the server answers with the revision the client asked for if it speaks it, and with its newest one otherwise. The client decides whether it continues.
            string protocolVersion = TryGetString(parameters["protocolVersion"], out string? requestedVersion) && SupportedProtocolVersions.Contains(requestedVersion) ? requestedVersion : SupportedProtocolVersions[0];
            return new JsonObject()
            {
                ["protocolVersion"] = protocolVersion,
                ["capabilities"] = new JsonObject() { ["tools"] = new JsonObject() { ["listChanged"] = false } },
                ["serverInfo"] = new JsonObject() { ["name"] = GeneralConstants.CodeUnitName, ["version"] = GeneralConstants.CodeUnitVersion },
                ["instructions"] = "Every tool calls one REST-endpoint of the application with the permissions of the access-token this connection is authenticated with. A tool-call which the access-token is not permitted to do is refused.",
            };
        }

        private JsonObject GetToolsListResult()
        {
            JsonArray tools = new JsonArray();
            foreach (MCPTool tool in this._ToolCatalog.GetTools())
            {
                tools.Add(new JsonObject()
                {
                    ["name"] = tool.Name,
                    ["description"] = tool.Description,
                    ["inputSchema"] = tool.InputSchema.DeepClone(),
                    ["annotations"] = new JsonObject() { ["readOnlyHint"] = tool.IsReadOnly },
                });
            }
            return new JsonObject() { ["tools"] = tools };
        }

        private async Task<JsonObject> CallTool(JsonNode? id, JsonObject parameters, HttpContext context)
        {
            if (!TryGetString(parameters["name"], out string? name) || !this._ToolCatalog.TryGetTool(name, out MCPTool? tool))
            {
                return CreateErrorResponse(id, ErrorCodeInvalidParameters, "Unknown tool.");
            }
            JsonObject arguments = parameters["arguments"] as JsonObject ?? new JsonObject();
            try
            {
                ControllerActionResponse response = await this._ControllerActionCaller.Call(context, tool.Action, arguments);
                return CreateResponse(id, this._ToolResultFactory.Create(response));
            }
            catch (InvalidToolArgumentsException exception)
            {
                return CreateResponse(id, this._ToolResultFactory.CreateError(exception.Message));
            }
        }

        private static bool TryGetString(JsonNode? node, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out string? value)
        {
            value = null;
            return node is JsonValue jsonValue && jsonValue.TryGetValue(out value) && value != null;
        }

        private static JsonObject CreateResponse(JsonNode? id, JsonObject result)
        {
            return new JsonObject() { ["jsonrpc"] = "2.0", ["id"] = id?.DeepClone(), ["result"] = result };
        }

        private static JsonObject CreateErrorResponse(JsonNode? id, int code, string message)
        {
            return new JsonObject() { ["jsonrpc"] = "2.0", ["id"] = id?.DeepClone(), ["error"] = new JsonObject() { ["code"] = code, ["message"] = message } };
        }
    }
}
