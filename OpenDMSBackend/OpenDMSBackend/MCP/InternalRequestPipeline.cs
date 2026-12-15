using GRYLibrary.Core.Exceptions;
using Microsoft.AspNetCore.Http;

namespace OpenDMSBackend.Core.MCP
{
    /// <inheritdoc cref="IInternalRequestPipeline"/>
    public class InternalRequestPipeline : IInternalRequestPipeline
    {
        private RequestDelegate? _EntryPoint;

        /// <inheritdoc/>
        public void SetEntryPoint(RequestDelegate entryPoint)
        {
            this._EntryPoint = entryPoint;
        }

        /// <inheritdoc/>
        public RequestDelegate GetEntryPoint()
        {
            return this._EntryPoint ?? throw new InternalAlgorithmException($"The entry-point of the internal request-pipeline is not set. {nameof(InternalRequestPipelineMiddleware)} has to be part of the request-pipeline.");
        }
    }
}
