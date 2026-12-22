using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace OpenDMSBackend.Core.MCP
{
    /// <summary>
    /// Calls an action of a controller from inside the application, as if the client had sent the request to the REST-endpoint of the action itself.
    /// </summary>
    /// <remarks>
    /// The call is not a shortcut around the protection of the action: the request passes the authentication, the authorization (including the check of the
    /// permissions of an access-token) and the model-binding of the action, with the credentials of the calling request. The caller itself decides nothing.
    /// </remarks>
    public interface IControllerActionCaller
    {
        /// <summary>Calls the action.</summary>
        /// <param name="callingContext">The request on whose behalf the action is called. Its credentials are the credentials of the call.</param>
        /// <param name="action">The action to call.</param>
        /// <param name="arguments">The values of the parameters of the action, by the name of the parameter.</param>
        /// <returns>The response of the action.</returns>
        /// <exception cref="InvalidToolArgumentsException">If the request can not be built from the arguments.</exception>
        Task<ControllerActionResponse> Call(HttpContext callingContext, ApiDescription action, JsonObject arguments);
    }
}
