using GRYLibrary.Core.APIServer.Services.Trans;
using GRYLibrary.Core.APIServer.Utilities;
using OpenDMSBackend.Core.Model.BusinessTypes;
using OpenDMSBackend.Core.Model.DTOs;
using System;
using System.Collections.Generic;

namespace OpenDMSBackend.Core.Services
{
    public interface IPersistence :  IAuthenticationServicePersistence<Model.BusinessTypes.User>, IReconnectableDatabase
    {
        /// <summary>Returns the <see cref="IContainee"/> with the specified id.</summary>
        /// <param name="containeeId">The id of the containee to retrieve.</param>
        /// <returns>The <see cref="IContainee"/> matching the given id.</returns>
        public IContainee GetContaineeById(string containeeId);

        /// <summary>Returns the <see cref="IContainer"/> with the specified id.</summary>
        /// <param name="containerId">The id of the container to retrieve.</param>
        /// <returns>The <see cref="IContainer"/> matching the given id.</returns>
        public IContainer GetContainerById(string containerId);

        /// <summary>Persists a new document in the store.</summary>
        /// <param name="document">The document to create.</param>
        public void CreateDocument(Document document);

        /// <summary>Returns the total number of documents currently stored.</summary>
        /// <returns>The count of stored documents as an unsigned integer.</returns>
        public uint GetAmountOfDocuments();

        /// <summary>Returns the amounts of the objects (documents by deletion-state, storage-locations, folders, tags, metadata-field-definitions) which currently exist. This is a read-only operation.</summary>
        /// <returns>A snapshot of the current amounts.</returns>
        public InventoryStatistics GetInventoryStatistics();

        /// <summary>Returns one entry per version which is not hard-deleted, containing the information which is required to calculate the storage- and data-quality-metrics. This is a read-only operation, but it is more expensive than <see cref="GetInventoryStatistics"/> because it has to determine the content-size of every version.</summary>
        /// <returns>The entries of all versions which are not hard-deleted.</returns>
        public IEnumerable<DocumentStatisticsEntry> GetDocumentStatisticsEntries();

        /// <summary>Returns the document with the specified id.</summary>
        /// <param name="id">The id of the document to retrieve.</param>
        /// <returns>The <see cref="Document"/> matching the given id.</returns>
        public Document GetDocument(string id);

        /// <summary>Persists a new tag in the store.</summary>
        /// <param name="tag">The tag to create.</param>
        public void CreateTag(Tag tag);

        /// <summary>Assigns an existing tag to an existing document.</summary>
        /// <param name="documentId">The id of the document.</param>
        /// <param name="tagId">The id of the tag to assign.</param>
        public void AssignTag(string documentId, string tagId);

        /// <summary>Removes a tag assignment from an existing document.</summary>
        /// <param name="documentId">The id of the document.</param>
        /// <param name="tagId">The id of the tag to unassign.</param>
        public void UnassignTag(string documentId, string tagId);

        /// <summary>Stores the changed name and color of an existing tag.</summary>
        /// <param name="tag">The tag with its new values.</param>
        public void UpdateTag(Tag tag);

        /// <summary>Deletes the tag with the given id together with all of its assignments to documents.</summary>
        /// <param name="tagId">The id of the tag to delete.</param>
        public void DeleteTag(string tagId);

        /// <summary>Returns all tags currently stored, independently of the user they belong to.</summary>
        /// <returns>Every stored tag.</returns>
        public IEnumerable<Tag> GetAllTags();

        /// <summary>Returns the tag with the specified id.</summary>
        /// <param name="tagId">The id of the tag to retrieve.</param>
        /// <returns>The <see cref="Tag"/> matching the given id.</returns>
        /// <exception cref="System.Collections.Generic.KeyNotFoundException">Thrown when no tag with the given id exists.</exception>
        public Tag GetTag(string tagId);

        /// <summary>Returns the ids of the tags which are assigned to the specified document.</summary>
        /// <param name="documentId">The id of the document.</param>
        /// <returns>A set containing the id of every tag assigned to the document.</returns>
        public ISet<string> GetTagIdsOfDocument(string documentId);

