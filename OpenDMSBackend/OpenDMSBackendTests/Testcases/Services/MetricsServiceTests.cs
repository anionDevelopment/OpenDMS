using GRYLibrary.Core.APIServer;
using GRYLibrary.Core.APIServer.ExecutionModes;
using GRYLibrary.Core.APIServer.Services.OtherServices;
using GRYLibrary.Core.APIServer.Settings;
using GRYLibrary.Core.APIServer.Settings.Configuration;
using GRYLibrary.Core.Logging.GRYLogger;
using GRYLibrary.Core.Misc;
using GRYLibrary.Core.Misc.Strings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenDMSBackend.Core.BackgroundServices;
using OpenDMSBackend.Core.Configuration;
using OpenDMSBackend.Core.Constants;
using OpenDMSBackend.Core.Misc.Logger;
using OpenDMSBackend.Core.Model.BusinessTypes;
using OpenDMSBackend.Core.Services;
using Prometheus;
using System;
using System.Collections.Generic;

namespace OpenDMSBackend.Tests.Testcases.Services
{
    [TestClass]
    public class MetricsServiceTests
    {
        private static MetricsService CreateMetricsService(out TransientPersistence persistence)
        {
            ApplicationConstants<CodeUnitSpecificConstants> constants = new ApplicationConstants<CodeUnitSpecificConstants>(GeneralConstants.CodeUnitName, GeneralConstants.CodeUnitVersion, Version3.Parse(GeneralConstants.CodeUnitVersion), TestRun.Instance, OpenDMSBackend.Core.Misc.Utilities.GetEnvironmentTargetType(), new CodeUnitSpecificConstants());
            constants.BaseFolder = APIServer<CodeUnitSpecificConstants, PersistedAPIServerConfiguration<CodeUnitSpecificConfiguration>, CommandlineParameter>.GetDefaultBaseFolder(constants, true);
            IMetricsServiceLog logger = new MetricsServiceLog(new GRYLogConfiguration(true), constants.GetLogFolder());
            TimeService timeService = new TimeService();
            persistence = OpenDMSBackend.Tests.TestUtilities.Utilities.GetTransientPersistence(timeService).Item1;
            //every testcase uses its own registry, so that the values of one testcase do not influence the values of another testcase.
            return new MetricsService(constants, logger, persistence, timeService, Metrics.WithCustomRegistry(Metrics.NewCustomRegistry()));
        }

        private static Document CreateDocument(IPersistence persistence, string containerId, int contentSizeInBytes, string ocrContent)
        {
            Document document = new Document(Guid.NewGuid().ToString(), OneLineString.From("title"), OneLineString.From("Filename.pdf"), OneLineString.From("Filename.pdf"), new DateTimeOffset(2025, 08, 06, 20, 00, 00, TimeSpan.Zero), 1, new HashSet<Tag>(), OneLineString.From("application/pdf"), new byte[contentSizeInBytes], ocrContent, new byte[] { 1, 2 }, false, default, default, CodeUnitSpecificConstants.RolenameUsers, new HashSet<string>(), "added-by-user-id");
            persistence.CreateDocument(document);
            persistence.SetParentOfContainee(document, containerId);
            return document;
        }

        [TestMethod(DisplayName = nameof(CalculateMetricsTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void CalculateMetricsTest()
        {
            //arrange
            MetricsService metricsService = CreateMetricsService(out TransientPersistence persistence);
            string storageLocationWithFieldsId = persistence.AddStoragLocation("with-fields");
            string emptyStorageLocationId = persistence.AddStoragLocation("empty");
            persistence.CreateMetadataFieldDefinition(new MetadataFieldDefinition(Guid.NewGuid().ToString(), storageLocationWithFieldsId, "sender", MetadataFieldType.String));
            string tagId = Guid.NewGuid().ToString();
            persistence.CreateTag(new Tag(tagId, "Invoice", new ExtendedColor(0xFF0000), null));
            Document documentWithTag = CreateDocument(persistence, storageLocationWithFieldsId, 10, "extracted text");
            persistence.AssignTag(documentWithTag.Id, tagId);
            Document documentWithoutText = CreateDocument(persistence, storageLocationWithFieldsId, 20, string.Empty);
            Document olderVersion = CreateDocument(persistence, storageLocationWithFieldsId, 40, "extracted text");
            olderVersion.IsLatestVersion = false;
            Document softDeletedDocument = CreateDocument(persistence, storageLocationWithFieldsId, 80, "extracted text");
            persistence.SoftDelete(softDeletedDocument.Id);
            Document hardDeletedDocument = CreateDocument(persistence, storageLocationWithFieldsId, 160, "extracted text");
            persistence.HardDelete(hardDeletedDocument.Id);

            //act
            metricsService.CalculateMetrics();

            //assert
            Assert.AreEqual(2, metricsService.AmountOfNotDeletedDocuments.Value);
            Assert.AreEqual(1, metricsService.AmountOfSoftDeletedDocuments.Value);
            Assert.AreEqual(1, metricsService.AmountOfHardDeletedDocuments.Value);
            Assert.AreEqual(1, metricsService.AmountOfDocumentsWithoutExtractedText.Value);
            Assert.AreEqual(2, metricsService.AmountOfStorageLocations.Value);
            Assert.AreEqual(0, metricsService.AmountOfFolders.Value);
            Assert.AreEqual(1, metricsService.AmountOfTags.Value);
            Assert.AreEqual(1, metricsService.AmountOfMetadataFieldDefinitions.Value);
            //the hard-deleted document has no content anymore, so only 10+20+40+80 bytes are used.
            Assert.AreEqual(150, metricsService.UsedStorage.Value);
            Assert.AreEqual(40, metricsService.UsedStorageOfOlderVersions.Value);
            Assert.AreEqual(150, metricsService.UsedStorageByStorageLocation.WithLabels(storageLocationWithFieldsId).Value);
            Assert.AreEqual(0, metricsService.UsedStorageByStorageLocation.WithLabels(emptyStorageLocationId).Value);
            //only the not-deleted latest versions are relevant for the data-quality: documentWithoutText has neither a tag nor a metadata-value, documentWithTag has no metadata-value.
            Assert.AreEqual(1, metricsService.AmountOfDocumentsWithoutTags.Value);
            Assert.AreEqual(2, metricsService.AmountOfDocumentsWithoutMetadataValues.Value);
        }

        [TestMethod(DisplayName = nameof(ExpensiveMetricsAreNotRecalculatedBeforeTheirIntervalTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void ExpensiveMetricsAreNotRecalculatedBeforeTheirIntervalTest()
        {
            //arrange
            MetricsService metricsService = CreateMetricsService(out TransientPersistence persistence);
            string storageLocationId = persistence.AddStoragLocation("storage-location");
            CreateDocument(persistence, storageLocationId, 10, "extracted text");
            metricsService.CalculateMetrics();
            CreateDocument(persistence, storageLocationId, 20, "extracted text");

            //act
            metricsService.CalculateMetrics();

            //assert
            //the cheap metrics are recalculated in every iteration, the expensive ones only after their interval.
            Assert.AreEqual(2, metricsService.AmountOfNotDeletedDocuments.Value);
            Assert.AreEqual(10, metricsService.UsedStorage.Value);
        }
    }
}
