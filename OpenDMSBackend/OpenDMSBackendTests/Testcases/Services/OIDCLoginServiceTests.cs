using GRYLibrary.Core.APIServer.CommonAuthenticationTypes;
using GRYLibrary.Core.APIServer.Services.Interfaces;
using GRYLibrary.Core.APIServer.Services.OIDC;
using GRYLibrary.Core.APIServer.Services.OtherServices;
using GRYLibrary.Core.APIServer.Settings.Configuration;
using GRYLibrary.Core.Exceptions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OpenDMSBackend.Core.Configuration;
using OpenDMSBackend.Core.Model.BusinessTypes;
using OpenDMSBackend.Core.Model.DTOs;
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

        [TestMethod(DisplayName = nameof(FirstLoginCreatesAUserWhoseNameIsThePreferredUsernameWithoutSuffix))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public async Task FirstLoginCreatesAUserWhoseNameIsThePreferredUsernameWithoutSuffix()
        {
            //arrange
            OIDCProviderEntry entry = CreateProviderEntry();
            OIDCTokenResult tokenResult = new OIDCTokenResult { Subject = "examplesubject", PreferredUsername = "exampleuser", Email = "exampleuser@example.com", Claims = new Dictionary<string, string> { { "given_name", "Example" }, { "family_name", "User" } } };
            User createdUser = new User { Id = "exampleuserid", Name = "exampleuser" };
            Mock<IPersistence> persistenceMock = new Mock<IPersistence>(MockBehavior.Strict);
            persistenceMock.Setup(persistence => persistence.GetUserByExternalLogin(entry.Id, tokenResult.Subject)).Returns((User?)null);
            persistenceMock.Setup(persistence => persistence.AddAccessToken(It.IsAny<AccessToken>()));
            Mock<IBusinessLogicService> businessLogicServiceMock = new Mock<IBusinessLogicService>(MockBehavior.Strict);
            businessLogicServiceMock.Setup(service => service.RegisterExternalUser("exampleuser", entry.Id, tokenResult.Subject, tokenResult.Email)).Returns(createdUser);
            businessLogicServiceMock.Setup(service => service.SetNameOfPersonOfUser(createdUser.Id, "Example", "User"));
            OIDCLoginService oidcLoginService = CreateOIDCLoginService(entry, CreateOIDCServiceWhichReturns(tokenResult), persistenceMock.Object, businessLogicServiceMock.Object);
            OIDCInitiationDTO initiation = await oidcLoginService.InitiateLoginAsync(entry.Id);

            //act
            AccessToken accessToken = await oidcLoginService.ExchangeCodeAsync(entry.Id, "code", initiation.State);

            //assert
            Assert.AreEqual(createdUser.Id, accessToken.OwnerUserId);
            businessLogicServiceMock.Verify(service => service.RegisterExternalUser("exampleuser", entry.Id, tokenResult.Subject, tokenResult.Email), Times.Once);
            businessLogicServiceMock.Verify(service => service.SetNameOfPersonOfUser(createdUser.Id, "Example", "User"), Times.Once);
        }

        [TestMethod(DisplayName = nameof(FirstLoginFailsWithoutAccessTokenWhenTheUserCanNotBeCreated))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public async Task FirstLoginFailsWithoutAccessTokenWhenTheUserCanNotBeCreated()
        {
            //arrange
            OIDCProviderEntry entry = CreateProviderEntry();
            OIDCTokenResult tokenResult = new OIDCTokenResult { Subject = "examplesubject", PreferredUsername = "exampleuser" };
            Mock<IPersistence> persistenceMock = new Mock<IPersistence>(MockBehavior.Strict);
            persistenceMock.Setup(persistence => persistence.GetUserByExternalLogin(entry.Id, tokenResult.Subject)).Returns((User?)null);
            Mock<IBusinessLogicService> businessLogicServiceMock = new Mock<IBusinessLogicService>(MockBehavior.Strict);
            businessLogicServiceMock.Setup(service => service.RegisterExternalUser("exampleuser", entry.Id, tokenResult.Subject, null)).Throws(new BadRequestException("The username 'exampleuser' is already taken."));
            OIDCLoginService oidcLoginService = CreateOIDCLoginService(entry, CreateOIDCServiceWhichReturns(tokenResult), persistenceMock.Object, businessLogicServiceMock.Object);
            OIDCInitiationDTO initiation = await oidcLoginService.InitiateLoginAsync(entry.Id);

            //act & assert
            await Assert.ThrowsExactlyAsync<BadRequestException>(() => oidcLoginService.ExchangeCodeAsync(entry.Id, "code", initiation.State));
            persistenceMock.Verify(persistence => persistence.AddAccessToken(It.IsAny<AccessToken>()), Times.Never);
        }

        [TestMethod(DisplayName = nameof(LoginOfAnExistingUserDoesNotCreateAUserButUpdatesTheNameOfThePerson))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public async Task LoginOfAnExistingUserDoesNotCreateAUserButUpdatesTheNameOfThePerson()
        {
            //arrange
            OIDCProviderEntry entry = CreateProviderEntry();
            OIDCTokenResult tokenResult = new OIDCTokenResult { Subject = "examplesubject", PreferredUsername = "exampleuser", Claims = new Dictionary<string, string> { { "given_name", "Example" } } };
            User existingUser = new User { Id = "exampleuserid", Name = "exampleuser@keycloak" };
            Mock<IPersistence> persistenceMock = new Mock<IPersistence>(MockBehavior.Strict);
            persistenceMock.Setup(persistence => persistence.GetUserByExternalLogin(entry.Id, tokenResult.Subject)).Returns(existingUser);
            persistenceMock.Setup(persistence => persistence.AddAccessToken(It.IsAny<AccessToken>()));
            Mock<IBusinessLogicService> businessLogicServiceMock = new Mock<IBusinessLogicService>(MockBehavior.Strict);
            businessLogicServiceMock.Setup(service => service.SetNameOfPersonOfUser(existingUser.Id, "Example", null));
            OIDCLoginService oidcLoginService = CreateOIDCLoginService(entry, CreateOIDCServiceWhichReturns(tokenResult), persistenceMock.Object, businessLogicServiceMock.Object);
            OIDCInitiationDTO initiation = await oidcLoginService.InitiateLoginAsync(entry.Id);

            //act
            AccessToken accessToken = await oidcLoginService.ExchangeCodeAsync(entry.Id, "code", initiation.State);

            //assert
            Assert.AreEqual(existingUser.Id, accessToken.OwnerUserId);
            businessLogicServiceMock.Verify(service => service.SetNameOfPersonOfUser(existingUser.Id, "Example", null), Times.Once);
        }

        private static OIDCProviderEntry CreateProviderEntry()
        {
            return new OIDCProviderEntry
            {
                Id = "keycloak",
                DisplayName = "Keycloak",
                Authority = "https://identitymanagement.example.com/realms/example",
                ClientId = "opendms",
                ClientSecret = "example-client-secret",
                RedirectUri = "https://opendms.example.com/oidc-callback",
            };
        }

        private static IOIDCService CreateOIDCServiceWhichReturns(OIDCTokenResult tokenResult)
        {
            Mock<IOIDCService> oidcServiceMock = new Mock<IOIDCService>(MockBehavior.Strict);
            oidcServiceMock
                .Setup(service => service.InitiateLoginAsync(It.IsAny<OIDCProviderConfiguration>()))
                .ReturnsAsync(new OIDCAuthorizationRequest { AuthorizationUrl = "https://identitymanagement.example.com/auth", State = "state", CodeVerifier = "verifier", Nonce = "nonce" });
            oidcServiceMock
                .Setup(service => service.ExchangeCodeAsync(It.IsAny<OIDCProviderConfiguration>(), "code", "verifier"))
                .ReturnsAsync(tokenResult);
            return oidcServiceMock.Object;
        }

        private static OIDCLoginService CreateOIDCLoginService(OIDCProviderEntry entry, IOIDCService oidcService)
        {
            return CreateOIDCLoginService(entry, oidcService, new Mock<IPersistence>(MockBehavior.Strict).Object, new Mock<IBusinessLogicService>(MockBehavior.Strict).Object);
        }

        private static OIDCLoginService CreateOIDCLoginService(OIDCProviderEntry entry, IOIDCService oidcService, IPersistence persistence, IBusinessLogicService businessLogicService)
        {
            IPersistedAPIServerConfiguration<CodeUnitSpecificConfiguration> configuration = new PersistedAPIServerConfiguration<CodeUnitSpecificConfiguration>();
            configuration.ApplicationSpecificConfiguration = new CodeUnitSpecificConfiguration();
            configuration.ApplicationSpecificConfiguration.OIDCProviders = new List<OIDCProviderEntry> { entry };
            return new OIDCLoginService(configuration, oidcService, persistence, businessLogicService, new TimeService());
        }
    }
}
