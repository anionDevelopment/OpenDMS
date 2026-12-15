using System.Reflection;

namespace OpenDMSBackend.Core.MCP
{
    /// <summary>
    /// Provides the documentation which is written in the doc-comments of the actions of the controllers.
    /// </summary>
    public interface IActionDocumentation
    {
        /// <summary>Returns the summary of an action.</summary>
        /// <param name="action">The method which implements the action.</param>
        /// <returns>The summary, or <see langword="null"/> if the action has none.</returns>
        string? GetSummary(MethodInfo action);

        /// <summary>Returns the description of what an action returns.</summary>
        /// <param name="action">The method which implements the action.</param>
        /// <returns>The description, or <see langword="null"/> if the action has none.</returns>
        string? GetReturnDescription(MethodInfo action);

        /// <summary>Returns the description of a parameter of an action.</summary>
        /// <param name="action">The method which implements the action.</param>
        /// <param name="parameterName">The name of the parameter.</param>
        /// <returns>The description, or <see langword="null"/> if the parameter has none.</returns>
        string? GetParameterDescription(MethodInfo action, string parameterName);
    }
}