        /// <summary>Returns the ids of all documents currently stored.</summary>
        /// <returns>A set containing every document id.</returns>
        public ISet<string> GetAllDocumentIds();

        /// <summary>Returns the id of the storage location that (transitively) contains the specified containee.</summary>
        /// <param name="containeeId">The id of the containee whose ancestor storage location is sought.</param>
        /// <returns>The id of the enclosing storage location.</returns>
        public string GetIdOfStorageLocationContainedIn(string containeeId);

        /// <summary>Returns whether the specified user is the owner of the specified storage location.</summary>
        /// <param name="userId">The id of the user to check.</param>
        /// <param name="storageLocationId">The id of the storage location to check.</param>
        /// <returns><see langword="true"/> if the user owns the storage location; otherwise <see langword="false"/>.</returns>
        public bool UserIsOwnerOfStorageLocation(string userId, string storageLocationId);

        /// <summary>Returns whether the specified storage location has been shared with the specified user.</summary>
        /// <param name="storageLocationId">The id of the storage location to check.</param>
        /// <param name="userId">The id of the user to check.</param>
        /// <returns><see langword="true"/> if the storage location is shared with the user; otherwise <see langword="false"/>.</returns>
        public bool StorageLocationIsSharedWithUser(string storageLocationId, string userId);

        /// <summary>Returns whether the specified user has been granted the permission to change (edit) the specified storage location and its contents.</summary>
        /// <param name="storageLocationId">The id of the storage location to check.</param>
        /// <param name="userId">The id of the user to check.</param>
        /// <returns><see langword="true"/> if the user may edit the storage location; otherwise <see langword="false"/>.</returns>
        public bool StorageLocationIsEditableByUser(string storageLocationId, string userId);

        /// <summary>Creates a new storage location with the given name and returns its generated id.</summary>
        /// <param name="name">The display name of the new storage location.</param>
        /// <returns>The id of the newly created storage location.</returns>
        public string AddStoragLocation(string name);

        /// <summary>Adds the specified user as a moderator ("owner") of the specified content-object (storage-location, folder or document). A content-object can have several moderators.</summary>
        /// <param name="storageLocationId">The id of the content-object.</param>
        /// <param name="userId">The id of the user who should become a moderator.</param>
        public void SetOwnerOfStorageLocation(string storageLocationId, string userId);

        /// <summary>Returns the ids of all users which are moderators ("owners") of the specified content-object.</summary>
        /// <param name="storageLocationId">The id of the content-object.</param>
        /// <returns>The ids of the moderators; empty if none.</returns>
        public System.Collections.Generic.ISet<string> GetOwnersOfStorageLocation(string storageLocationId);

        /// <summary>Removes the specified user from the moderators ("owners") of the specified content-object.</summary>
        /// <param name="storageLocationId">The id of the content-object.</param>
        /// <param name="userId">The id of the user to remove from the moderators.</param>
        public void RemoveOwnerOfStorageLocation(string storageLocationId, string userId);

        /// <summary>Creates a new folder with the given name and returns its generated id.</summary>
        /// <param name="name">The display name of the new folder.</param>
        /// <returns>The id of the newly created folder.</returns>
        public string AddFolder(string name);

        /// <summary>Returns the id of the direct parent container of the specified containee.</summary>
        /// <param name="containeeId">The id of the containee whose parent is sought.</param>
        /// <returns>The id of the parent container.</returns>
        public string GetParentIdOfContainee(string containeeId);

        /// <summary>Returns whether the specified id belongs to a containee (document or folder).</summary>
        /// <param name="id">The id to check.</param>
        /// <returns><see langword="true"/> if the id identifies a containee; otherwise <see langword="false"/>.</returns>
        public bool IsContaineeId(string id);

        /// <summary>Returns whether the specified id belongs to a storage location.</summary>
        /// <param name="id">The id to check.</param>
        /// <returns><see langword="true"/> if the id identifies a storage location; otherwise <see langword="false"/>.</returns>
        public bool IsStorageLocationId(string id);

