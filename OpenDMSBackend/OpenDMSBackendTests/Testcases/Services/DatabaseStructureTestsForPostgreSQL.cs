using OpenDMSBackend.Core.Misc;
using OpenDMSBackend.Core.Services;
using OpenDMSBackend.Tests.TestUtilities;
using GRYLibrary.Core.APIServer.Services.Database;
using GRYLibrary.Core.APIServer.Services.Logger;
using GRYLibrary.Core.APIServer.Services.OtherServices;
using GRYLibrary.Core.APIServer.Utilities;
using GRYLibrary.Core.Misc.Migration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace OpenDMSBackend.Tests.Testcases.Services
{
    /// <summary>
    /// Runs all migrations against a real, freshly-reset PostgreSQL test-database and generates the PostgreSQL entity-relationship diagram of the resulting
    /// schema (read back from <c>information_schema</c>, not from the migration-SQL) as a <c>.plantuml</c> file for the reference-documentation.
    /// </summary>
    [TestClass]
    public class DatabaseStructureTestsForPostgreSQL
    {
        private DatabaseTestFrameworkForPostgreSQL? _DatabaseTestFramework;

        [TestInitialize]
        public void TestInitialize()
        {
            this._DatabaseTestFramework = OpenDMSBackend.Tests.TestUtilities.Utilities.GetDatabaseTestFrameworkForPostgreSQL();
        }

        [TestCleanup]
        public void TestCleanup()
        {
            this._DatabaseTestFramework?.Dispose();
            this._DatabaseTestFramework = null;
        }

        [TestMethod(DisplayName = nameof(GenerateDatabaseStructureDiagram))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public void GenerateDatabaseStructureDiagram()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                DatabaseTestFrameworkForPostgreSQL databaseTestFramework = this._DatabaseTestFramework!;

                //arrange
                databaseTestFramework.ResetDatabase();
                IGenericDatabaseInteractor databaseInteractor = databaseTestFramework.GenericDatabaseInteractor();
                IOpenDMSDatabaseInteractor codeunitSpecificDatabaseInteractor = databaseInteractor.Accept(new GetOpenDMSDatabaseInteractorVisitor());
                IList<MigrationInstance> migrations = codeunitSpecificDatabaseInteractor.GetAllMigrations();
                GRYMigrator migrator = new GRYMigrator(new TimeService(), migrations.ToList(), databaseInteractor);
                migrator.InitializeDatabaseAndMigrateIfRequired();

                string targetFile = Path.Combine(OpenDMSBackend.Tests.TestUtilities.Constants.GeneralConstants.CodeUnitFolder, "Other", "Reference", "ReferenceContent", "Articles", "Diagrams", "DatabaseStructure.PostgreSQL.plantuml");

                //act
                string plantUml = DatabaseStructureDiagramGenerator.Generate(codeunitSpecificDatabaseInteractor, ServerLog.GetTransientLog().Logger, "OpenDMSBackend - Database structure (PostgreSQL)", targetFile);

                //assert
                Assert.IsTrue(plantUml.Contains("@startuml"));
                Assert.IsTrue(plantUml.Contains("@enduml"));
                foreach (string expectedTable in new[] { "Users", "StorageLocations", "Folders", "Documents", "Settings", "DocumentVersion", "Tags", "Document_Tag", "Container_Containee", "AccessToken", "RefreshToken", "Roles", "User_Roles", "Role_InheritedRoles", "StorageLocations_User", "StorageLocation_UserPermission", "MetadataFieldDefinitions", "Document_MetadataValue", "UserSettingsTheme", "UserSettingsDefaultContainer", "UserSettingsTimeFormat", "UserSettingsCulture", "UserProfilePictures", "UserAccessTokens" })
                {
                    Assert.IsTrue(plantUml.Contains($"entity \"{expectedTable}\""));
                }
                Assert.IsFalse(plantUml.Contains("GRYMigrationInformation"));
                Assert.IsTrue(plantUml.Contains("}o--||"));
            }
        }
    }
}
