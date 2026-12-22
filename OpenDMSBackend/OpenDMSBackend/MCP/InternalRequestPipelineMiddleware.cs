using GRYLibrary.Core.APIServer.Mid.Ex;
using GRYLibrary.Core.APIServer.MidT;
using GRYLibrary.Core.APIServer.Services.Logger;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace OpenDMSBackend.Core.MCP
{
    /// <summary>
    /// Publishes the part of the request-pipeline which follows this middleware as <see cref="IInternalRequestPipeline"/>. It does nothing with the requests themselves.
    /// </summary>
    /// <remarks>
    /// This middleware has to be located directly in front of the authentication, so that the published pipeline consists of the authentication, the
    /// authorization and the execution of the action. The published pipeline is wrapped by the exception-handler, because the one of the application is
    /// located in front of this middleware: so a refused request results in the same status-code, regardless of whether a client sent it or whether it
    /// was handed over from inside the application.
    /// </remarks>
    public class InternalRequestPipelineMiddleware : AbstractMiddleware
    {
        public InternalRequestPipelineMiddleware(RequestDelegate next, IInternalRequestPipeline internalRequestPipeline, IServerLog log) : base(next)
        {
            internalRequestPipeline.SetEntryPoint(new DefaultExceptionHandlerMiddleware(next, log).Invoke);
        }

        /// <inheritdoc/>
        public override Task Invoke(HttpContext context)
        {
            return this._Next(context);
        }
    }
}