        /// <summary>Sets the parent container of the specified containee.</summary>
        /// <param name="containee">The containee whose parent should be set.</param>
        /// <param name="parentContainerId">The id of the new parent container.</param>
        public void SetParentOfContainee(IContainee containee, string parentContainerId);

        /// <summary>Marks the specified document, folder or storage-location as soft-deleted without removing it from the store. The content of a container is not changed.</summary>
        /// <param name="containerOrContaineeId">The id of the document, folder or storage-location to soft-delete.</param>
        public void SoftDelete(string containerOrContaineeId);

        /// <summary>Returns whether the specified folder or storage-location is soft-deleted.</summary>
        /// <param name="containerId">The id of the folder or storage-location.</param>
        public bool ContainerIsSoftDeleted(string containerId);

        /// <summary>Stores the AI-generated summaries of the specified document.</summary>
        /// <param name="documentId">The id of the document whose summaries should be stored.</param>
        /// <param name="shortSummary">The short summary, or <see langword="null"/>.</param>
        /// <param name="longSummary">The long summary, or <see langword="null"/>.</param>
        public void SetAISummary(string documentId, string? shortSummary, string? longSummary);

        /// <summary>Returns the value of the setting with the given key, or <see langword="null"/> if the setting is not set.</summary>
        /// <param name="key">The key of the setting.</param>
        /// <returns>The stored value, or <see langword="null"/> if no value is stored for the key.</returns>
        public string? GetSetting(string key);

        /// <summary>Stores (inserts or updates) the value of the setting with the given key.</summary>
        /// <param name="key">The key of the setting.</param>
        /// <param name="value">The value to store.</param>
        public void SetSetting(string key, string value);

        /// <summary>Stores a new access-token which a user generated.</summary>
        /// <param name="userAccessToken">The token to store. Its id and the hash of its value must not be used by another token.</param>
        public void AddUserAccessToken(UserAccessToken userAccessToken);

        /// <summary>Returns all access-tokens which the given user generated, ordered by their id.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <returns>The tokens of the user, including the expired ones.</returns>
        public IList<UserAccessToken> GetUserAccessTokensOfUser(string userId);

        /// <summary>Returns the access-token (generated by a user) with the given hash of its value, or <see langword="null"/> if there is none.</summary>
        /// <param name="valueHash">The hex-encoded sha256-hash of the value of the token.</param>
        /// <returns>The token (which may be expired), or <see langword="null"/>.</returns>
        public UserAccessToken? GetUserAccessTokenByValueHash(string valueHash);

        /// <summary>Deletes the access-token with the given id if it belongs to the given user.</summary>
        /// <param name="userId">The id of the user who wants to delete the token.</param>
        /// <param name="userAccessTokenId">The id of the token.</param>
        /// <returns><see langword="true"/> if the token was deleted, <see langword="false"/> if the user has no token with this id.</returns>
        public bool DeleteUserAccessToken(string userId, string userAccessTokenId);

        /// <summary>Returns the color-scheme which the given user chose, or <see langword="null"/> if the user did not choose one.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <returns>The stored color-scheme, or <see langword="null"/> if the user has none.</returns>
        public string? GetThemeOfUser(string userId);

        /// <summary>Stores (inserts or updates) the color-scheme of the given user.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <param name="theme">The color-scheme to store. Only "system", "light" and "dark" can be stored.</param>
        public void SetThemeOfUser(string userId, string theme);

        /// <summary>Removes the color-scheme of the given user, so that the user has not chosen one anymore. Does nothing if the user has none.</summary>
        /// <param name="userId">The id of the user.</param>
        public void RemoveThemeOfUser(string userId);

        /// <summary>Returns the format in which the given user wants timestamps to be shown, or <see langword="null"/> if the user did not choose one.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <returns>The stored time-format, or <see langword="null"/> if the user has none.</returns>
        public TimeFormat? GetTimeFormatOfUser(string userId);

        /// <summary>Stores (inserts or updates) the format in which the given user wants timestamps to be shown.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <param name="timeFormat">The time-format to store.</param>
        public void SetTimeFormatOfUser(string userId, TimeFormat timeFormat);

