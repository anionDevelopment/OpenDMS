using GRYLibrary.Core.APIServer.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenDMSBackend.Core.Controller;
using OpenDMSBackend.Core.Middleware;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace OpenDMSBackend.Tests.Testcases.Middleware
{
    [TestClass]
    public class OpenDMSAuthorizationMiddlewareTests
    {
        /// <summary>The actions which only read, although they are not called with GET.</summary>
        private static readonly ISet<string> _ReadingActionsWhichAreNotCalledWithGet = new HashSet<string>() { nameof(OpenDMSBackendController.GetTags) };

        /// <summary>The actions which return the content, the preview or the summaries of documents.</summary>
        private static readonly ISet<string> _ActionsWhichRetrieveSensitiveData = new HashSet<string>() {
            nameof(OpenDMSBackendController.GetDocument),
            nameof(OpenDMSBackendController.GetDocumentFromReadableId),
            nameof(OpenDMSBackendController.GetDocumentPreview),
            nameof(OpenDMSBackendController.GetLatestDocuments),
            nameof(OpenDMSBackendController.GetVersionHistory),
            nameof(OpenDMSBackendController.Search),
        };

        private static HttpContext GetContextForAction(Type controllerType, string actionName, AccessTokenPermissions? permissionsOfUserAccessToken)
        {
            DefaultHttpContext context = new DefaultHttpContext();
            ControllerActionDescriptor action = new ControllerActionDescriptor() { ControllerTypeInfo = controllerType.GetTypeInfo(), MethodInfo = controllerType.GetMethod(actionName)! };
            context.SetEndpoint(new Endpoint(null, new EndpointMetadataCollection(action), "test-endpoint"));
            if (permissionsOfUserAccessToken != null)
            {
                context.Items[OpenDMSAuthenticationMiddleware.UserAccessTokenPermissionsInformationName] = permissionsOfUserAccessToken;
            }
            return context;
        }

        private static IEnumerable<MethodInfo> GetActions(Type controllerType)
        {
            return controllerType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly).Where(method => method.GetCustomAttribute<Microsoft.AspNetCore.Mvc.RouteAttribute>() != null);
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        [DataRow(typeof(OpenDMSBackendController), nameof(OpenDMSBackendController.GetFolder), false, false, true)]
        [DataRow(typeof(OpenDMSBackendController), nameof(OpenDMSBackendController.GetTags), false, false, true)]
        [DataRow(typeof(OpenDMSBackendController), nameof(OpenDMSBackendController.GetDocument), false, false, false)]
        [DataRow(typeof(OpenDMSBackendController), nameof(OpenDMSBackendController.GetDocument), true, false, false)]
        [DataRow(typeof(OpenDMSBackendController), nameof(OpenDMSBackendController.GetDocument), false, true, true)]
        [DataRow(typeof(OpenDMSBackendController), nameof(OpenDMSBackendController.Search), false, true, true)]
        [DataRow(typeof(OpenDMSBackendController), nameof(OpenDMSBackendController.Search), true, false, false)]
        [DataRow(typeof(OpenDMSBackendController), nameof(OpenDMSBackendController.AddDocument), false, true, false)]
        [DataRow(typeof(OpenDMSBackendController), nameof(OpenDMSBackendController.AddDocument), true, false, true)]
        [DataRow(typeof(OpenDMSBackendController), nameof(OpenDMSBackendController.HardDelete), false, true, false)]
        [DataRow(typeof(OpenDMSBackendController), nameof(OpenDMSBackendController.SetGeneralSettings), false, true, false)]
        [DataRow(typeof(ProfilePictureController), nameof(ProfilePictureController.GetProfilePicture), false, false, true)]
        [DataRow(typeof(ProfilePictureController), nameof(ProfilePictureController.SetProfilePicturesFromGravatarAreEnabled), false, true, false)]
        public void UserAccessTokenIsOnlyPermittedWithinItsPermissions(Type controllerType, string actionName, bool isAllowedToModify, bool isAllowedToRetrieveSensitiveData, bool expectedResult)
        {
            // arrange
            HttpContext context = GetContextForAction(controllerType, actionName, new AccessTokenPermissions(isAllowedToModify, isAllowedToRetrieveSensitiveData));

            // act
            bool actualResult = OpenDMSAuthorizationMiddleware.UserAccessTokenIsPermittedToCallAction(context);

            // assert
            Assert.AreEqual(expectedResult, actualResult);
        }

        /// <remarks>
        /// The permissions only restrict the access-tokens which users generate. The access-token of a login is not affected.
        /// </remarks>
        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void RequestWithoutUserAccessTokenIsNotRestricted()
        {
            Assert.IsTrue(OpenDMSAuthorizationMiddleware.UserAccessTokenIsPermittedToCallAction(GetContextForAction(typeof(OpenDMSBackendController), nameof(OpenDMSBackendController.AddDocument), null)));
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void UserAccessTokenIsNotPermittedForAnUnknownAction()
        {
            // arrange
            DefaultHttpContext context = new DefaultHttpContext();
            context.Items[OpenDMSAuthenticationMiddleware.UserAccessTokenPermissionsInformationName] = new AccessTokenPermissions(true, true);

            // act & assert
            Assert.IsFalse(OpenDMSAuthorizationMiddleware.UserAccessTokenIsPermittedToCallAction(context));
        }

        /// <remarks>
        /// An action which is not marked as read-only requires the permission to modify. This testcase ensures that the marking follows the http-method
        /// (with the listed exceptions), so that a new action can neither be forgotten (a reading action which requires the permission to modify) nor be marked wrongly.
        /// </remarks>
        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void ExactlyTheReadingActionsAreMarkedAsReadOnly()
        {
            foreach (Type controllerType in new[] { typeof(OpenDMSBackendController), typeof(ProfilePictureController) })
            {
                foreach (MethodInfo action in GetActions(controllerType))
                {
                    bool isCalledWithGet = !action.GetCustomAttributes<HttpMethodAttribute>().Any(attribute => attribute is not Microsoft.AspNetCore.Mvc.HttpGetAttribute);
                    bool onlyReads = isCalledWithGet || _ReadingActionsWhichAreNotCalledWithGet.Contains(action.Name);
                    Assert.AreEqual(onlyReads, !AccessTokenPermissionCheck.ModifiesData(action), $"{controllerType.Name}.{action.Name}");
                }
            }
        }

        /// <remarks>
        /// The content, the preview and the summaries of documents are the sensitive data of OpenDMS. Every action which returns them has to be marked.
        /// </remarks>
        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void ExactlyTheActionsWhichReturnDocumentsAreMarkedAsRetrievingSensitiveData()
        {
            foreach (Type controllerType in new[] { typeof(OpenDMSBackendController), typeof(ProfilePictureController) })
            {
                foreach (MethodInfo action in GetActions(controllerType))
                {
                    Assert.AreEqual(_ActionsWhichRetrieveSensitiveData.Contains(action.Name), AccessTokenPermissionCheck.RetrievesSensitiveData(action), $"{controllerType.Name}.{action.Name}");
                }
            }
        }
    }
}
