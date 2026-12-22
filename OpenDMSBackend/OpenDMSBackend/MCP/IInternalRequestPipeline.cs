using Microsoft.AspNetCore.Http;

namespace OpenDMSBackend.Core.MCP
{
    /// <summary>
    /// Gives access to the part of the request-pipeline which authenticates a request, authorizes it and executes the action of the controller it belongs to.
    /// </summary>
    /// <remarks>
    /// It exists so that a request can be handed to an action of a controller from inside the application (see <see cref="IControllerActionCaller"/>) and is
    /// then checked by exactly the same code as a request which a client sent to that action directly.
    /// </remarks>
    public interface IInternalRequestPipeline
    {
        /// <summary>Sets the entry-point of the pipeline. It is called once, when the pipeline of the application is built (see <see cref="InternalRequestPipelineMiddleware"/>).</summary>
        /// <param name="entryPoint">The first step of the pipeline.</param>
        void SetEntryPoint(RequestDelegate entryPoint);

        /// <summary>Returns the entry-point of the pipeline.</summary>
        /// <returns>The first step of the pipeline.</returns>
        RequestDelegate GetEntryPoint();
    }
}