        /// <summary>Removes the time-format of the given user, so that the user has not chosen one anymore. Does nothing if the user has none.</summary>
        /// <param name="userId">The id of the user.</param>
        public void RemoveTimeFormatOfUser(string userId);

        /// <summary>Returns the culture which the given user chose as the language of the user-interface, or <see langword="null"/> if the user did not choose one.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <returns>The stored culture-identifier, or <see langword="null"/> if the user has none.</returns>
        public string? GetCultureOfUser(string userId);

        /// <summary>Stores (inserts or updates) the culture of the given user.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <param name="culture">The culture-identifier to store, for example "en" or "de-AT".</param>
        public void SetCultureOfUser(string userId, string culture);

        /// <summary>Removes the culture of the given user, so that the user has not chosen one anymore. Does nothing if the user has none.</summary>
        /// <param name="userId">The id of the user.</param>
        public void RemoveCultureOfUser(string userId);

        /// <summary>Returns the id of the container which the given user chose as default-target for new documents, or <see langword="null"/> if the user has none.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <returns>The id of the default-container, or <see langword="null"/> if the user has none.</returns>
        public string? GetDefaultContainerOfUser(string userId);

        /// <summary>Stores (inserts or updates) the container which is the default-target for new documents of the given user. A user has at most one default-container, so a former one is replaced.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <param name="containerId">The id of the storage-location or folder.</param>
        public void SetDefaultContainerOfUser(string userId, string containerId);

        /// <summary>Removes the default-container of the given user. Does nothing if the user has none.</summary>
        /// <param name="userId">The id of the user.</param>
        public void RemoveDefaultContainerOfUser(string userId);

        /// <summary>Returns the stored profile-picture of the given user, or <see langword="null"/> if the profile-picture-provider was never asked for it.</summary>
        /// <param name="userId">The id of the user.</param>
        /// <returns>The stored entry (which may state that the provider had no picture), or <see langword="null"/> if there is none.</returns>
        public ProfilePicture? GetProfilePictureOfUser(string userId);

        /// <summary>Stores (inserts or updates) the profile-picture of a user.</summary>
        /// <param name="profilePicture">The entry to store.</param>
        public void SetProfilePictureOfUser(ProfilePicture profilePicture);

        /// <summary>Adds an entry to the <c>DocumentVersion</c>-table which assigns a version (a <c>Documents</c>-row) to a logical document.</summary>
        /// <param name="versionEntry">The version-entry to add.</param>
        public void AddDocumentVersion(DocumentVersionEntry versionEntry);

        /// <summary>Returns all versions of the logical document with the given id, ordered from the oldest to the newest version.</summary>
        /// <param name="documentId">The id of the logical document.</param>
        /// <returns>The version-entries, ordered ascending by version-number.</returns>
        public IReadOnlyList<DocumentVersionEntry> GetVersionsOfDocument(string documentId);

        /// <summary>Returns the version-entry which refers to the given <c>Documents</c>-row (content-id), or <see langword="null"/> if the row is not versioned.</summary>
        /// <param name="contentId">The id of the <c>Documents</c>-row.</param>
        /// <returns>The version-entry, or <see langword="null"/>.</returns>
        public DocumentVersionEntry? GetVersionByContentId(string contentId);

        /// <summary>Sets the <c>IsLatestVersion</c>-flag of the <c>Documents</c>-row with the given id.</summary>
        /// <param name="contentId">The id of the <c>Documents</c>-row.</param>
        /// <param name="isLatestVersion">The value to set.</param>
        public void SetIsLatestVersion(string contentId, bool isLatestVersion);

        /// <summary>Permanently removes the specified container or containee and all associated data from the store.</summary>
        /// <param name="containerOrContaineeId">The id of the container or containee to delete.</param>
        public void HardDelete(string containerOrContaineeId);

        /// <summary>Grants the specified user permission to view the specified storage location.</summary>
        /// <param name="storageLocationId">The id of the storage location to share.</param>
        /// <param name="sharedWithUserId">The id of the user to grant access to.</param>
        public void AuthorizeUserToViewStorageLocation(string storageLocationId, string sharedWithUserId);

