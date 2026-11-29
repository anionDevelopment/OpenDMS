using GRYLibrary.Core.Misc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OpenDMSBackend.Core.Controller;
using OpenDMSBackend.Core.Services;
using OpenDMSBackend.Tests.TestUtilities;
using System.Net;
using System.Net.Http;

namespace OpenDMSBackend.Tests.Testcases.Controller
{
    [TestClass]
    public class OIDCControllerTests
    {
        /// <summary>
        /// Ensures that the <see cref="OIDCController"/> can be created by the dependency-injection-container of the real server (all its constructor-dependencies are registered) and returns the configured providers.
        /// </summary>
        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void GetOIDCProvidersIsWorking()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                // arrange
                Mock<IExampleDataCreator> exampleDataCreatorMock = new Mock<IExampleDataCreator>();
                using (IntegrationTestFramework testFramework = new IntegrationTestFramework(new IntegrationTestConfiguration((functionalInformation) =>
                {
                    ServiceDescriptor exampleDataCreatorMockDescriptor =
                        new ServiceDescriptor(
                            typeof(IExampleDataCreator),
                            (_) => exampleDataCreatorMock.Object,
                            ServiceLifetime.Singleton);
                    functionalInformation.WebApplicationBuilder.Services.Replace(exampleDataCreatorMockDescriptor);
                }, true), true))
                {
                    string getOIDCProvidersUrl = $"{testFramework.GetServerURL()}{OIDCController.ControllerRoute}/{nameof(OIDCController.GetOIDCProviders)}";
                    using (HttpClient client = testFramework.GetClient())
                    {
                        // act
                        HttpResponseMessage response = client.GetAsync(getOIDCProvidersUrl).WaitAndGetResult();

                        // assert
                        string contentString = response.Content.ReadAsStringAsync().WaitAndGetResult();
                        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, $"Got response-code \"{response.StatusCode}\". Response-body: \"{contentString}\"");
                    }
                }
            }
        }
    }
}
