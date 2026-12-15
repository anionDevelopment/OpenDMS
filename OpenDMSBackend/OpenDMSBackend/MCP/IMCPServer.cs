using Microsoft.AspNetCore.Http;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace OpenDMSBackend.Core.MCP
{
    /// <summary>
    /// The server-side of the Model Context Protocol (MCP): it answers the messages which an MCP-client (for example an AI-agent) sends.
    /// </summary>
    /// <remarks>
    /// The server is stateless: every message is answered on its own and with the credentials of the request which carried it.
    /// It only offers tools, and it implements no functionality itself: a tool-call is handed to the action of a controller (see <see cref="IControllerActionCaller"/>).
    /// </remarks>
    public interface IMCPServer
    {
        /// <summary>Handles one message of a client.</summary>
        /// <param name="message">The parsed json-rpc-message.</param>
        /// <param name="context">The request which carried the message.</param>
        /// <returns>The json-rpc-response, or <see langword="null"/> if the message expects no response (a notification or a response of the client).</returns>
        Task<JsonObject?> HandleMessage(JsonNode? message, HttpContext context);

        /// <summary>Returns the response for a message which is not valid json.</summary>
        /// <returns>The json-rpc-error-response.</returns>
        JsonObject GetResponseForUnparsableMessage();
    }
}