        /// <summary>Revokes the specified user's permission to view the specified storage location.</summary>
        /// <param name="storageLocationId">The id of the storage location.</param>
        /// <param name="sharedWithUserId">The id of the user whose access should be revoked.</param>
        public void UnauthorizeUserToViewStorageLocation(string storageLocationId, string sharedWithUserId);

        /// <summary>Grants the specified user the permission to change (edit) the specified storage location and its contents (which also implies the permission to view it).</summary>
        /// <param name="storageLocationId">The id of the storage location.</param>
        /// <param name="editUserId">The id of the user to grant the edit-permission to.</param>
        public void AuthorizeUserToEditStorageLocation(string storageLocationId, string editUserId);

        /// <summary>Revokes the specified user's permission to change (edit) the specified storage location. The view-permission (if granted) is kept.</summary>
        /// <param name="storageLocationId">The id of the storage location.</param>
        /// <param name="editUserId">The id of the user whose edit-permission should be revoked.</param>
        public void UnauthorizeUserToEditStorageLocation(string storageLocationId, string editUserId);

        /// <summary>Renames the specified container to the given new name.</summary>
        /// <param name="containerId">The id of the container to rename.</param>
        /// <param name="newName">The new name to assign.</param>
        public void Rename(string containerId, string newName);

        /// <summary>Updates the specified document on behalf of the requesting user.</summary>
        /// <param name="requesterUserId">The id of the user performing the update.</param>
        /// <param name="updatedDocument">The document object containing the updated values.</param>
        public void Update(string requesterUserId, Document updatedDocument);

        /// <summary>Returns a preview representation of the document with the specified id.</summary>
        /// <param name="id">The id of the document whose preview is requested.</param>
        /// <returns>A <see cref="DocumentPreview"/> for the specified document.</returns>
        public DocumentPreview GetDocumentPreview(string id);

        /// <summary>Returns the ids of all storage locations currently stored.</summary>
        /// <returns>An enumerable of every storage location id.</returns>
        public IEnumerable<string> GetAllStorageLocationIds();

        /// <summary>Returns the storage location with the specified id.</summary>
        /// <param name="storageLocationId">The id of the storage location to retrieve.</param>
        /// <returns>The <see cref="StorageLocation"/> matching the given id.</returns>
        public StorageLocation GetStorageLocation(string storageLocationId);

        /// <summary>Returns the folder with the specified id.</summary>
        /// <param name="folderId">The id of the folder to retrieve.</param>
        /// <returns>The <see cref="Folder"/> matching the given id.</returns>
        public Folder GetFolder(string folderId);

        /// <summary>Returns whether the specified id belongs to a storage location.</summary>
        /// <param name="contentId">The id to check.</param>
        /// <returns><see langword="true"/> if the id identifies a storage location; otherwise <see langword="false"/>.</returns>
        public bool IsStorageLocation(string contentId);

        /// <summary>Returns whether the specified id belongs to a folder.</summary>
        /// <param name="contentId">The id to check.</param>
        /// <returns><see langword="true"/> if the id identifies a folder; otherwise <see langword="false"/>.</returns>
        public bool IsFolder(string contentId);

        /// <summary>Returns whether the specified id belongs to a document.</summary>
        /// <param name="contentId">The id to check.</param>
        /// <returns><see langword="true"/> if the id identifies a document; otherwise <see langword="false"/>.</returns>
        public bool IsDocument(string contentId);

        /// <summary>Returns the highest readable id that has been issued so far.</summary>
        /// <returns>The latest readable id as an unsigned 64-bit integer.</returns>
        public ulong GetLatestReadableId();

        /// <summary>Removes the specified child from the specified parent container.</summary>
        /// <param name="parentId">The id of the parent container.</param>
        /// <param name="childId">The id of the child to remove.</param>
        public void RemoveChild(string parentId, string childId);

        /// <summary>Returns the internal id that corresponds to the given human-readable id.</summary>
        /// <param name="readableId">The human-readable numeric id to look up.</param>
        /// <returns>The internal string id matching the readable id.</returns>
        public string GetIdFromReadableId(uint readableId);

