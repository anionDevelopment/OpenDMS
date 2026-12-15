using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenDMSBackend.Core.Constants;
using OpenDMSBackend.Core.MCP;
using System;
using System.Text;
using System.Text.Json.Nodes;

namespace OpenDMSBackend.Tests.Testcases.MCP
{
    [TestClass]
    public class MCPToolResultFactoryTests
    {
        private static JsonObject GetContent(JsonObject result)
        {
            return (JsonObject)result["content"]![0]!;
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void JsonResponseIsReturnedAsText()
        {
            // arrange
            MCPToolResultFactory factory = new MCPToolResultFactory();

            // act
            JsonObject result = factory.Create(new ControllerActionResponse("/API/v1/Example", 200, "application/json; charset=utf-8", Encoding.UTF8.GetBytes("{\"a\":1}")));

            // assert
            Assert.IsFalse((bool)result["isError"]!);
            Assert.AreEqual("text", (string)GetContent(result)["type"]!);
            Assert.AreEqual("{\"a\":1}", (string)GetContent(result)["text"]!);
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void EmptySuccessfulResponseStatesTheStatus()
        {
            // arrange
            MCPToolResultFactory factory = new MCPToolResultFactory();

            // act
            JsonObject result = factory.Create(new ControllerActionResponse("/API/v1/Example", 204, null, Array.Empty<byte>()));

            // assert
            Assert.IsFalse((bool)result["isError"]!);
            StringAssert.Contains((string)GetContent(result)["text"]!, "204");
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        [DataRow(400)]
        [DataRow(401)]
        [DataRow(403)]
        [DataRow(404)]
        [DataRow(500)]
        public void RefusedRequestIsMarkedAsError(int statusCode)
        {
            // arrange
            MCPToolResultFactory factory = new MCPToolResultFactory();

            // act
            JsonObject result = factory.Create(new ControllerActionResponse("/API/v1/Example", statusCode, null, Array.Empty<byte>()));

            // assert
            Assert.IsTrue((bool)result["isError"]!);
            StringAssert.Contains((string)GetContent(result)["text"]!, statusCode.ToString());
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void ImageIsReturnedAsImage()
        {
            // arrange
            MCPToolResultFactory factory = new MCPToolResultFactory();
            byte[] image = new byte[] { 1, 2, 3 };

            // act
            JsonObject result = factory.Create(new ControllerActionResponse("/API/v1/Example", 200, "image/png", image));

            // assert
            Assert.IsFalse((bool)result["isError"]!);
            Assert.AreEqual("image", (string)GetContent(result)["type"]!);
            Assert.AreEqual("image/png", (string)GetContent(result)["mimeType"]!);
            Assert.AreEqual(Convert.ToBase64String(image), (string)GetContent(result)["data"]!);
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void OtherBinaryResponseIsReturnedAsResource()
        {
            // arrange
            MCPToolResultFactory factory = new MCPToolResultFactory();
            byte[] file = new byte[] { 1, 2, 3 };

            // act
            JsonObject result = factory.Create(new ControllerActionResponse("/API/v1/Example?id=1", 200, "application/pdf", file));

            // assert
            Assert.IsFalse((bool)result["isError"]!);
            Assert.AreEqual("resource", (string)GetContent(result)["type"]!);
            Assert.AreEqual($"{CodeUnitSpecificConstants.MCPResourceScheme}:///API/v1/Example?id=1", (string)GetContent(result)["resource"]!["uri"]!);
            Assert.AreEqual("application/pdf", (string)GetContent(result)["resource"]!["mimeType"]!);
            Assert.AreEqual(Convert.ToBase64String(file), (string)GetContent(result)["resource"]!["blob"]!);
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void TooLargeBinaryResponseIsRefused()
        {
            // arrange
            MCPToolResultFactory factory = new MCPToolResultFactory();

            // act
            JsonObject result = factory.Create(new ControllerActionResponse("/API/v1/Example", 200, "application/pdf", new byte[CodeUnitSpecificConstants.MCPMaximalSizeOfBinaryToolResultInBytes + 1]));

            // assert
            Assert.IsTrue((bool)result["isError"]!);
            Assert.AreEqual("text", (string)GetContent(result)["type"]!);
        }
    }
}
