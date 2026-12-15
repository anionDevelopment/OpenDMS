using GRYLibrary.Core.APIServer.Utilities;
using GRYLibrary.Core.Misc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OpenDMSBackend.Core.Controller;
using OpenDMSBackend.Core.Model.BusinessTypes;
using OpenDMSBackend.Core.Services;
using OpenDMSBackend.Tests.TestUtilities;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json.Nodes;

namespace OpenDMSBackend.Tests.Testcases.Controller
{
    [TestClass]
    public class MCPControllerTests
    {
        private static IntegrationTestFramework StartServer()
        {
            Mock<IExampleDataCreator> exampleDataCreatorMock = new Mock<IExampleDataCreator>();
            return new IntegrationTestFramework(new IntegrationTestConfiguration((functionalInformation) =>
            {
                functionalInformation.WebApplicationBuilder.Services.Replace(new ServiceDescriptor(typeof(IExampleDataCreator), (_) => exampleDataCreatorMock.Object, ServiceLifetime.Singleton));
            }, true), true);
        }

        private static HttpResponseMessage Send(IntegrationTestFramework testFramework, HttpClient client, string message)
        {
            using StringContent content = new StringContent(message, new UTF8Encoding(false), "application/json");
            return client.PostAsync($"{testFramework.GetServerURL()}{MCPController.ControllerRoute}", content).WaitAndGetResult();
        }

        private static JsonObject SendRequest(IntegrationTestFramework testFramework, HttpClient client, string method, JsonObject parameters)
        {
            JsonObject request = new JsonObject() { ["jsonrpc"] = "2.0", ["id"] = 1, ["method"] = method, ["params"] = parameters };
            using HttpResponseMessage response = Send(testFramework, client, request.ToJsonString());
            string body = response.Content.ReadAsStringAsync().WaitAndGetResult();
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, body);
            JsonObject result = (JsonObject)JsonNode.Parse(body)!;
            Assert.AreEqual("2.0", (string)result["jsonrpc"]!);
            Assert.AreEqual(1, (int)result["id"]!);
            return result;
        }

        private static JsonObject CallTool(IntegrationTestFramework testFramework, HttpClient client, string name, JsonObject arguments)
        {
            JsonObject response = SendRequest(testFramework, client, "tools/call", new JsonObject() { ["name"] = name, ["arguments"] = arguments });
            Assert.IsNotNull(response["result"], response.ToJsonString());
            return (JsonObject)response["result"]!;
        }

        private static string GetText(JsonObject toolResult)
        {
            return (string)toolResult["content"]![0]!["text"]!;
        }

        private static HttpClient GetClientWithUserAccessToken(IntegrationTestFramework testFramework, User user, bool isAllowedToModify, bool isAllowedToRetrieveSensitiveData)
        {
            HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Add("X-Accesstoken", testFramework._BusinessLogicService!.GenerateUserAccessToken(user.Id, "test", null, new AccessTokenPermissions(isAllowedToModify, isAllowedToRetrieveSensitiveData)).Value);
            return client;
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void ServerSpeaksTheProtocol()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                // arrange
                using IntegrationTestFramework testFramework = StartServer();
                using HttpClient anonymousClient = testFramework.GetClient();
                using HttpClient client = testFramework.GetClient(testFramework.GetUser());

                // act & assert: a request without access-token is refused before any message is handled
                using (HttpResponseMessage response = Send(testFramework, anonymousClient, """{"jsonrpc":"2.0","id":1,"method":"tools/list"}"""))
                {
                    Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
                }

                // act & assert: initialize
                JsonObject initializeResult = (JsonObject)SendRequest(testFramework, client, "initialize", new JsonObject() { ["protocolVersion"] = "2025-06-18", ["capabilities"] = new JsonObject(), ["clientInfo"] = new JsonObject() { ["name"] = "test", ["version"] = "1" } })["result"]!;
                Assert.AreEqual("2025-06-18", (string)initializeResult["protocolVersion"]!);
                Assert.AreEqual("OpenDMSBackend", (string)initializeResult["serverInfo"]!["name"]!);
                Assert.IsNotNull(initializeResult["capabilities"]!["tools"]);
                JsonObject initializeResultForUnknownVersion = (JsonObject)SendRequest(testFramework, client, "initialize", new JsonObject() { ["protocolVersion"] = "1999-01-01" })["result"]!;
                Assert.AreEqual("2025-11-25", (string)initializeResultForUnknownVersion["protocolVersion"]!);

                // act & assert: a notification expects no response
                using (HttpResponseMessage response = Send(testFramework, client, """{"jsonrpc":"2.0","method":"notifications/initialized"}"""))
                {
                    Assert.AreEqual(HttpStatusCode.Accepted, response.StatusCode);
                    Assert.AreEqual(string.Empty, response.Content.ReadAsStringAsync().WaitAndGetResult());
                }

                // act & assert: ping
                Assert.AreEqual(0, ((JsonObject)SendRequest(testFramework, client, "ping", new JsonObject())["result"]!).Count);

                // act & assert: errors of the protocol
                Assert.AreEqual(-32601, (int)SendRequest(testFramework, client, "resources/list", new JsonObject())["error"]!["code"]!);
                Assert.AreEqual(-32602, (int)SendRequest(testFramework, client, "tools/call", new JsonObject() { ["name"] = "DoesNotExist" })["error"]!["code"]!);
                using (HttpResponseMessage response = Send(testFramework, client, "{not json"))
                {
                    Assert.AreEqual(-32700, (int)JsonNode.Parse(response.Content.ReadAsStringAsync().WaitAndGetResult())!["error"]!["code"]!);
                }
            }
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void EveryActionWhichIsUsableWithAUserAccessTokenIsOfferedAsTool()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                // arrange
                using IntegrationTestFramework testFramework = StartServer();
                using HttpClient client = testFramework.GetClient(testFramework.GetUser());

