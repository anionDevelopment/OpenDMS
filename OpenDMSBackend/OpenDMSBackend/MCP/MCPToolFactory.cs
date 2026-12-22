using GRYLibrary.Core.APIServer.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Schema;
using System.Text.Json.Serialization.Metadata;

namespace OpenDMSBackend.Core.MCP
{
    /// <summary>
    /// Derives a tool completely from the declaration of an action: the name from the controller and the action, the description from the doc-comments and
    /// the arguments from the parameters. So a new or changed action is offered as a tool without any change of the MCP-server.
    /// </summary>
    public class MCPToolFactory : IMCPToolFactory
    {
        /// <summary>The sources a parameter of an action can be read from so that a tool can fill it.</summary>
        internal static readonly ISet<BindingSource> SupportedParameterSources = new HashSet<BindingSource>() { BindingSource.Path, BindingSource.Query, BindingSource.Header, BindingSource.Body };

        private static readonly JsonSchemaExporterOptions _SchemaExporterOptions = new JsonSchemaExporterOptions() { TreatNullObliviousAsNonNullable = true };

        private readonly IActionDocumentation _ActionDocumentation;
        private readonly JsonSerializerOptions _SerializerOptions;

        public MCPToolFactory(IActionDocumentation actionDocumentation, IOptions<JsonOptions> jsonOptions)
        {
            this._ActionDocumentation = actionDocumentation;
            //the schema of an argument has to describe the json which the action really accepts, so it is derived from the serializer-options of the controllers.
            this._SerializerOptions = new JsonSerializerOptions(jsonOptions.Value.JsonSerializerOptions)
            {
                TypeInfoResolver = jsonOptions.Value.JsonSerializerOptions.TypeInfoResolver ?? new DefaultJsonTypeInfoResolver()
            };
        }

        /// <inheritdoc/>
        public bool IsRepresentable(ApiDescription action)
        {
            return action.HttpMethod != null && action.ParameterDescriptions.All(parameter => SupportedParameterSources.Contains(parameter.Source));
        }

        /// <inheritdoc/>
        public MCPTool Create(ApiDescription action)
        {
            ControllerActionDescriptor descriptor = (ControllerActionDescriptor)action.ActionDescriptor;
            JsonObject properties = new JsonObject();
            JsonArray required = new JsonArray();
            foreach (ApiParameterDescription parameter in action.ParameterDescriptions)
            {
                properties[parameter.Name] = this.GetSchemaOfParameter(descriptor, parameter);
                if (parameter.IsRequired)
                {
                    required.Add(parameter.Name);
                }
            }
            JsonObject inputSchema = new JsonObject()
            {
                ["type"] = "object",
                ["properties"] = properties,
                ["required"] = required,
            };
            return new MCPTool($"{descriptor.ControllerName}_{descriptor.ActionName}", this.GetDescription(action, descriptor), inputSchema, !AccessTokenPermissionCheck.ModifiesData(descriptor.MethodInfo), action);
        }

        private JsonObject GetSchemaOfParameter(ControllerActionDescriptor descriptor, ApiParameterDescription parameter)
        {
            JsonObject schema;
            string? description = this._ActionDocumentation.GetParameterDescription(descriptor.MethodInfo, parameter.Name);
            if (IsBinaryBody(parameter))
            {
                schema = new JsonObject() { ["type"] = "string", ["contentEncoding"] = "base64" };
                description = $"{description} The value is the binary content encoded as base64.".Trim();
            }
            else if (parameter.Type != null && JsonSchemaExporter.GetJsonSchemaAsNode(this._SerializerOptions, parameter.Type, _SchemaExporterOptions) is JsonObject generatedSchema)
            {
                schema = generatedSchema;
            }
            else
            {
                //a type whose schema is "true" (or which is unknown) accepts every value.
                schema = new JsonObject();
            }
            if (description != null)
            {
                schema["description"] = description;
            }
            return schema;
        }

        /// <summary>Returns whether the parameter is the body of the request and is transferred as raw bytes and not as json.</summary>
        internal static bool IsBinaryBody(ApiParameterDescription parameter)
        {
            return parameter.Source == BindingSource.Body && parameter.Type == typeof(byte[]);
        }

        private string GetDescription(ApiDescription action, ControllerActionDescriptor descriptor)
        {
            List<string> parts = new List<string>();
            string? summary = this._ActionDocumentation.GetSummary(descriptor.MethodInfo);
            if (summary != null)
            {
                parts.Add(summary);
            }
            string? returnDescription = this._ActionDocumentation.GetReturnDescription(descriptor.MethodInfo);
            if (returnDescription != null)
            {
                parts.Add($"Returns: {returnDescription}");
            }
            parts.Add($"REST-endpoint: {action.HttpMethod} /{action.RelativePath}");
            if (AccessTokenPermissionCheck.ModifiesData(descriptor.MethodInfo))
            {
                parts.Add("This tool modifies data.");
            }
            if (AccessTokenPermissionCheck.RetrievesSensitiveData(descriptor.MethodInfo))
            {
                parts.Add("This tool returns sensitive data.");
            }
            return string.Join("\n", parts);
        }
    }
}
