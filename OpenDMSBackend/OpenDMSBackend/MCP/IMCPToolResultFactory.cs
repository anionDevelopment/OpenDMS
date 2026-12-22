using System.Text.Json.Nodes;

namespace OpenDMSBackend.Core.MCP
{
    /// <summary>
    /// Creates the result of a tool-call from the response of the action the tool represents. Only the representation changes, never the content.
    /// </summary>
    public interface IMCPToolResultFactory
    {
        /// <summary>Creates the result for the response of an action.</summary>
        /// <param name="response">The response of the action.</param>
        /// <returns>The tool-result. It is marked as error if the action did not answer with a status-code of success.</returns>
        JsonObject Create(ControllerActionResponse response);

        /// <summary>Creates a result which is marked as error.</summary>
        /// <param name="message">The reason.</param>
        /// <returns>The tool-result.</returns>
        JsonObject CreateError(string message);
    }
}
