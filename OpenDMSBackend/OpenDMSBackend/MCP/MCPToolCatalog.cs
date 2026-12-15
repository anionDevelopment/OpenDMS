using GRYLibrary.Core.APIServer.Utilities;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Controllers;
using OpenDMSBackend.Core.Middleware;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;

namespace OpenDMSBackend.Core.MCP
{
    /// <summary>
    /// Determines the tools from the actions of all controllers of the application. Nothing is registered per tool: an action is offered as a tool because of
    /// how it is declared (see <see cref="IsUsableWithUserAccessToken"/>).
    /// </summary>
    public class MCPToolCatalog : IMCPToolCatalog
    {
        private readonly Lazy<IReadOnlyList<MCPTool>> _Tools;

        public MCPToolCatalog(IApiDescriptionGroupCollectionProvider apiDescriptionProvider, IMCPToolFactory toolFactory)
        {
            this._Tools = new Lazy<IReadOnlyList<MCPTool>>(() => apiDescriptionProvider.ApiDescriptionGroups.Items
                .SelectMany(group => group.Items)
                .Where(action => action.ActionDescriptor is ControllerActionDescriptor descriptor && IsUsableWithUserAccessToken(descriptor) && toolFactory.IsRepresentable(action))
                .Select(toolFactory.Create)
                .OrderBy(tool => tool.Name, StringComparer.Ordinal)
                .ToList());
        }

        /// <summary>Returns whether a client can use the action with an access-token which a user generated.</summary>
        /// <param name="action">The action of a controller.</param>
        /// <returns><see langword="true"/> if the action requires an authentication and its controller accepts such access-tokens.</returns>
        /// <remarks>An action which requires no authentication is not offered: it needs no access-token, and it serves the login and not the work with the data of a user.</remarks>
        public static bool IsUsableWithUserAccessToken(ControllerActionDescriptor action)
        {
            bool requiresAuthentication = action.MethodInfo.GetCustomAttribute<AuthenticateAttribute>(false) != null || action.MethodInfo.GetCustomAttribute<AuthorizeAttribute>(false) != null;
            return requiresAuthentication && OpenDMSAuthenticationMiddleware.UserAccessTokensAreAccepted(action);
        }

        /// <inheritdoc/>
        public IReadOnlyList<MCPTool> GetTools()
        {
            return this._Tools.Value;
        }

        /// <inheritdoc/>
        public bool TryGetTool(string name, [NotNullWhen(true)] out MCPTool? tool)
        {
            tool = this._Tools.Value.FirstOrDefault(candidate => candidate.Name == name);
            return tool != null;
        }
    }
}