                // act
                JsonArray tools = (JsonArray)SendRequest(testFramework, client, "tools/list", new JsonObject())["result"]!["tools"]!;

                // assert
                string[] names = tools.Select(tool => (string)tool!["name"]!).ToArray();
                CollectionAssert.AllItemsAreUnique(names);
                string[] expectedNames = new Type[] { typeof(OpenDMSBackendController), typeof(ProfilePictureController) }
                    .SelectMany(controller => controller.GetMethods().Where(method => method.GetCustomAttributes(typeof(AuthenticateAttribute), false).Any()).Select(method => $"{controller.Name[..^"Controller".Length]}_{method.Name}"))
                    .ToArray();
                Assert.IsTrue(expectedNames.Length > 0);
                foreach (string expectedName in expectedNames)
                {
                    CollectionAssert.Contains(names, expectedName, $"{expectedName} is missing in: {string.Join(", ", names)}");
                }
                //the actions which must stay with the person themselves and the MCP-endpoint itself are no tools.
                Assert.IsFalse(names.Any(name => name.StartsWith("User_") || name.StartsWith("OIDC_") || name.StartsWith("MCP_")), string.Join(", ", names));

                JsonObject search = (JsonObject)tools.Single(tool => (string)tool!["name"]! == "OpenDMSBackend_Search")!;
                Assert.IsTrue((bool)search["annotations"]!["readOnlyHint"]!);
                StringAssert.Contains((string)search["description"]!, "GET /API/v");
                StringAssert.Contains((string)search["description"]!, "This tool returns sensitive data.");
                Assert.AreEqual("string", (string)search["inputSchema"]!["properties"]!["searchTerm"]!["type"]!);

