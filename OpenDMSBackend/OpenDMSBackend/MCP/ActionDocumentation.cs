using Swashbuckle.AspNetCore.SwaggerGen;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;

namespace OpenDMSBackend.Core.MCP
{
    /// <summary>
    /// Reads the documentation of the actions from the xml-documentation-file which the compiler generates from the doc-comments. This is the same file
    /// the api-specification is generated from, so a tool and the REST-endpoint it represents are described by the same text.
    /// </summary>
    public class ActionDocumentation : IActionDocumentation
    {
        private readonly Lazy<IReadOnlyDictionary<string, XElement>> _Members;

        public ActionDocumentation()
        {
            this._Members = new Lazy<IReadOnlyDictionary<string, XElement>>(LoadMembers);
        }

        private static IReadOnlyDictionary<string, XElement> LoadMembers()
        {
            string file = Path.Combine(AppContext.BaseDirectory, $"{typeof(ActionDocumentation).Assembly.GetName().Name}.xml");
            return XDocument.Load(file).Descendants("member").ToDictionary(member => member.Attribute("name")!.Value, member => member);
        }

        /// <inheritdoc/>
        public string? GetSummary(MethodInfo action)
        {
            return this.GetText(action, member => member.Element("summary"));
        }

        /// <inheritdoc/>
        public string? GetReturnDescription(MethodInfo action)
        {
            return this.GetText(action, member => member.Element("returns"));
        }

        /// <inheritdoc/>
        public string? GetParameterDescription(MethodInfo action, string parameterName)
        {
            return this.GetText(action, member => member.Elements("param").FirstOrDefault(parameter => parameter.Attribute("name")?.Value == parameterName));
        }

        private string? GetText(MethodInfo action, Func<XElement, XElement?> selector)
        {
            if (!this._Members.Value.TryGetValue(XmlCommentsNodeNameHelper.GetMemberNameForMethod(action), out XElement? member))
            {
                return null;
            }
            XElement? element = selector(member);
            if (element == null)
            {
                return null;
            }
            string text = XmlCommentsTextHelper.Humanize(string.Concat(element.Nodes())).Trim();
            return text.Length == 0 ? null : text;
        }
    }
}
