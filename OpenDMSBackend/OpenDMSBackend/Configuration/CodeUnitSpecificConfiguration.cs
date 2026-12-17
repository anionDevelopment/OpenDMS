using GRYLibrary.Core.APIServer.CommonRoutes;
using GRYLibrary.Core.APIServer.MaintenanceRoutes;
using GRYLibrary.Core.APIServer.Mid.AuthS;
using GRYLibrary.Core.APIServer.Mid.AutS;
using GRYLibrary.Core.APIServer.Mid.M05DLog;
using GRYLibrary.Core.APIServer.MidT.Aut;
using GRYLibrary.Core.APIServer.MidT.Auth;
using GRYLibrary.Core.APIServer.MidT.Exception;
using GRYLibrary.Core.APIServer.MidT.RLog;
using GRYLibrary.Core.APIServer.Services.CredH;
using GRYLibrary.Core.APIServer.Services.Database;
using GRYLibrary.Core.Logging.GRYLogger;
using System.Collections.Generic;

namespace OpenDMSBackend.Core.Configuration
{
    /// <summary>Holds all code-unit-specific runtime configuration values for the OpenDMS backend.</summary>
    /// <remarks>
    /// The type is instantiated by its parameterless constructor (by the configuration-deserializer and by the code which creates the initial configuration)
    /// and filled afterwards. Therefore the mandatory properties can not be assigned by the constructor and are declared with <c>null!</c>.
    /// </remarks>
    public class CodeUnitSpecificConfiguration : ISupportRequestLoggingMiddleware, ISupportExceptionManagerMiddleware, ISupportAuthenticationMiddleware, ISupportAuthorizationMiddleware
    {
        public bool RegistrationIsEnabled { get; set; }
        public bool LoginIsEnabled { get; set; }

        /// <summary>
        /// List of configured OpenID Connect providers.
        /// Add one entry per provider (e.g. Keycloak realm) to enable OIDC login for it.
        /// Leave empty to disable OIDC login entirely.
        /// </summary>
        public IList<OIDCProviderEntry> OIDCProviders { get; set; } = new List<OIDCProviderEntry>();
        public IDatabasePersistenceConfiguration DatabasePersistenceConfiguration { get; set; } = null!;
        public ICommonRoutesInformation CommonRoutesInformation { get; set; } = null!;
        public IMaintenanceRoutesInformation MaintenanceRoutesInformation { get; set; } = null!;
        public IDRequestLoggingConfiguration ConfigurationForDLoggingMiddleware { get; set; } = null!;
        public IRequestLoggingConfiguration ConfigurationForLoggingMiddleware { get { return this.ConfigurationForDLoggingMiddleware; } }
        public IAutSRConfiguration AuthorizationConfiguration { get; set; } = null!;
        public IAuthorizationConfiguration ConfigurationForAuthorizationMiddleware { get { return this.AuthorizationConfiguration; } }
        public IAuthSConfiguration AuthenticationConfiguration { get; set; } = null!;
        public IAuthenticationConfiguration ConfigurationForAuthenticationMiddleware { get { return this.AuthenticationConfiguration; } }
        public IExceptionManagerConfiguration ConfigurationForExceptionManagerMiddleware { get; set; } = null!;
        public IHeaderServiceConfiguration HeaderServiceConfiguration { get; set; } = null!;
        public IGRYLogConfiguration AuditLogConfiguration { get; set; } = null!;
        public IGRYLogConfiguration ManagementSchedulerServiceLogConfiguration { get; set; } = null!;
        public IGRYLogConfiguration MetricsServiceLogConfiguration { get; set; } = null!;
        public ISet<ImportDefinition> ImportDefinitions { get; set; } = null!;
        public ISet<string> DefaultOCRLanguages { get; set; } = null!;
        public string OCRDataServiceAddress { get; set; } = null!;
        public string OCRDataServiceAPIKey { get; set; } = null!;

        /// <summary>Base-address of the OpenAI-compatible API-endpoint which is used to generate document-summaries. May be <see langword="null"/> or empty if no summary-service is configured.</summary>
        public string? AISummaryServiceAddress { get; set; }
        /// <summary>API-key (credentials) for the OpenAI-compatible summary-service. May be <see langword="null"/> or empty if the endpoint does not require authentication.</summary>
        public string? AISummaryServiceAPIKey { get; set; }
        /// <summary>Name of the model which is used to generate document-summaries (for example "gpt-4o-mini"). May be <see langword="null"/> or empty to use the service-default.</summary>
        public string? AISummaryServiceModel { get; set; }
    }
}
