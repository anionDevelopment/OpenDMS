using GRYLibrary.Core.APIServer.Services.Init;
using GRYLibrary.Core.APIServer.Services.Interfaces;
using GRYLibrary.Core.APIServer.Services.OtherServices;
using GRYLibrary.Core.APIServer.Utilities;
using GRYLibrary.Core.APIServer.Utilities.InitializationStates;
using GRYLibrary.Core.Exceptions;
using GRYLibrary.Core.Misc;
using GRYLibrary.Core.Misc.Strings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenDMSBackend.Core.Configuration;
using OpenDMSBackend.Core.Constants;
using OpenDMSBackend.Core.Model.BusinessTypes;
using OpenDMSBackend.Core.Model.DTOs;
using OpenDMSBackend.Core.Services;
using OpenDMSBackend.Tests.TestUtilities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OpenDMSBackend.Tests.Testcases.Services.PersistenceTests
{
    public abstract class PersistenceTestsBase : IDisposable
    {
        public PersistenceTestsBase()
        {
        }

        internal abstract PersistenceDisposable GetPersistence(ITimeService timeService);

        public abstract void Dispose();
        public abstract void PersistDocumentTest();
        public void PersistDocument()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                Document testDocument = new Document(Guid.NewGuid().ToString(), OneLineString.From("title"), OneLineString.From("Filename.pdf"), OneLineString.From($"Originalfilename_{Guid.NewGuid()}.pdf"), new DateTimeOffset(2025, 08, 06, 20, 00, 01, TimeSpan.Zero),1, new HashSet<Tag>(), OneLineString.From("application/pdf"), new byte[] { 1, 2, 3, 4 }, string.Empty, new byte[] { 1, 2 }, false, default, default, CodeUnitSpecificConstants.RolenameUsers, new HashSet<string>(), "added-by-user-id");
                Assert.IsFalse(persistenceD.Persistence.IsDocument(testDocument.Id));

                //act
                persistenceD.Persistence.CreateDocument(testDocument);

                //assert
                Assert.IsTrue(persistenceD.Persistence.IsDocument(testDocument.Id));
            }
        }

        public abstract void DatabasePersistenceCreateDocumentTest();
        public void DatabasePersistenceCreateDocument()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange          
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);

                Document testDocument = new Document(Guid.NewGuid().ToString(), OneLineString.From("title"), OneLineString.From("Filename.pdf"), OneLineString.From($"Originalfilename_{Guid.NewGuid()}.pdf"), new DateTimeOffset(2025, 08, 06, 20, 00, 02, TimeSpan.Zero),1, new HashSet<Tag>(), OneLineString.From("application/pdf"), new byte[] { 1, 2, 3, 4 }, string.Empty, new byte[] { 1, 2 }, false, default, default, CodeUnitSpecificConstants.RolenameUsers, new HashSet<string>(), "added-by-user-id");

                //act
                persistenceD.Persistence.CreateDocument(testDocument);

                // assert
                Document reloadedDocument = persistenceD.Persistence.GetDocument(testDocument.Id);
                Assert.AreEqual(testDocument.OriginalFilename.Value, reloadedDocument.OriginalFilename.Value);
            }
        }

        public abstract void GetAmountOfDocumentsTest();
        public void GetAmountOfDocuments()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                /*
                Document testDocument = new Document(Guid.NewGuid().ToString(), OneLineString.From("title"), OneLineString.From("Filename.pdf"), OneLineString.From($"Originalfilename_{Guid.NewGuid()}.pdf"), new DateTimeOffset(2025, 08, 06, 20, 00, 03, TimeSpan.Zero),1, new HashSet<Tag>(), OneLineString.From("application/pdf"), new byte[] { 1, 2, 3, 4 }, string.Empty, new byte[] { 1, 2 }, false, default, default, CodeUnitSpecificConstants.RolenameUsers, new HashSet<string>(), "added-by-user-id");
                */
                /*
                uint expectedAmount1 = 0;
                uint expectedAmount2 = 1;

                //act
                uint actualAmount1 = persistenceD.Persistence.GetAmountOfDocuments();
                persistenceD.Persistence.CreateDocument(testDocument);
                uint actualAmount2 = persistenceD.Persistence.GetAmountOfDocuments();

                // assert

                Assert.AreEqual(expectedAmount1, actualAmount1);
                Assert.AreEqual(expectedAmount2, actualAmount2);
                */
            }
        }

        public abstract void AddStorageLocationTest();
        public void AddStorageLocation()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                string name = $"sl-{Guid.NewGuid()}";

                //act
                string storageLocationId = persistenceD.Persistence.AddStoragLocation(name);

                //assert
                Assert.IsTrue(persistenceD.Persistence.IsStorageLocation(storageLocationId));
                StorageLocation reloaded = persistenceD.Persistence.GetStorageLocation(storageLocationId);
                Assert.AreEqual(name, reloaded.Name);
            }
        }

        public abstract void AddFolderTest();
        public void AddFolder()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                string name = $"folder-{Guid.NewGuid()}";

                //act
                string folderId = persistenceD.Persistence.AddFolder(name);

                //assert
                Assert.IsTrue(persistenceD.Persistence.IsFolder(folderId));
                Folder reloaded = persistenceD.Persistence.GetFolder(folderId);
                Assert.AreEqual(name, reloaded.Name);
            }
        }

        public abstract void RenameStorageLocationTest();
        public void RenameStorageLocation()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                string originalName = $"sl-{Guid.NewGuid()}";
                string newName = $"sl-renamed-{Guid.NewGuid()}";
                string storageLocationId = persistenceD.Persistence.AddStoragLocation(originalName);

                //act
                persistenceD.Persistence.Rename(storageLocationId, newName);

                //assert
                StorageLocation reloaded = persistenceD.Persistence.GetStorageLocation(storageLocationId);
                Assert.AreEqual(newName, reloaded.Name);
            }
        }

        public abstract void RenameFolderTest();
        public void RenameFolder()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                string originalName = $"folder-{Guid.NewGuid()}";
                string newName = $"folder-renamed-{Guid.NewGuid()}";
                string folderId = persistenceD.Persistence.AddFolder(originalName);

                //act
                persistenceD.Persistence.Rename(folderId, newName);

                //assert
                Folder reloaded = persistenceD.Persistence.GetFolder(folderId);
                Assert.AreEqual(newName, reloaded.Name);
            }
        }

        public abstract void CreateTagTest();
        public void CreateTag()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                string tagId = Guid.NewGuid().ToString();
                string tagName = $"tag-{Guid.NewGuid()}";
                Tag tag = new Tag(tagId, tagName, new ExtendedColor(0xFF0000), null);

                //act
                persistenceD.Persistence.CreateTag(tag);

                //assert
                IEnumerable<Tag> allTags = persistenceD.Persistence.GetAllTags();
                Assert.IsTrue(allTags.Any(t => t.Id == tagId && t.Name == tagName));
            }
        }

        public abstract void UpdateTagTest();
        public void UpdateTag()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                Tag tag = new Tag(Guid.NewGuid().ToString(), $"tag-{Guid.NewGuid()}", new ExtendedColor(0xFF0000), null);
                persistenceD.Persistence.CreateTag(tag);
                string newName = $"tag-{Guid.NewGuid()}";

                //act
                tag.Name = newName;
                tag.Color = new ExtendedColor(0x00FF00);
                persistenceD.Persistence.UpdateTag(tag);

                //assert
                Tag reloaded = persistenceD.Persistence.GetTag(tag.Id);
                Assert.AreEqual(newName, reloaded.Name);
                Assert.AreEqual(new ExtendedColor(0x00FF00).ColorCode, reloaded.Color.ColorCode);
            }
        }

        public abstract void DeleteTagTest();
        public void DeleteTag()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                Tag tag = new Tag(Guid.NewGuid().ToString(), $"tag-{Guid.NewGuid()}", new ExtendedColor(0xFF0000), null);
                persistenceD.Persistence.CreateTag(tag);
                Document testDocument = new Document(Guid.NewGuid().ToString(), OneLineString.From("title"), OneLineString.From("Filename.pdf"), OneLineString.From($"Originalfilename_{Guid.NewGuid()}.pdf"), new DateTimeOffset(2025, 08, 06, 20, 00, 05, TimeSpan.Zero), 1, new HashSet<Tag>(), OneLineString.From("application/pdf"), new byte[] { 1, 2, 3, 4 }, "some ocr content", new byte[] { 9, 8 }, false, default, default, CodeUnitSpecificConstants.RolenameUsers, new HashSet<string>(), "added-by-user-id");
                persistenceD.Persistence.CreateDocument(testDocument);
                persistenceD.Persistence.AssignTag(testDocument.Id, tag.Id);

                //act
                persistenceD.Persistence.DeleteTag(tag.Id);

                //assert: the tag is gone and is not assigned to any document anymore, because an assignment of a no longer existing tag would be a dangling reference.
                Assert.IsFalse(persistenceD.Persistence.GetAllTags().Any(existingTag => existingTag.Id == tag.Id));
                Assert.AreEqual(0, persistenceD.Persistence.GetTagIdsOfDocument(testDocument.Id).Count);
            }
        }

        public abstract void UpdateMetadataFieldDefinitionTest();
        public void UpdateMetadataFieldDefinition()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                string storageLocationId = persistenceD.Persistence.AddStoragLocation($"storageLocation-{Guid.NewGuid()}");
                MetadataFieldDefinition definition = new MetadataFieldDefinition(Guid.NewGuid().ToString(), storageLocationId, "contact", MetadataFieldType.String);
                persistenceD.Persistence.CreateMetadataFieldDefinition(definition);

                //act
                definition.Name = "sender";
                persistenceD.Persistence.UpdateMetadataFieldDefinition(definition);

                //assert
                MetadataFieldDefinition reloaded = persistenceD.Persistence.GetMetadataFieldDefinition(definition.Id);
                Assert.AreEqual("sender", reloaded.Name);
                Assert.AreEqual(MetadataFieldType.String, reloaded.Type);
            }
        }

        public abstract void HardDeleteDocumentTest();
        public void HardDeleteDocument()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                Tag tag = new Tag(Guid.NewGuid().ToString(), $"tag-{Guid.NewGuid()}", new ExtendedColor(0xFF0000), null);
                persistenceD.Persistence.CreateTag(tag);
                Document testDocument = new Document(Guid.NewGuid().ToString(), OneLineString.From("title"), OneLineString.From("Filename.pdf"), OneLineString.From($"Originalfilename_{Guid.NewGuid()}.pdf"), new DateTimeOffset(2025, 08, 06, 20, 00, 05, TimeSpan.Zero), 1, new HashSet<Tag>(), OneLineString.From("application/pdf"), new byte[] { 1, 2, 3, 4 }, "some ocr content", new byte[] { 9, 8 }, false, default, new DateTimeOffset(2000, 1, 1, 0, 0, 0, TimeSpan.Zero), CodeUnitSpecificConstants.RolenameUsers, new HashSet<string>(), "added-by-user-id")
                {
                    AISummaryShort = "short summary",
                    AISummaryLong = "long summary"
                };
                persistenceD.Persistence.CreateDocument(testDocument);
                persistenceD.Persistence.AssignTag(testDocument.Id, tag.Id);
                //the retention-deadline is in the past, so the document is initially eligible for hard-deletion.
                Assert.IsTrue(persistenceD.Persistence.GetIdsOfDocumentsWhichMustBeHardDeletedNow().Contains(testDocument.Id));

                //act
                persistenceD.Persistence.HardDelete(testDocument.Id);

                //assert: the row is kept for traceability but the content is stripped and the document is marked as hard-deleted.
                Assert.IsTrue(persistenceD.Persistence.IsDocument(testDocument.Id));
                Document reloaded = persistenceD.Persistence.GetDocument(testDocument.Id);
                Assert.IsTrue(reloaded.IsHardDeleted);
                Assert.AreEqual(0, reloaded.Content.Length);
                Assert.AreEqual(0, reloaded.Preview.Length);
                Assert.AreEqual(string.Empty, reloaded.OCRContent);
                Assert.IsNull(reloaded.AISummaryShort);
                Assert.IsNull(reloaded.AISummaryLong);
                Assert.AreEqual(0, reloaded.Tags.Count);
                //a hard-deleted document is no longer eligible for hard-deletion so that the housekeeping does not run endlessly.
                Assert.IsFalse(persistenceD.Persistence.GetIdsOfDocumentsWhichMustBeHardDeletedNow().Contains(testDocument.Id));
            }
        }

        public abstract void GetAllDocumentIdsTest();
        public void GetAllDocumentIds()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                Document testDocument = new Document(Guid.NewGuid().ToString(), OneLineString.From("title"), OneLineString.From("Filename.pdf"), OneLineString.From($"Originalfilename_{Guid.NewGuid()}.pdf"), new DateTimeOffset(2025, 08, 06, 20, 00, 04, TimeSpan.Zero),1, new HashSet<Tag>(), OneLineString.From("application/pdf"), new byte[] { 1, 2, 3, 4 }, string.Empty, new byte[] { 1, 2 }, false, default, default, CodeUnitSpecificConstants.RolenameUsers, new HashSet<string>(), "added-by-user-id");

                //act
                persistenceD.Persistence.CreateDocument(testDocument);
                ISet<string> allDocumentIds = persistenceD.Persistence.GetAllDocumentIds();

                //assert
                Assert.IsTrue(allDocumentIds.Contains(testDocument.Id));
            }
        }

        public abstract void UserCanNotDoAdministratorOnlyActionTest();
        public void UserCanNotDoAdministratorOnlyAction()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                IBusinessLogicService businessLogicService = InitializeBusinessLogic(persistenceD.Persistence, timeService);
                string userId = businessLogicService.Register($"user-{Guid.NewGuid()}", "password");
                Assert.IsFalse(businessLogicService.UserIsAdministrator(userId));

                //act & assert: a user who is not an administrator must not be able to grant themselves the administrator-role.
                Assert.ThrowsExactly<NotAuthorizedException>(() => businessLogicService.SetRolesOfUser(userId, userId, new HashSet<string>() { CodeUnitSpecificConstants.RolenameAdmins }));
                Assert.IsFalse(businessLogicService.UserIsAdministrator(userId), "The rejected role-change must not have been applied.");
            }
        }

        public abstract void LoginOfLocalUserCreatesAccessTokenOfThatUserTest();
        public void LoginOfLocalUserCreatesAccessTokenOfThatUser()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                IBusinessLogicService businessLogicService = InitializeBusinessLogic(persistenceD.Persistence, timeService);
                string userName = $"user-{Guid.NewGuid()}";
                string userId = businessLogicService.Register(userName, "password");

                //act
                string accessToken = businessLogicService.Login(userName, "password", null).Value;

                //assert: the access-token is stored and belongs to the user who logged in.
                Assert.AreEqual(userId, persistenceD.Persistence.GetUserByAccessToken(accessToken).Id);
            }
        }

        public abstract void UserAccessTokensAreGeneratedCheckedAndDeletedTest();
        public void UserAccessTokensAreGeneratedCheckedAndDeleted()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                IBusinessLogicService businessLogicService = InitializeBusinessLogic(persistenceD.Persistence, timeService);
                string userId = businessLogicService.Register($"user-{Guid.NewGuid()}", "password");
                string otherUserId = businessLogicService.Register($"user-{Guid.NewGuid()}", "password");
                DateTimeOffset expiredMoment = new DateTimeOffset(2999, 1, 2, 3, 4, 5, TimeSpan.Zero);
                Assert.AreEqual(0, businessLogicService.GetUserAccessTokensOfUser(userId).Count);

                //act
                GeneratedUserAccessToken namedToken = businessLogicService.GenerateUserAccessToken(userId, "  Scanner in the office  ", expiredMoment, new AccessTokenPermissions(true, false));
                GeneratedUserAccessToken unnamedToken = businessLogicService.GenerateUserAccessToken(userId, " ", null, new AccessTokenPermissions(false, true));
                GeneratedUserAccessToken tokenOfOtherUser = businessLogicService.GenerateUserAccessToken(otherUserId, null, null, new AccessTokenPermissions(false, false));

                //assert: the value has the prefix and only its hash is stored.
                Assert.IsTrue(namedToken.Value.StartsWith(CodeUnitSpecificConstants.UserAccessTokenPrefix + "_", StringComparison.Ordinal));
                Assert.AreEqual(CodeUnitSpecificConstants.UserAccessTokenPrefix.Length + 1 + CodeUnitSpecificConstants.UserAccessTokenAmountOfRandomCharacters, namedToken.Value.Length);
                Assert.AreNotEqual(namedToken.Value, unnamedToken.Value);
                Assert.AreNotEqual(namedToken.Value, namedToken.Token.ValueHash);
                Assert.AreEqual(64, namedToken.Token.ValueHash.Length);

                //assert: a user only gets the own tokens, with a trimmed name and an empty name as no name.
                IList<UserAccessToken> tokens = businessLogicService.GetUserAccessTokensOfUser(userId);
                Assert.AreEqual(2, tokens.Count);
                UserAccessToken storedNamedToken = tokens.Single(token => token.Id == namedToken.Token.Id);
                Assert.AreEqual("Scanner in the office", storedNamedToken.Name);
                Assert.AreEqual(expiredMoment, storedNamedToken.ExpiredMoment);
                Assert.AreEqual(namedToken.Token.ValueHash, storedNamedToken.ValueHash);
                UserAccessToken storedUnnamedToken = tokens.Single(token => token.Id == unnamedToken.Token.Id);
                Assert.IsNull(storedUnnamedToken.Name);
                Assert.IsNull(storedUnnamedToken.ExpiredMoment);

                //assert: the permissions are stored per token.
                Assert.IsTrue(storedNamedToken.Permissions.IsAllowedToModify);
                Assert.IsFalse(storedNamedToken.Permissions.IsAllowedToRetrieveSensitiveData);
                Assert.IsFalse(storedUnnamedToken.Permissions.IsAllowedToModify);
                Assert.IsTrue(storedUnnamedToken.Permissions.IsAllowedToRetrieveSensitiveData);
                Assert.IsFalse(businessLogicService.GetUsableUserAccessToken(tokenOfOtherUser.Value)!.Permissions.IsAllowedToModify);

                //assert: a token is found by its value, but not by its hash, by its id or by a changed value.
                Assert.AreEqual(userId, businessLogicService.GetUsableUserAccessToken(namedToken.Value)!.UserId);
                Assert.AreEqual(otherUserId, businessLogicService.GetUsableUserAccessToken(tokenOfOtherUser.Value)!.UserId);
                Assert.IsNull(businessLogicService.GetUsableUserAccessToken(namedToken.Token.ValueHash));
                Assert.IsNull(businessLogicService.GetUsableUserAccessToken(namedToken.Token.Id));
                Assert.IsNull(businessLogicService.GetUsableUserAccessToken(namedToken.Value + "0"));

                //assert: an expiration-moment in the past and a too long name are refused.
                Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.GenerateUserAccessToken(userId, null, DateTimeOffset.UtcNow.AddMinutes(-1), new AccessTokenPermissions(false, false)));
                Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.GenerateUserAccessToken(userId, new string('a', CodeUnitSpecificConstants.UserAccessTokenMaximalNameLength + 1), null, new AccessTokenPermissions(false, false)));

                //assert: an expired token is rejected but kept.
                string expiredValue = CodeUnitSpecificConstants.UserAccessTokenPrefix + "_expiredtokenvalue";
                UserAccessToken expiredToken = new UserAccessToken($"expired-{Guid.NewGuid()}", userId, "expired", GRYLibrary.Core.Misc.Utilities.ByteArrayToHexString(new GRYLibrary.Core.Crypto.SHA256().Hash(GRYLibrary.Core.Misc.Utilities.StringToByteArray(expiredValue))), DateTimeOffset.UtcNow.AddMinutes(-1), new AccessTokenPermissions(true, true));
                persistenceD.Persistence.AddUserAccessToken(expiredToken);
                Assert.IsNull(businessLogicService.GetUsableUserAccessToken(expiredValue));
                Assert.AreEqual(3, businessLogicService.GetUserAccessTokensOfUser(userId).Count);

                //act & assert: a user can not delete the token of another user.
                Assert.ThrowsExactly<KeyNotFoundException>(() => businessLogicService.DeleteUserAccessToken(userId, tokenOfOtherUser.Token.Id));
                Assert.IsNotNull(businessLogicService.GetUsableUserAccessToken(tokenOfOtherUser.Value));

                //act & assert: a deleted token is rejected.
                businessLogicService.DeleteUserAccessToken(userId, namedToken.Token.Id);
                Assert.IsNull(businessLogicService.GetUsableUserAccessToken(namedToken.Value));
                Assert.AreEqual(2, businessLogicService.GetUserAccessTokensOfUser(userId).Count);
                Assert.ThrowsExactly<KeyNotFoundException>(() => businessLogicService.DeleteUserAccessToken(userId, namedToken.Token.Id));
            }
        }

        public abstract void ThemeOfUserIsStoredAndOnlyAcceptsColorSchemesTest();
        public void ThemeOfUserIsStoredAndOnlyAcceptsColorSchemes()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                IBusinessLogicService businessLogicService = InitializeBusinessLogic(persistenceD.Persistence, timeService);
                string userId = businessLogicService.Register($"user-{Guid.NewGuid()}", "password");
                //a user who did not choose a color-scheme has none.
                Assert.IsNull(businessLogicService.GetThemeOfUser(userId));

                //act
                businessLogicService.SetThemeOfUser(userId, "light");
                businessLogicService.SetThemeOfUser(userId, "dark");

                //assert: the last choice replaced the former one, and a value which is not a color-scheme is refused without changing the stored one.
                Assert.AreEqual("dark", businessLogicService.GetThemeOfUser(userId));
                Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.SetThemeOfUser(userId, "blue"));
                Assert.AreEqual("dark", businessLogicService.GetThemeOfUser(userId));

                //act & assert: no value removes the choice, also if there is none anymore.
                businessLogicService.SetThemeOfUser(userId, null);
                Assert.IsNull(businessLogicService.GetThemeOfUser(userId));
                businessLogicService.SetThemeOfUser(userId, null);
                Assert.IsNull(businessLogicService.GetThemeOfUser(userId));
            }
        }

        public abstract void TimeFormatOfUserIsStoredAndOnlyAcceptsDefinedFormatsTest();
        public void TimeFormatOfUserIsStoredAndOnlyAcceptsDefinedFormats()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                IBusinessLogicService businessLogicService = InitializeBusinessLogic(persistenceD.Persistence, timeService);
                string userId = businessLogicService.Register($"user-{Guid.NewGuid()}", "password");
                //a user who did not choose a time-format has none.
                Assert.IsNull(businessLogicService.GetTimeFormatOfUser(userId));

                //act
                businessLogicService.SetTimeFormatOfUser(userId, nameof(TimeFormat.American));
                businessLogicService.SetTimeFormatOfUser(userId, nameof(TimeFormat.European));

                //assert: the last choice replaced the former one, and a value which is not the name of a time-format is refused without changing the stored one.
                Assert.AreEqual(TimeFormat.European, businessLogicService.GetTimeFormatOfUser(userId));
                Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.SetTimeFormatOfUser(userId, "Unknown"));
                Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.SetTimeFormatOfUser(userId, "1"));
                Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.SetTimeFormatOfUser(userId, "european"));
                Assert.AreEqual(TimeFormat.European, businessLogicService.GetTimeFormatOfUser(userId));

                //act & assert: no value removes the choice, also if there is none anymore.
                businessLogicService.SetTimeFormatOfUser(userId, null);
                Assert.IsNull(businessLogicService.GetTimeFormatOfUser(userId));
                businessLogicService.SetTimeFormatOfUser(userId, null);
                Assert.IsNull(businessLogicService.GetTimeFormatOfUser(userId));
            }
        }

        public abstract void CultureOfUserIsStoredAndOnlyAcceptsCultureIdentifiersTest();
        public void CultureOfUserIsStoredAndOnlyAcceptsCultureIdentifiers()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                IBusinessLogicService businessLogicService = InitializeBusinessLogic(persistenceD.Persistence, timeService);
                string userId = businessLogicService.Register($"user-{Guid.NewGuid()}", "password");
                //a user who did not choose a culture has none.
                Assert.IsNull(businessLogicService.GetCultureOfUser(userId));

                //act
                businessLogicService.SetCultureOfUser(userId, "en");
                businessLogicService.SetCultureOfUser(userId, "de-AT");

                //assert: the last choice replaced the former one, and a value which is not a culture-identifier is refused without changing the stored one.
                Assert.AreEqual("de-AT", businessLogicService.GetCultureOfUser(userId));
                Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.SetCultureOfUser(userId, string.Empty));
                Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.SetCultureOfUser(userId, "german"));
                Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.SetCultureOfUser(userId, "de_AT"));
                Assert.ThrowsExactly<BadRequestException>(() => businessLogicService.SetCultureOfUser(userId, "de-AT; drop"));
                Assert.AreEqual("de-AT", businessLogicService.GetCultureOfUser(userId));

                //act & assert: no value removes the choice, also if there is none anymore.
                businessLogicService.SetCultureOfUser(userId, null);
                Assert.IsNull(businessLogicService.GetCultureOfUser(userId));
                businessLogicService.SetCultureOfUser(userId, null);
                Assert.IsNull(businessLogicService.GetCultureOfUser(userId));
            }
        }

        public abstract void ProfilePictureOfUserIsStoredAndReplacedTest();
        public void ProfilePictureOfUserIsStoredAndReplaced()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                IBusinessLogicService businessLogicService = InitializeBusinessLogic(persistenceD.Persistence, timeService);
                string userId = businessLogicService.Register($"user-{Guid.NewGuid()}", "password");
                DateTimeOffset firstMoment = new DateTimeOffset(2026, 12, 7, 12, 0, 0, TimeSpan.Zero);
                DateTimeOffset secondMoment = new DateTimeOffset(2026, 12, 8, 13, 30, 15, TimeSpan.Zero);
                //the profile-picture-provider was never asked for the picture of a new user.
                Assert.IsNull(persistenceD.Persistence.GetProfilePictureOfUser(userId));

                //act & assert: a picture is stored.
                persistenceD.Persistence.SetProfilePictureOfUser(new ProfilePicture(userId, "cGljdHVyZTE=", "image/png", firstMoment));
                ProfilePicture? storedPicture = persistenceD.Persistence.GetProfilePictureOfUser(userId);
                Assert.IsNotNull(storedPicture);
                Assert.AreEqual(userId, storedPicture.UserId);
                Assert.AreEqual("cGljdHVyZTE=", storedPicture.PictureAsBase64);
                Assert.AreEqual("image/png", storedPicture.MimeType);
                Assert.AreEqual(firstMoment, storedPicture.LastRetrievalMoment);

                //act & assert: the information that the provider has no picture replaces it (a user has at most one entry).
                persistenceD.Persistence.SetProfilePictureOfUser(new ProfilePicture(userId, null, null, secondMoment));
                storedPicture = persistenceD.Persistence.GetProfilePictureOfUser(userId);
                Assert.IsNotNull(storedPicture);
                Assert.IsNull(storedPicture.PictureAsBase64);
                Assert.IsNull(storedPicture.MimeType);
                Assert.AreEqual(secondMoment, storedPicture.LastRetrievalMoment);
            }
        }

        public abstract void DefaultContainerOfUserIsStoredReplacedAndRemovedTest();
        public void DefaultContainerOfUserIsStoredReplacedAndRemoved()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                IBusinessLogicService businessLogicService = InitializeBusinessLogic(persistenceD.Persistence, timeService);
                string userId = businessLogicService.Register($"user-{Guid.NewGuid()}", "password");
                string storageLocationId = persistenceD.Persistence.AddStoragLocation($"sl-{Guid.NewGuid()}");
                persistenceD.Persistence.SetOwnerOfStorageLocation(storageLocationId, userId);
                string folderId = businessLogicService.AddFolder(userId, "folder", storageLocationId);
                //a user who did not choose a default-container has none.
                Assert.IsNull(businessLogicService.GetDefaultContainerOfUser(userId));

                //act & assert: a storage-location and a folder can be chosen, the second choice replaces the first one (a user has at most one default-container) and the choice can be removed again.
                businessLogicService.SetDefaultContainerOfUser(userId, storageLocationId);
                Assert.AreEqual(storageLocationId, businessLogicService.GetDefaultContainerOfUser(userId));
                businessLogicService.SetDefaultContainerOfUser(userId, folderId);
                Assert.AreEqual(folderId, businessLogicService.GetDefaultContainerOfUser(userId));
                businessLogicService.SetDefaultContainerOfUser(userId, null);
                Assert.IsNull(businessLogicService.GetDefaultContainerOfUser(userId));
            }
        }

        public abstract void DefaultContainerMustBeAContainerWhichTheUserIsAllowedToChangeTest();
        public void DefaultContainerMustBeAContainerWhichTheUserIsAllowedToChange()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                IBusinessLogicService businessLogicService = InitializeBusinessLogic(persistenceD.Persistence, timeService);
                string userId = businessLogicService.Register($"user-{Guid.NewGuid()}", "password");
                string otherUserId = businessLogicService.Register($"other-{Guid.NewGuid()}", "password");
                string storageLocationOfOtherUserId = persistenceD.Persistence.AddStoragLocation($"sl-{Guid.NewGuid()}");
                persistenceD.Persistence.SetOwnerOfStorageLocation(storageLocationOfOtherUserId, otherUserId);
                //the owner can choose the storage-location, so a refusal for the user is caused by the missing permission and not by a broken setup.
                businessLogicService.SetDefaultContainerOfUser(otherUserId, storageLocationOfOtherUserId);
                Assert.AreEqual(storageLocationOfOtherUserId, businessLogicService.GetDefaultContainerOfUser(otherUserId));

                //act & assert: neither a container of another user nor something which is not a container can become the default-container.
                Assert.ThrowsExactly<NotAuthorizedException>(() => businessLogicService.SetDefaultContainerOfUser(userId, storageLocationOfOtherUserId));
                Assert.ThrowsExactly<NotAuthorizedException>(() => businessLogicService.SetDefaultContainerOfUser(userId, Guid.NewGuid().ToString()));
                Assert.IsNull(businessLogicService.GetDefaultContainerOfUser(userId));
            }
        }

        public abstract void NameOfPersonOfExternalUserIsStoredTrimmedAndLoadedTest();
        public void NameOfPersonOfExternalUserIsStoredTrimmedAndLoaded()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                IBusinessLogicService businessLogicService = InitializeBusinessLogic(persistenceD.Persistence, timeService);
                string subject = Guid.NewGuid().ToString();
                User user = businessLogicService.RegisterExternalUser($"external-{Guid.NewGuid()}", "exampleprovider", subject, null);
                Assert.IsNull(persistenceD.Persistence.GetUserById(user.Id).GivenName);
                Assert.IsNull(persistenceD.Persistence.GetUserById(user.Id).FamilyName);

                //act: a name without a printable character is treated as not given.
                businessLogicService.SetNameOfPersonOfUser(user.Id, " Example ", "   ");

                //assert: every way of loading a user returns the stored name.
                foreach (User loadedUser in new User[] { persistenceD.Persistence.GetUserById(user.Id), persistenceD.Persistence.GetUserByName(user.Name), persistenceD.Persistence.GetUserByExternalLogin("exampleprovider", subject)!, persistenceD.Persistence.GetAllUsers()[user.Id] })
                {
                    Assert.AreEqual("Example", loadedUser.GivenName);
                    Assert.IsNull(loadedUser.FamilyName);
                }

                //act & assert: a later login replaces the stored name.
                businessLogicService.SetNameOfPersonOfUser(user.Id, null, "User");
                Assert.IsNull(persistenceD.Persistence.GetUserById(user.Id).GivenName);
                Assert.AreEqual("User", persistenceD.Persistence.GetUserById(user.Id).FamilyName);
            }
        }

        public abstract void UserCanNotReadDocumentOfAnotherUserWithoutPermissionTest();
        public void UserCanNotReadDocumentOfAnotherUserWithoutPermission()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                IBusinessLogicService businessLogicService = InitializeBusinessLogic(persistenceD.Persistence, timeService);
                string ownerUserId = businessLogicService.Register($"owner-{Guid.NewGuid()}", "password");
                string otherUserId = businessLogicService.Register($"other-{Guid.NewGuid()}", "password");
                string storageLocationId = persistenceD.Persistence.AddStoragLocation($"sl-{Guid.NewGuid()}");
                persistenceD.Persistence.SetOwnerOfStorageLocation(storageLocationId, ownerUserId);
                Document document = new Document(Guid.NewGuid().ToString(), OneLineString.From("title"), OneLineString.From("Filename.pdf"), OneLineString.From($"Originalfilename_{Guid.NewGuid()}.pdf"), new DateTimeOffset(2025, 08, 06, 20, 00, 06, TimeSpan.Zero), 1, new HashSet<Tag>(), OneLineString.From("application/pdf"), new byte[] { 1, 2, 3, 4 }, string.Empty, new byte[] { 1, 2 }, false, default, default, CodeUnitSpecificConstants.RolenameUsers, new HashSet<string>(), ownerUserId);
                persistenceD.Persistence.CreateDocument(document);
                persistenceD.Persistence.SetParentOfContainee(document, storageLocationId);
                //the owner can read the document, so a refusal for the other user is caused by the missing permission and not by a broken setup.
                Assert.AreEqual(document.Id, businessLogicService.GetDocument(ownerUserId, document.Id).Id);

                //act & assert
                Assert.ThrowsExactly<NotAuthorizedException>(() => businessLogicService.GetDocument(otherUserId, document.Id));
                Assert.ThrowsExactly<NotAuthorizedException>(() => businessLogicService.GetDocumentPreview(otherUserId, document.Id));
            }
        }

        public abstract void GetInventoryStatisticsTest();
        public void GetInventoryStatistics()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                //the database of the persistence-tests can contain data of other testcases, so the expected amounts are verified as difference to the amounts before the act-step.
                InventoryStatistics statisticsBefore = persistenceD.Persistence.GetInventoryStatistics();
                Document notDeletedDocumentWithText = CreateTestDocument("extracted text");
                Document notDeletedDocumentWithoutText = CreateTestDocument(string.Empty);
                Document softDeletedDocument = CreateTestDocument("extracted text");
                Document hardDeletedDocument = CreateTestDocument("extracted text");

                //act
                string storageLocationId = persistenceD.Persistence.AddStoragLocation($"sl-{Guid.NewGuid()}");
                persistenceD.Persistence.AddFolder($"folder-{Guid.NewGuid()}");
                persistenceD.Persistence.CreateTag(new Tag(Guid.NewGuid().ToString(), $"tag-{Guid.NewGuid()}", new ExtendedColor(0xFF0000), null));
                persistenceD.Persistence.CreateMetadataFieldDefinition(new MetadataFieldDefinition(Guid.NewGuid().ToString(), storageLocationId, $"field-{Guid.NewGuid()}", MetadataFieldType.String));
                foreach (Document document in new[] { notDeletedDocumentWithText, notDeletedDocumentWithoutText, softDeletedDocument, hardDeletedDocument })
                {
                    persistenceD.Persistence.CreateDocument(document);
                }
                persistenceD.Persistence.SoftDelete(softDeletedDocument.Id);
                persistenceD.Persistence.HardDelete(hardDeletedDocument.Id);
                InventoryStatistics statisticsAfter = persistenceD.Persistence.GetInventoryStatistics();

                //assert
                Assert.AreEqual(2, statisticsAfter.AmountOfNotDeletedDocuments - statisticsBefore.AmountOfNotDeletedDocuments);
                Assert.AreEqual(1, statisticsAfter.AmountOfSoftDeletedDocuments - statisticsBefore.AmountOfSoftDeletedDocuments);
                Assert.AreEqual(1, statisticsAfter.AmountOfHardDeletedDocuments - statisticsBefore.AmountOfHardDeletedDocuments);
                Assert.AreEqual(1, statisticsAfter.AmountOfDocumentsWithoutExtractedText - statisticsBefore.AmountOfDocumentsWithoutExtractedText);
                Assert.AreEqual(1, statisticsAfter.AmountOfStorageLocations - statisticsBefore.AmountOfStorageLocations);
                Assert.AreEqual(1, statisticsAfter.AmountOfFolders - statisticsBefore.AmountOfFolders);
                Assert.AreEqual(1, statisticsAfter.AmountOfTags - statisticsBefore.AmountOfTags);
                Assert.AreEqual(1, statisticsAfter.AmountOfMetadataFieldDefinitions - statisticsBefore.AmountOfMetadataFieldDefinitions);
            }
        }

        public abstract void GetDocumentStatisticsEntriesTest();
        public void GetDocumentStatisticsEntries()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                string storageLocationId = persistenceD.Persistence.AddStoragLocation($"sl-{Guid.NewGuid()}");
                string folderId = persistenceD.Persistence.AddFolder($"folder-{Guid.NewGuid()}");
                persistenceD.Persistence.SetParentOfContainee(persistenceD.Persistence.GetFolder(folderId), storageLocationId);
                string fieldDefinitionId = Guid.NewGuid().ToString();
                persistenceD.Persistence.CreateMetadataFieldDefinition(new MetadataFieldDefinition(fieldDefinitionId, storageLocationId, $"field-{Guid.NewGuid()}", MetadataFieldType.String));
                string tagId = Guid.NewGuid().ToString();
                persistenceD.Persistence.CreateTag(new Tag(tagId, $"tag-{Guid.NewGuid()}", new ExtendedColor(0xFF0000), null));
                //the document is contained in a folder of the storage-location to verify that the storage-location is resolved transitively.
                Document documentInFolder = CreateTestDocument("extracted text");
                persistenceD.Persistence.CreateDocument(documentInFolder);
                persistenceD.Persistence.SetParentOfContainee(documentInFolder, folderId);
                Document documentWithTagAndMetadataValue = CreateTestDocument("extracted text");
                persistenceD.Persistence.CreateDocument(documentWithTagAndMetadataValue);
                persistenceD.Persistence.SetParentOfContainee(documentWithTagAndMetadataValue, storageLocationId);
                persistenceD.Persistence.AssignTag(documentWithTagAndMetadataValue.Id, tagId);
                persistenceD.Persistence.SetDocumentMetadataValue(documentWithTagAndMetadataValue.Id, fieldDefinitionId, "value");
                Document hardDeletedDocument = CreateTestDocument("extracted text");
                persistenceD.Persistence.CreateDocument(hardDeletedDocument);
                persistenceD.Persistence.HardDelete(hardDeletedDocument.Id);

                //act
                IDictionary<string, DocumentStatisticsEntry> entries = persistenceD.Persistence.GetDocumentStatisticsEntries().ToDictionary(entry => entry.ContentId);

                //assert
                DocumentStatisticsEntry entryOfDocumentInFolder = entries[documentInFolder.Id];
                Assert.AreEqual(storageLocationId, entryOfDocumentInFolder.StorageLocationId);
                Assert.IsTrue(entryOfDocumentInFolder.IsLatestVersion);
                Assert.IsFalse(entryOfDocumentInFolder.IsSoftDeleted);
                Assert.IsFalse(entryOfDocumentInFolder.HasTags);
                Assert.IsFalse(entryOfDocumentInFolder.HasMetadataValues);
                Assert.IsTrue(entryOfDocumentInFolder.StorageLocationHasMetadataFieldDefinitions);
                Assert.AreEqual(documentInFolder.Content.Length, entryOfDocumentInFolder.ContentSizeInBytes);
                DocumentStatisticsEntry entryOfDocumentWithTagAndMetadataValue = entries[documentWithTagAndMetadataValue.Id];
                Assert.IsTrue(entryOfDocumentWithTagAndMetadataValue.HasTags);
                Assert.IsTrue(entryOfDocumentWithTagAndMetadataValue.HasMetadataValues);
                Assert.IsFalse(entries.ContainsKey(hardDeletedDocument.Id), "A hard-deleted version has no content anymore, so it must not be part of the entries.");
            }
        }

        public abstract void SoftDeletedContentIsNotListedTest();
        public void SoftDeletedContentIsNotListed()
        {
            lock (OpenDMSBackend.Tests.TestUtilities.Utilities.LockForTests)
            {
                //arrange
                TimeService timeService = new TimeService();
                using PersistenceDisposable persistenceD = this.GetPersistence(timeService);
                IPersistence persistence = persistenceD.Persistence;
                IBusinessLogicService businessLogicService = InitializeBusinessLogic(persistence, timeService);
                string userId = businessLogicService.Register($"user-{Guid.NewGuid()}", "password");
                string storageLocationId = persistence.AddStoragLocation($"sl-{Guid.NewGuid()}");
                persistence.SetOwnerOfStorageLocation(storageLocationId, userId);
                string deletedFolderId = persistence.AddFolder("deleted folder");
                persistence.SetParentOfContainee(persistence.GetFolder(deletedFolderId), storageLocationId);
                string remainingFolderId = persistence.AddFolder("remaining folder");
                persistence.SetParentOfContainee(persistence.GetFolder(remainingFolderId), storageLocationId);
                string subfolderId = persistence.AddFolder("subfolder");
                persistence.SetParentOfContainee(persistence.GetFolder(subfolderId), deletedFolderId);
                Document documentInSubfolder = CreateTestDocument("text");
                persistence.CreateDocument(documentInSubfolder);
                persistence.SetParentOfContainee(documentInSubfolder, subfolderId);
                Document deletedDocument = CreateTestDocument("text");
                persistence.CreateDocument(deletedDocument);
                persistence.SetParentOfContainee(deletedDocument, storageLocationId);
                Document remainingDocument = CreateTestDocument("text");
                persistence.CreateDocument(remainingDocument);
                persistence.SetParentOfContainee(remainingDocument, storageLocationId);
                InventoryStatistics statisticsBefore = persistence.GetInventoryStatistics();

                //act
                businessLogicService.SoftDelete(userId, deletedFolderId, "obsolete");
                businessLogicService.SoftDelete(userId, deletedDocument.Id, "obsolete");

                //assert
                StorageLocationDTO storageLocation = businessLogicService.GetStorageLocation(userId, storageLocationId).ToDTO();
                CollectionAssert.AreEqual(new[] { remainingFolderId }, storageLocation.ContainedFolderIds.ToList());
                CollectionAssert.AreEqual(new[] { remainingDocument.Id }, storageLocation.ContainedDocumentIds.ToList());
                Assert.IsTrue(persistence.ContainerIsSoftDeleted(deletedFolderId));
                Assert.IsTrue(persistence.ContainerIsSoftDeleted(subfolderId), "The deletion must include the folders inside of the deleted folder.");
                Assert.IsTrue(persistence.GetDocument(documentInSubfolder.Id).IsSoftDeleted);
                Assert.IsFalse(persistence.ContainerIsSoftDeleted(remainingFolderId));
                Assert.IsFalse(persistence.GetDocument(remainingDocument.Id).IsSoftDeleted);
                Assert.IsTrue(persistence.IsFolder(deletedFolderId), "A soft-deleted folder must not be removed physically.");
                Assert.AreEqual(2, statisticsBefore.AmountOfFolders - persistence.GetInventoryStatistics().AmountOfFolders);
                CollectionAssert.AreEqual(new[] { storageLocationId }, businessLogicService.GetAllViewableStorageLocations(userId).Select(viewableStorageLocation => viewableStorageLocation.Id).ToList());

                //act
                businessLogicService.SetDefaultContainerOfUser(userId, storageLocationId);
                businessLogicService.SoftDelete(userId, storageLocationId, "obsolete");

                //assert
                Assert.IsEmpty(businessLogicService.GetAllViewableStorageLocations(userId));
                Assert.AreEqual(0, businessLogicService.GetStatisticsOfUser(userId).AmountOfOwnedStorageLocations);
                Assert.IsNull(businessLogicService.GetDefaultContainerOfUser(userId), "A deleted container can not take new documents.");
                Assert.AreEqual(1, statisticsBefore.AmountOfStorageLocations - persistence.GetInventoryStatistics().AmountOfStorageLocations);
            }
        }

        private static Document CreateTestDocument(string ocrContent)
        {
            return new Document(Guid.NewGuid().ToString(), OneLineString.From("title"), OneLineString.From("Filename.pdf"), OneLineString.From($"Originalfilename_{Guid.NewGuid()}.pdf"), new DateTimeOffset(2025, 08, 06, 20, 00, 07, TimeSpan.Zero), 1, new HashSet<Tag>(), OneLineString.From("application/pdf"), new byte[] { 1, 2, 3, 4, 5 }, ocrContent, new byte[] { 1, 2 }, false, default, default, CodeUnitSpecificConstants.RolenameUsers, new HashSet<string>(), "added-by-user-id");
        }

        /// <summary>Builds the business-logic on top of the given persistence and initializes it (roles and the administrator), so that permission-checks can be verified for every persistence.</summary>
        private static IBusinessLogicService InitializeBusinessLogic(IPersistence persistence, ITimeService timeService)
        {
            ServicesForTests.CreateServices(persistence, timeService, true, out IBusinessLogicService businessLogicService, out IInitializationService<CommandlineParameter> initializationService);
            initializationService.Initialize(new CommandlineParameter());
            Assert.IsInstanceOfType<Initialized>(initializationService.GetInitializationState());
            return businessLogicService;
        }
    }
}
