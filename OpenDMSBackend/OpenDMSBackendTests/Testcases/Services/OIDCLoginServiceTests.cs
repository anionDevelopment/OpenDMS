using GRYLibrary.Core.APIServer.Services.Interfaces;
using GRYLibrary.Core.APIServer.Services.OIDC;
using GRYLibrary.Core.APIServer.Services.OtherServices;
using GRYLibrary.Core.APIServer.Settings.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OpenDMSBackend.Core.Configuration;
using OpenDMSBackend.Core.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OpenDMSBackend.Tests.Testcases.Services
{
    [TestClass]
    public class OIDCLoginServiceTests
    {
        [TestMethod(DisplayName = nameof(InitiateLoginPassesConfiguredProviderValuesIncludingClientSecretToOIDCService))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public async Task InitiateLoginPassesConfiguredProviderValuesIncludingClientSecretToOIDCService()
        {
            //arrange
            OIDCProviderEntry entry = new OIDCProviderEntry
            {
                Id = "keycloak",
                DisplayName = "Keycloak",
                Authority = "https://identitymanagement.example.com/realms/example",
                ClientId = "opendms",
                ClientSecret = "example-client-secret",
                RedirectUri = "https://opendms.example.com/oidc-callback",
            };
            OIDCProviderConfiguration? passedProviderConfiguration = null;
            Mock<IOIDCService> oidcServiceMock = new Mock<IOIDCService>(MockBehavior.Strict);
            oidcServiceMock
                .Setup(service => service.InitiateLoginAsync(It.IsAny<OIDCProviderConfiguration>()))
                .Callback((OIDCProviderConfiguration providerConfiguration) => passedProviderConfiguration = providerConfiguration)
                .ReturnsAsync(new OIDCAuthorizationRequest { AuthorizationUrl = "https://identitymanagement.example.com/auth", State = "state", CodeVerifier = "verifier", Nonce = "nonce" });
            OIDCLoginService oidcLoginService = CreateOIDCLoginService(entry, oidcServiceMock.Object);

            //act
            await oidcLoginService.InitiateLoginAsync(entry.Id);

            //assert
            Assert.IsNotNull(passedProviderConfiguration);
            Assert.AreEqual(entry.Id, passedProviderConfiguration.Id);
            Assert.AreEqual(entry.Authority, passedProviderConfiguration.Authority);
            Assert.AreEqual(entry.ClientId, passedProviderConfiguration.ClientId);
            Assert.AreEqual(entry.ClientSecret, passedProviderConfiguration.ClientSecret);
            Assert.AreEqual(entry.RedirectUri, passedProviderConfiguration.RedirectUri);
        }

        [TestMethod(DisplayName = nameof(GetProvidersDoesNotExposeClientSecret))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void GetProvidersDoesNotExposeClientSecret()
        {
            //arrange
            OIDCProviderEntry entry = new OIDCProviderEntry
            {
                Id = "keycloak",
                DisplayName = "Keycloak",
                Authority = "https://identitymanagement.example.com/realms/example",
                ClientId = "opendms",
                ClientSecret = "example-client-secret",
                RedirectUri = "https://opendms.example.com/oidc-callback",
            };
            OIDCLoginService oidcLoginService = CreateOIDCLoginService(entry, new Mock<IOIDCService>(MockBehavior.Strict).Object);

            //act
            string serializedProviders = System.Text.Json.JsonSerializer.Serialize(oidcLoginService.GetProviders());

            //assert
            Assert.DoesNotContain(entry.ClientSecret, serializedProviders);
        }

        private static OIDCLoginService CreateOIDCLoginService(OIDCProviderEntry entry, IOIDCService oidcService)
        {
            IPersistedAPIServerConfiguration<CodeUnitSpecificConfiguration> configuration = new PersistedAPIServerConfiguration<CodeUnitSpecificConfiguration>();
            configuration.ApplicationSpecificConfiguration = new CodeUnitSpecificConfiguration();
            configuration.ApplicationSpecificConfiguration.OIDCProviders = new List<OIDCProviderEntry> { entry };
            return new OIDCLoginService(
                configuration,
                oidcService,
                new Mock<IPersistence>(MockBehavior.Strict).Object,
                new Mock<IAuthenticationService<OpenDMSBackend.Core.Model.BusinessTypes.User>>(MockBehavior.Strict).Object,
                new TimeService());
        }
    }
}
