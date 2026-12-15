using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace OpenDMSBackend.Core.MCP
{
    /// <summary>
    /// The tools which the MCP-server offers: one tool for every action of a controller which can be used with an access-token which a user generated.
    /// </summary>
    public interface IMCPToolCatalog
    {
        /// <summary>Returns all tools, ordered by their name.</summary>
        /// <returns>The tools.</returns>
        IReadOnlyList<MCPTool> GetTools();

        /// <summary>Returns the tool with the given name.</summary>
        /// <param name="name">The name of the tool.</param>
        /// <param name="tool">The tool, if it exists.</param>
        /// <returns>Whether a tool with that name exists.</returns>
        bool TryGetTool(string name, [NotNullWhen(true)] out MCPTool? tool);
    }
}
