using GRYLibrary.Core.Misc.MetaConfiguration.Migrations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenDMSBackend.Core.Constants;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Xsl;

namespace OpenDMSBackend.Tests.Testcases.Configuration
{
    /// <summary>
    /// Testcases for the configuration-file-migrations of this codeunit.
    /// </summary>
    [TestClass]
    public class ConfigurationFileMigrationTests
    {
        /// <summary>
        /// A configuration-file with the structure which was written before the rotation of the logfiles existed, reduced to the parts which are relevant for the migrations.
        /// The logfile-target of MigratedLogConfiguration already has the properties which are added by the migration.
        /// </summary>
        private const string ConfigurationFileWithOldStructure = @"<?xml version=""1.0"" encoding=""utf-8""?>
<PersistedAPIServerConfiguration xmlns:exs=""https://extendedxmlserializer.github.io/v2"" xmlns:ns4=""clr-namespace:GRYLibrary.Core.Logging.GRYLogger.ConcreteLogTargets;assembly=GRYLibrary"">
  <ApplicationLogConfiguration Enabled=""true"">
    <LogTargets Capacity=""2"">
      <ns4:Console exs:identity=""1"" Enabled=""true"" />
      <ns4:LogFile exs:identity=""2"" MaxLogFileSizeInBytes=""0""><File FilePath=""Server.log"" /></ns4:LogFile>
    </LogTargets>
  </ApplicationLogConfiguration>
  <ApplicationSpecificConfiguration>
    <ConfigurationForDLoggingMiddleware>
      <RequestsLogConfiguration Enabled=""true"">
        <LogTargets Capacity=""2"">
          <ns4:LogFile exs:identity=""2"" MaxLogFileSizeInBytes=""0""><File FilePath=""./Requests.log"" /></ns4:LogFile>
        </LogTargets>
      </RequestsLogConfiguration>
    </ConfigurationForDLoggingMiddleware>
    <AuditLogConfiguration Enabled=""true"">
      <LogTargets Capacity=""2"">
        <ns4:LogFile exs:identity=""2"" MaxLogFileSizeInBytes=""0""><File FilePath=""./Audit.log"" /></ns4:LogFile>
      </LogTargets>
    </AuditLogConfiguration>
    <MigratedLogConfiguration Enabled=""true"">
      <LogTargets Capacity=""2"">
        <ns4:LogFile exs:identity=""2"" RotationInterval=""PT1H"" RetentionOfRotatedLogFilesInDays=""30""><File FilePath=""./Migrated.log"" /></ns4:LogFile>
      </LogTargets>
    </MigratedLogConfiguration>
  </ApplicationSpecificConfiguration>
</PersistedAPIServerConfiguration>";

        private static IList<ConfigurationFileMigration> LoadMigrations()
        {
            return ConfigurationFileMigration.LoadFromEmbeddedResources(typeof(CodeUnitSpecificConstants).Assembly, CodeUnitSpecificConstants.ConfigurationFileMigrationsResourceNamePrefix);
        }

        private static string ApplyMigrations(string configurationFileContent)
        {
            string result = configurationFileContent;
            foreach (ConfigurationFileMigration migration in LoadMigrations())
            {
                XslCompiledTransform transformation = new XslCompiledTransform();
                using (XmlReader xsltReader = XmlReader.Create(new StringReader(migration.XSLT)))
                {
                    transformation.Load(xsltReader);
                }
                StringWriter stringWriter = new StringWriter();
                using (XmlReader contentReader = XmlReader.Create(new StringReader(result)))
                using (XmlWriter writer = XmlWriter.Create(stringWriter, transformation.OutputSettings))
                {
                    transformation.Transform(contentReader, writer);
                }
                result = stringWriter.ToString();
            }
            return result;
        }

        private static XElement GetLogFile(XDocument document, string nameOfLogConfiguration)
        {
            return document.Descendants().Single(element => element.Name.LocalName == nameOfLogConfiguration).Descendants().Single(element => element.Name.LocalName == "LogFile");
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void MigrationsAreEmbeddedResources()
        {
            // act
            IList<ConfigurationFileMigration> migrations = LoadMigrations();

            // assert
            Assert.AreEqual(CodeUnitSpecificConstants.ConfigurationFileMigrationsResourceNamePrefix + "Migration000001", migrations[0].Name);
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void MigrationSwitchesOnTheRotationOfTheLogFiles()
        {
            // arrange
            string expectedRotationInterval = XmlConvert.ToString(CodeUnitSpecificConstants.RotationIntervalOfLogFiles);
            string expectedRetention = CodeUnitSpecificConstants.RetentionOfRotatedLogFilesInDays.ToString(CultureInfo.InvariantCulture);

            // act
            XDocument migrated = XDocument.Parse(ApplyMigrations(ConfigurationFileWithOldStructure));

            // assert
            foreach (string nameOfLogConfiguration in new string[] { "ApplicationLogConfiguration", "RequestsLogConfiguration" })
            {
                Assert.AreEqual(expectedRotationInterval, GetLogFile(migrated, nameOfLogConfiguration).Attribute("RotationInterval")!.Value);
                Assert.AreEqual(expectedRetention, GetLogFile(migrated, nameOfLogConfiguration).Attribute("RetentionOfRotatedLogFilesInDays")!.Value);
            }
            Assert.AreEqual(CodeUnitSpecificConstants.RetentionOfRotatedAuditLogFilesInDays.ToString(CultureInfo.InvariantCulture), GetLogFile(migrated, "AuditLogConfiguration").Attribute("RetentionOfRotatedLogFilesInDays")!.Value);
            Assert.AreEqual(expectedRotationInterval, GetLogFile(migrated, "AuditLogConfiguration").Attribute("RotationInterval")!.Value);
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void MigrationDoesNotChangeExistingRotationSettings()
        {
            // act
            XDocument migrated = XDocument.Parse(ApplyMigrations(ConfigurationFileWithOldStructure));

            // assert
            Assert.AreEqual("PT1H", GetLogFile(migrated, "MigratedLogConfiguration").Attribute("RotationInterval")!.Value);
            Assert.AreEqual("30", GetLogFile(migrated, "MigratedLogConfiguration").Attribute("RetentionOfRotatedLogFilesInDays")!.Value);
        }

        [TestMethod]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public void MigrationsAreIdempotent()
        {
            // arrange
            string migratedOnce = ApplyMigrations(ConfigurationFileWithOldStructure);

            // act
            string migratedTwice = ApplyMigrations(migratedOnce);

            // assert
            Assert.AreEqual(migratedOnce, migratedTwice);
        }
    }
}
