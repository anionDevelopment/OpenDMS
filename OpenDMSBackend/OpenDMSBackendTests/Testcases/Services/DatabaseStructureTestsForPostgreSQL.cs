using GRYLibrary.Core.APIServer.Services.Database;
using GRYLibrary.Core.APIServer.Services.Interfaces;
using GRYLibrary.Core.APIServer.Services.Logger;
using GRYLibrary.Core.APIServer.Services.OtherServices;
using GRYLibrary.Core.APIServer.Utilities;
using GRYLibrary.Core.Misc.Migration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenDMSBackend.Core.Misc;
using OpenDMSBackend.Core.Services;
using OpenDMSBackend.Tests.TestUtilities;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace OpenDMSBackend.Tests.Testcases.Services
{
    /// <summary>
    /// Generates <c>Other/Reference/ReferenceContent/Articles/Diagrams/DatabaseStructure.PostgreSQL.plantuml</c> from the
    /// actual PostgreSQL schema (tables, columns and foreign keys) after running all migrations on a real database.
    /// This is deliberately not based on static code-analysis of the migration-scripts: reading the schema back
    /// from the database itself is what guarantees the diagram matches what the migrations actually produce.
    /// A separate diagram is generated per database-type (see <c>DatabaseStructureTestsForMariaDB</c>) because
    /// MariaDB and PostgreSQL differ in the details of their column-types.
    /// </summary>
    [TestClass]
    public class DatabaseStructureTestsForPostgreSQL
    {
        private DatabaseTestFrameworkForPostgreSQL? _DatabaseFramework;

        [TestInitialize]
        public void TestInitialize()
        {
            this._DatabaseFramework = OpenDMSBackend.Tests.TestUtilities.Utilities.GetDatabaseTestFrameworkForPostgreSQL();
        }

        [TestCleanup]
        public void TestCleanup()
        {
            this._DatabaseFramework?.Dispose();
            this._DatabaseFramework = null;
        }

        [TestMethod]
        public void GenerateDatabaseStructureDiagram()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                // arrange: run all migrations against a real, freshly reset PostgreSQL database
                DatabaseTestFrameworkTemplate databaseTestFramework = this._DatabaseFramework!;
                databaseTestFramework.ResetDatabase();
                IGenericDatabaseInteractor databaseInteractor = databaseTestFramework.GenericDatabaseInteractor();
                IOpenDMSDatabaseInteractor openDMSDatabaseInteractor = databaseInteractor.Accept(new GetOpenDMSDatabaseInteractorVisitor());
                ITimeService timeService = new TimeService();
                IList<MigrationInstance> migrations = openDMSDatabaseInteractor.GetAllMigrations();
                GRYMigrator migrator = new GRYMigrator(timeService, migrations.ToList(), databaseInteractor);
                migrator.InitializeDatabaseAndMigrateIfRequired();

                string targetFile = Path.Combine(OpenDMSBackend.Tests.TestUtilities.Constants.GeneralConstants.CodeUnitFolder, "Other", "Reference", "ReferenceContent", "Articles", "Diagrams", "DatabaseStructure.PostgreSQL.plantuml");

                // act: read the resulting schema back from the database itself (not from the migration-scripts) and write the diagram
                string plantUml = DatabaseStructureDiagramGenerator.Generate(openDMSDatabaseInteractor, ServerLog.GetTransientLog().Logger, "OpenDMSBackend - Database structure (PostgreSQL)", targetFile);

                // assert: the diagram was written and reflects the actually-migrated schema
                Assert.IsTrue(plantUml.Contains("@startuml"));
                Assert.IsTrue(plantUml.Contains("@enduml"));
                foreach (string expectedTable in new[] { "Users", "StorageLocations", "Folders", "Documents", "Tags", "Document_Tag", "Container_Containee", "AccessToken", "RefreshToken", "Roles", "User_Roles", "Role_InheritedRoles", "StorageLocations_User" })
                {
                    Assert.IsTrue(plantUml.Contains($"entity \"{expectedTable}\""), $"Expected table '{expectedTable}' to exist in the migrated database schema.");
                }
                Assert.IsFalse(plantUml.Contains("GRYMigrationInformation"), "The migration-bookkeeping table must not appear in the domain-schema diagram.");
                Assert.IsTrue(plantUml.Contains("}o--||"), "Expected at least one foreign key relationship in the migrated schema.");
            }
        }
    }
}
