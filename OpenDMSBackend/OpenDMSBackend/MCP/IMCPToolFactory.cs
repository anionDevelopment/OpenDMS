using Microsoft.AspNetCore.Mvc.ApiExplorer;

namespace OpenDMSBackend.Core.MCP
{
    /// <summary>
    /// Creates the tool which represents an action of a controller.
    /// </summary>
    public interface IMCPToolFactory
    {
        /// <summary>Returns whether a tool can represent the action, which means whether every parameter of the action can be passed as an argument of a tool.</summary>
        /// <param name="action">The action of a controller.</param>
        /// <returns><see langword="false"/> if the action has a parameter which is read from a source a tool can not fill (for example an uploaded form).</returns>
        bool IsRepresentable(ApiDescription action);

        /// <summary>Creates the tool which represents the action.</summary>
        /// <param name="action">The action of a controller.</param>
        /// <returns>The tool.</returns>
        MCPTool Create(ApiDescription action);
    }
}
