using System;

namespace OpenDMSBackend.Core.MCP
{
    /// <summary>
    /// Says that the arguments of a tool-call do not fit the tool, so that the request for the action can not even be built.
    /// </summary>
    public class InvalidToolArgumentsException : Exception
    {
        public InvalidToolArgumentsException(string message) : base(message)
        {
        }
    }
}