                JsonObject addDocument = (JsonObject)tools.Single(tool => (string)tool!["name"]! == "OpenDMSBackend_AddDocument")!;
                Assert.IsFalse((bool)addDocument["annotations"]!["readOnlyHint"]!);
                Assert.AreEqual("base64", (string)addDocument["inputSchema"]!["properties"]!["content"]!["contentEncoding"]!);
                Assert.IsNotNull(addDocument["inputSchema"]!["properties"]!["containerId"]!["description"]);
                //a parameter of the path is always required, because the address of the action can not be built without it.
                CollectionAssert.Contains(((JsonArray)addDocument["inputSchema"]!["required"]!).Select(name => (string)name!).ToArray(), "containerId");
            }
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void ToolCallIsHandedToTheAction()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                // arrange
                using IntegrationTestFramework testFramework = StartServer();
                User user = testFramework.GetUser();
                using HttpClient client = testFramework.GetClient(user);
                string storageLocationName = "Storage location of the MCP-test";

                // act
                JsonObject addResult = CallTool(testFramework, client, "OpenDMSBackend_AddStorageLocation", new JsonObject() { ["name"] = storageLocationName });
                JsonObject listResult = CallTool(testFramework, client, "OpenDMSBackend_GetAllViewableStorageLocations", new JsonObject());
                JsonObject resultWithoutRequiredArgument = CallTool(testFramework, client, "OpenDMSBackend_AddStorageLocation", new JsonObject());
                JsonObject resultWithUnknownArgument = CallTool(testFramework, client, "OpenDMSBackend_GetAllViewableStorageLocations", new JsonObject() { ["unknown"] = 1 });

                // assert
                Assert.IsFalse((bool)addResult["isError"]!, addResult.ToJsonString());
                Assert.IsFalse((bool)listResult["isError"]!, listResult.ToJsonString());
                StringAssert.Contains(GetText(listResult), storageLocationName);
                //the tool returns what the REST-endpoint returns.
                string restResult = client.GetAsync($"{testFramework.GetServerURL()}{OpenDMSBackendController.ControllerRoute}/{nameof(OpenDMSBackendController.GetAllViewableStorageLocations)}").WaitAndGetResult().Content.ReadAsStringAsync().WaitAndGetResult();
                Assert.AreEqual(restResult, GetText(listResult));
                Assert.IsTrue((bool)resultWithoutRequiredArgument["isError"]!);
                Assert.IsTrue((bool)resultWithUnknownArgument["isError"]!);

                // act & assert: a binary body and a query
                string storageLocationId = GetText(addResult);
                JsonObject addDocumentResult = CallTool(testFramework, client, "OpenDMSBackend_AddDocument", new JsonObject()
                {
                    ["containerId"] = storageLocationId,
                    ["filename"] = "document.txt",
                    ["title"] = "Document of the MCP-test",
                    ["additionalOCRLanguages"] = new JsonArray(),
                    ["content"] = Convert.ToBase64String(Encoding.UTF8.GetBytes("content of the document")),
                });
                Assert.IsFalse((bool)addDocumentResult["isError"]!, addDocumentResult.ToJsonString());
                string documentId = GetText(addDocumentResult);
                JsonObject getDocumentResult = CallTool(testFramework, client, "OpenDMSBackend_GetDocument", new JsonObject() { ["id"] = documentId });
                Assert.IsFalse((bool)getDocumentResult["isError"]!, getDocumentResult.ToJsonString());
                StringAssert.Contains(GetText(getDocumentResult), "Document of the MCP-test");
            }
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void PermissionsOfTheUserAccessTokenAreCheckedForTheCalledAction()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                // arrange
                using IntegrationTestFramework testFramework = StartServer();
                User user = testFramework.GetUser();
                using HttpClient clientWithoutPermissions = GetClientWithUserAccessToken(testFramework, user, false, false);
                using HttpClient clientWhichMayModify = GetClientWithUserAccessToken(testFramework, user, true, false);

                // act
                JsonObject addResultWithoutPermission = CallTool(testFramework, clientWithoutPermissions, "OpenDMSBackend_AddStorageLocation", new JsonObject() { ["name"] = "refused" });
                JsonObject searchResultWithoutPermission = CallTool(testFramework, clientWithoutPermissions, "OpenDMSBackend_Search", new JsonObject() { ["searchTerm"] = "anything" });
                JsonObject addResultWithPermission = CallTool(testFramework, clientWhichMayModify, "OpenDMSBackend_AddStorageLocation", new JsonObject() { ["name"] = "permitted" });
                JsonObject searchResultWithOtherPermission = CallTool(testFramework, clientWhichMayModify, "OpenDMSBackend_Search", new JsonObject() { ["searchTerm"] = "anything" });
                JsonObject listResult = CallTool(testFramework, clientWithoutPermissions, "OpenDMSBackend_GetAllViewableStorageLocations", new JsonObject());

                // assert
                Assert.IsTrue((bool)addResultWithoutPermission["isError"]!);
                StringAssert.Contains(GetText(addResultWithoutPermission), "403");
                Assert.IsTrue((bool)searchResultWithoutPermission["isError"]!);
                StringAssert.Contains(GetText(searchResultWithoutPermission), "403");
                Assert.IsFalse((bool)addResultWithPermission["isError"]!, addResultWithPermission.ToJsonString());
                Assert.IsTrue((bool)searchResultWithOtherPermission["isError"]!);
                Assert.IsFalse((bool)listResult["isError"]!, listResult.ToJsonString());
                StringAssert.Contains(GetText(listResult), "permitted");
                Assert.IsFalse(GetText(listResult).Contains("refused"));
            }
        }
    }
}
