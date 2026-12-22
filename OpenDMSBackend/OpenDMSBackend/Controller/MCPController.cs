using GRYLibrary.Core.APIServer.Settings.Configuration;
using GRYLibrary.Core.APIServer.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OpenDMSBackend.Core.Constants;
using OpenDMSBackend.Core.MCP;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace OpenDMSBackend.Core.Controller
{
    /// <summary>
    /// The endpoint which acts as server of the Model Context Protocol (MCP), so that an AI-agent can use the application on behalf of a user.
    /// It implements the stateless variant of the "Streamable HTTP"-transport: every message is one POST-request which is answered with one json-response.
    /// </summary>
    /// <remarks>
    /// The endpoint is only an adapter: it offers every action which can be used with an access-token which a user generated as a tool (see <see cref="IMCPToolCatalog"/>)
    /// and hands a tool-call to that action (see <see cref="IControllerActionCaller"/>). What the access-token is permitted to do is checked there, for
    /// the action which is really called, and not here.
    /// </remarks>
    [ApiController]
    [Route(ControllerRoute)]
    public class MCPController : ControllerBase
    {
        public const string ControllerRoute = $"{ServerConfiguration.APIRoutePrefix}/v{GeneralConstants.CodeUnitMajorVersion}/MCP";

        private readonly IMCPServer _MCPServer;

        public MCPController(IMCPServer mcpServer)
        {
            this._MCPServer = mcpServer;
        }

        /// <summary>Handles one message of an MCP-client.</summary>
        /// <returns>The json-rpc-response, or status 202 without content for a message which expects no response.</returns>
        /// <remarks>
        /// The action is marked as read-only and as not returning sensitive data, because it does neither itself: an access-token without any permission may
        /// talk to the MCP-server, and the action a tool-call is handed to checks the permissions it requires on its own.
        /// The action is not part of the api-specification, because its content is defined by the Model Context Protocol and not by this application.
        /// </remarks>
        [Authenticate]
        [Authorize(CodeUnitSpecificConstants.RolenameUsers)]
        [HttpPost]
        [ReadOnlyOperation]
        [PreventResponseBodyLog]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<IActionResult> HandleMessage()
        {
            using StreamReader reader = new StreamReader(this.Request.Body, new UTF8Encoding(false));
            string body = await reader.ReadToEndAsync();
            JsonObject? response;
            try
            {
                response = await this._MCPServer.HandleMessage(JsonNode.Parse(body), this.HttpContext);
            }
            catch (JsonException)
            {
                response = this._MCPServer.GetResponseForUnparsableMessage();
            }
            if (response == null)
            {
                return this.Accepted();
            }
            return this.Content(response.ToJsonString(), "application/json", new UTF8Encoding(false));
        }
    }
}
