using Microsoft.AspNetCore.Mvc.ApiExplorer;
using System.Text.Json.Nodes;

namespace OpenDMSBackend.Core.MCP
{
    /// <summary>
    /// A tool which the MCP-server offers. A tool represents exactly one action of a controller: calling the tool means calling that action.
    /// </summary>
    public sealed class MCPTool
    {
        /// <summary>The unique name of the tool.</summary>
        public string Name { get; }

        /// <summary>The description of the tool which tells an AI what the tool does.</summary>
        public string Description { get; }

        /// <summary>The json-schema of the arguments of the tool. Every parameter of the action is one property of it.</summary>
        public JsonObject InputSchema { get; }

        /// <summary>Whether the action only reads data. It is only a hint for the client: whether a call is permitted is decided when the action is called.</summary>
        public bool IsReadOnly { get; }

        /// <summary>The action of the controller which the tool represents.</summary>
        public ApiDescription Action { get; }

        public MCPTool(string name, string description, JsonObject inputSchema, bool isReadOnly, ApiDescription action)
        {
            this.Name = name;
            this.Description = description;
            this.InputSchema = inputSchema;
            this.IsReadOnly = isReadOnly;
            this.Action = action;
        }
    }
}
