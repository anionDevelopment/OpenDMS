namespace OpenDMSBackend.Core.MCP
{
    /// <summary>
    /// The response of an action of a controller which was called from inside the application (see <see cref="IControllerActionCaller"/>).
    /// </summary>
    public sealed class ControllerActionResponse
    {
        /// <summary>The path and the query of the request the action was called with.</summary>
        public string RequestedResource { get; }

        /// <summary>The status-code the action (or the pipeline in front of it) answered with.</summary>
        public int StatusCode { get; }

        /// <summary>The content-type of the body, if there is one.</summary>
        public string? ContentType { get; }

        /// <summary>The body of the response.</summary>
        public byte[] Body { get; }

        public ControllerActionResponse(string requestedResource, int statusCode, string? contentType, byte[] body)
        {
            this.RequestedResource = requestedResource;
            this.StatusCode = statusCode;
            this.ContentType = contentType;
            this.Body = body;
        }
    }
}