        /// <summary>
        /// This function searches for documents which are available for the given user and matches at least one search-term in any kind.
        /// This function is supposed to order the results descending regarding to relevance.
        /// The result-list does not contain duplicated items.
        /// </summary>
        /// <returns>
        /// Returns an ordered list of document-ids which are available for the given user and match at least one search-term in any kind.
        /// The order is descending regarding to relevance.
        /// </returns>
        public IList<string> Search(string searchTerm);

        /// <summary>Returns the ids of all documents that must be hard-deleted immediately.</summary>
        /// <returns>An enumerable of document ids that are due for hard deletion.</returns>
        public IEnumerable<string> GetIdsOfDocumentsWhichMustBeHardDeletedNow();

        /// <summary>Resets the persistence store to its initial empty state.</summary>
        public void Reset();

        /// <summary>
        /// Returns the user that is linked to the given external OIDC provider and subject.
        /// Returns <see langword="null"/> if no such user exists.
        /// </summary>
        public Model.BusinessTypes.User? GetUserByExternalLogin(string providerId, string subject);

        /// <summary>Stores the given name and the family name of the person the given user belongs to. A value which is <see langword="null"/> removes the stored one.</summary>
        public void SetNameOfPersonOfUser(string userId, string? givenName, string? familyName);

        /// <summary>Returns whether a user with the given external login exists.</summary>
        public bool UserWithExternalLoginExists(string providerId, string subject);

        #region Metadata-fields

        /// <summary>Persists a new storage-location-specific custom metadata-field-definition.</summary>
        /// <param name="definition">The field-definition to create.</param>
        public void CreateMetadataFieldDefinition(MetadataFieldDefinition definition);

        /// <summary>Stores the changed name of an existing metadata-field-definition.</summary>
        /// <param name="definition">The field-definition with its new name.</param>
        public void UpdateMetadataFieldDefinition(MetadataFieldDefinition definition);

        /// <summary>Deletes the metadata-field-definition with the given id together with all document-values stored for it.</summary>
        /// <param name="fieldDefinitionId">The id of the field-definition to delete.</param>
        public void DeleteMetadataFieldDefinition(string fieldDefinitionId);

        /// <summary>Returns the metadata-field-definition with the given id.</summary>
        /// <param name="fieldDefinitionId">The id of the field-definition to retrieve.</param>
        /// <returns>The matching <see cref="MetadataFieldDefinition"/>.</returns>
        public MetadataFieldDefinition GetMetadataFieldDefinition(string fieldDefinitionId);

        /// <summary>Returns all metadata-field-definitions defined for the given storage-location.</summary>
        /// <param name="storageLocationId">The id of the storage-location.</param>
        /// <returns>The field-definitions of the storage-location; empty if none.</returns>
        public IEnumerable<MetadataFieldDefinition> GetMetadataFieldDefinitionsOfStorageLocation(string storageLocationId);

        /// <summary>Sets (inserts or updates) the value the given document holds for the given metadata-field.</summary>
        /// <param name="documentId">The id of the document.</param>
        /// <param name="fieldDefinitionId">The id of the metadata-field-definition.</param>
        /// <param name="value">The value to store (a boolean-value is stored as "true"/"false").</param>
        public void SetDocumentMetadataValue(string documentId, string fieldDefinitionId, string value);

        /// <summary>Removes the value the given document holds for the given metadata-field (if any).</summary>
        /// <param name="documentId">The id of the document.</param>
        /// <param name="fieldDefinitionId">The id of the metadata-field-definition.</param>
        public void RemoveDocumentMetadataValue(string documentId, string fieldDefinitionId);

        /// <summary>Returns all metadata-values the given document holds, keyed by the field-definition-id.</summary>
        /// <param name="documentId">The id of the document.</param>
        /// <returns>A dictionary of field-definition-id to value; empty if the document has no values.</returns>
        public IDictionary<string, string> GetMetadataValuesOfDocument(string documentId);

        #endregion
    }
}
