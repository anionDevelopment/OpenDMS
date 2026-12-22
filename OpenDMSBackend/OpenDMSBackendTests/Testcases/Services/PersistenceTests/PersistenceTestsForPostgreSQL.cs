using GRYLibrary.Core.APIServer.Utilities;
using GRYLibrary.Core.Misc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenDMSBackend.Tests.TestUtilities;

namespace OpenDMSBackend.Tests.Testcases.Services.PersistenceTests
{
    [TestClass]
    public class PersistenceTestsForPostgreSQL : PersistenceTestsBaseForDatabase
    {

        private DatabaseTestFrameworkForPostgreSQL? _DatabaseFramework;

        [TestInitialize]
        public void TestInitialize()
        {
            _DatabaseFramework = OpenDMSBackend.Tests.TestUtilities.Utilities.GetDatabaseTestFrameworkForPostgreSQL();
        }

        [TestCleanup]
        public void TestCleanup()
        {
            _DatabaseFramework?.Dispose();
            _DatabaseFramework = null;
        }

        protected override DatabaseTestFrameworkTemplate GetDatabaseTestFramework()
        {
            return _DatabaseFramework!;
        }


        [TestMethod(DisplayName = nameof(DatabasePersistenceCreateDocumentTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void DatabasePersistenceCreateDocumentTest()
        {
            this.DatabasePersistenceCreateDocument();
        }


        [TestMethod(DisplayName = nameof(GetAmountOfDocumentsTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void GetAmountOfDocumentsTest()
        {
            this.GetAmountOfDocuments();
        }


        [TestMethod(DisplayName = nameof(PersistDocumentTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void PersistDocumentTest()
        {
            this.PersistDocument();
        }

        [TestMethod(DisplayName = nameof(AddStorageLocationTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void AddStorageLocationTest()
        {
            this.AddStorageLocation();
        }

        [TestMethod(DisplayName = nameof(AddFolderTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void AddFolderTest()
        {
            this.AddFolder();
        }

        [TestMethod(DisplayName = nameof(RenameStorageLocationTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void RenameStorageLocationTest()
        {
            this.RenameStorageLocation();
        }

        [TestMethod(DisplayName = nameof(RenameFolderTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void RenameFolderTest()
        {
            this.RenameFolder();
        }

        [TestMethod(DisplayName = nameof(UpdateTagTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void UpdateTagTest()
        {
            this.UpdateTag();
        }

        [TestMethod(DisplayName = nameof(DeleteTagTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void DeleteTagTest()
        {
            this.DeleteTag();
        }

        [TestMethod(DisplayName = nameof(UpdateMetadataFieldDefinitionTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void UpdateMetadataFieldDefinitionTest()
        {
            this.UpdateMetadataFieldDefinition();
        }

        [TestMethod(DisplayName = nameof(CreateTagTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void CreateTagTest()
        {
            this.CreateTag();
        }

        [TestMethod(DisplayName = nameof(GetAllDocumentIdsTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void GetAllDocumentIdsTest()
        {
            this.GetAllDocumentIds();
        }

        [TestMethod(DisplayName = nameof(HardDeleteDocumentTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void HardDeleteDocumentTest()
        {
            this.HardDeleteDocument();
        }

        [TestMethod(DisplayName = nameof(UserCanNotDoAdministratorOnlyActionTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void UserCanNotDoAdministratorOnlyActionTest()
        {
            this.UserCanNotDoAdministratorOnlyAction();
        }

        [TestMethod(DisplayName = nameof(LoginOfLocalUserCreatesAccessTokenOfThatUserTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void LoginOfLocalUserCreatesAccessTokenOfThatUserTest()
        {
            this.LoginOfLocalUserCreatesAccessTokenOfThatUser();
        }

        [TestMethod(DisplayName = nameof(NameOfPersonOfExternalUserIsStoredTrimmedAndLoadedTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void NameOfPersonOfExternalUserIsStoredTrimmedAndLoadedTest()
        {
            this.NameOfPersonOfExternalUserIsStoredTrimmedAndLoaded();
        }

        [TestMethod(DisplayName = nameof(UserAccessTokensAreGeneratedCheckedAndDeletedTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void UserAccessTokensAreGeneratedCheckedAndDeletedTest()
        {
            this.UserAccessTokensAreGeneratedCheckedAndDeleted();
        }

        [TestMethod(DisplayName = nameof(ThemeOfUserIsStoredAndOnlyAcceptsColorSchemesTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void ThemeOfUserIsStoredAndOnlyAcceptsColorSchemesTest()
        {
            this.ThemeOfUserIsStoredAndOnlyAcceptsColorSchemes();
        }

        [TestMethod(DisplayName = nameof(TimeFormatOfUserIsStoredAndOnlyAcceptsDefinedFormatsTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void TimeFormatOfUserIsStoredAndOnlyAcceptsDefinedFormatsTest()
        {
            this.TimeFormatOfUserIsStoredAndOnlyAcceptsDefinedFormats();
        }

        [TestMethod(DisplayName = nameof(CultureOfUserIsStoredAndOnlyAcceptsCultureIdentifiersTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void CultureOfUserIsStoredAndOnlyAcceptsCultureIdentifiersTest()
        {
            this.CultureOfUserIsStoredAndOnlyAcceptsCultureIdentifiers();
        }

        [TestMethod(DisplayName = nameof(ProfilePictureOfUserIsStoredAndReplacedTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void ProfilePictureOfUserIsStoredAndReplacedTest()
        {
            this.ProfilePictureOfUserIsStoredAndReplaced();
        }

        [TestMethod(DisplayName = nameof(DefaultContainerOfUserIsStoredReplacedAndRemovedTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void DefaultContainerOfUserIsStoredReplacedAndRemovedTest()
        {
            this.DefaultContainerOfUserIsStoredReplacedAndRemoved();
        }

        [TestMethod(DisplayName = nameof(DefaultContainerMustBeAContainerWhichTheUserIsAllowedToChangeTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void DefaultContainerMustBeAContainerWhichTheUserIsAllowedToChangeTest()
        {
            this.DefaultContainerMustBeAContainerWhichTheUserIsAllowedToChange();
        }

        [TestMethod(DisplayName = nameof(UserCanNotReadDocumentOfAnotherUserWithoutPermissionTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void UserCanNotReadDocumentOfAnotherUserWithoutPermissionTest()
        {
            this.UserCanNotReadDocumentOfAnotherUserWithoutPermission();
        }

        [TestMethod(DisplayName = nameof(GetInventoryStatisticsTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void GetInventoryStatisticsTest()
        {
            this.GetInventoryStatistics();
        }

        [TestMethod(DisplayName = nameof(GetDocumentStatisticsEntriesTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.UnitTest))]
        public override void GetDocumentStatisticsEntriesTest()
        {
            this.GetDocumentStatisticsEntries();
        }

        [TestMethod(DisplayName = nameof(SoftDeletedContentIsNotListedTest))]
        [TestProperty(nameof(GRYLibrary.Core.Misc.TestKind), nameof(GRYLibrary.Core.Misc.TestKind.IntegrationTest))]
        public override void SoftDeletedContentIsNotListedTest()
        {
            this.SoftDeletedContentIsNotListed();
        }
    }
}
