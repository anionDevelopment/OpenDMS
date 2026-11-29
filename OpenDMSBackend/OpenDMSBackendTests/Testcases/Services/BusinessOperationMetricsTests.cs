using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenDMSBackend.Core.Services;
using Prometheus;
using System;
using System.Collections.Generic;

namespace OpenDMSBackend.Tests.Testcases.Services
{
    [TestClass]
    public class BusinessOperationMetricsTests
    {
        private static BusinessOperationMetrics CreateBusinessOperationMetrics()
        {
            //every testcase uses its own registry, so that the values of one testcase do not influence the values of another testcase.
            return new BusinessOperationMetrics(Metrics.WithCustomRegistry(Metrics.NewCustomRegistry()));
        }

        [TestMethod(DisplayName = nameof(SearchWithResultIsMeasuredTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void SearchWithResultIsMeasuredTest()
        {
            //arrange
            BusinessOperationMetrics metrics = CreateBusinessOperationMetrics();
            IList<string> expectedResult = new List<string>() { "document-id" };

            //act
            IList<string> actualResult = metrics.MeasureSearch(() => expectedResult);

            //assert
            Assert.AreSame(expectedResult, actualResult);
            Assert.AreEqual(1, metrics.SearchDuration.Count);
            Assert.AreEqual(0, metrics.SearchesWithoutResults.Value);
        }

        [TestMethod(DisplayName = nameof(SearchWithoutResultIsCountedTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void SearchWithoutResultIsCountedTest()
        {
            //arrange
            BusinessOperationMetrics metrics = CreateBusinessOperationMetrics();

            //act
            metrics.MeasureSearch(() => new List<string>());

            //assert
            Assert.AreEqual(1, metrics.SearchDuration.Count);
            Assert.AreEqual(1, metrics.SearchesWithoutResults.Value);
        }

        [TestMethod(DisplayName = nameof(SuccessfulOCRRequestIsMeasuredTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void SuccessfulOCRRequestIsMeasuredTest()
        {
            //arrange
            BusinessOperationMetrics metrics = CreateBusinessOperationMetrics();
            double requestsInProgressWhileRunning = -1;

            //act
            string result = metrics.MeasureOCR(() =>
            {
                requestsInProgressWhileRunning = metrics.OCRRequestsInProgress.Value;
                return "extracted text";
            });

            //assert
            Assert.AreEqual("extracted text", result);
            Assert.AreEqual(1, requestsInProgressWhileRunning);
            Assert.AreEqual(0, metrics.OCRRequestsInProgress.Value);
            Assert.AreEqual(1, metrics.OCRDuration.Count);
            Assert.AreEqual(0, metrics.OCRFailures.Value);
        }

        [TestMethod(DisplayName = nameof(FailedOCRRequestIsCountedAndRethrownTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void FailedOCRRequestIsCountedAndRethrownTest()
        {
            //arrange
            BusinessOperationMetrics metrics = CreateBusinessOperationMetrics();

            //act & assert
            Assert.ThrowsExactly<InvalidOperationException>(() => metrics.MeasureOCR(() => throw new InvalidOperationException("OCR-service not reachable")));
            Assert.AreEqual(1, metrics.OCRFailures.Value);
            Assert.AreEqual(0, metrics.OCRRequestsInProgress.Value);
            Assert.AreEqual(1, metrics.OCRDuration.Count);
        }
    }
}
