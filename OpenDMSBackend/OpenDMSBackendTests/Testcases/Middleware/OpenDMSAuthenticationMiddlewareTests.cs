using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenDMSBackend.Core.Controller;
using OpenDMSBackend.Core.Middleware;
using System;
using System.Reflection;

namespace OpenDMSBackend.Tests.Testcases.Middleware
{
    [TestClass]
    public class OpenDMSAuthenticationMiddlewareTests
    {
        private static HttpContext GetContextForActionOf(Type controllerType)
        {
            DefaultHttpContext context = new DefaultHttpContext();
            ControllerActionDescriptor action = new ControllerActionDescriptor() { ControllerTypeInfo = controllerType.GetTypeInfo() };
            context.SetEndpoint(new Endpoint(null, new EndpointMetadataCollection(action), "test-endpoint"));
            return context;
        }

        /// <remarks>
        /// With an access-token which a user generated, nothing which concerns the account itself must be possible: logging in, changing the preferences and
        /// generating, listing or deleting access-tokens. All of that is in the user-controller.
        /// </remarks>
        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void UserAccessTokensAreNotAcceptedForTheUserController()
        {
            Assert.IsFalse(OpenDMSAuthenticationMiddleware.UserAccessTokensAreAccepted(GetContextForActionOf(typeof(UserController))));
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void UserAccessTokensAreAcceptedForTheOtherControllers()
        {
            Assert.IsTrue(OpenDMSAuthenticationMiddleware.UserAccessTokensAreAccepted(GetContextForActionOf(typeof(OpenDMSBackendController))));
            Assert.IsTrue(OpenDMSAuthenticationMiddleware.UserAccessTokensAreAccepted(GetContextForActionOf(typeof(ProfilePictureController))));
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void UserAccessTokensAreNotAcceptedForAnUnknownAction()
        {
            Assert.IsFalse(OpenDMSAuthenticationMiddleware.UserAccessTokensAreAccepted(new DefaultHttpContext()));
        }
    }
}
