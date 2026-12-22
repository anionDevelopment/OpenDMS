using GRYLibrary.Core.Misc;
using OpenDMSBackend.Core.Services;

namespace OpenDMSBackend.Core.Misc
{
    public abstract class SQLProvider : AbstractSQLProvider, ISQLProvider
    {
        /// <summary>Initializes the SQL provider for the specified database type.</summary>
        /// <param name="databaseType">The database type identifier used to locate the embedded SQL script folder (e.g. "MariaDB" or "PostgreSQL").</param>
        public SQLProvider(string databaseType) : base($"OpenDMSBackend.Core.Resources.Database.{databaseType}.Statements") { }

        /// <inheritdoc />
        public string GetScriptResetDatabase()
        {
            return this.LoadSQLScript("ResetDatabase");
        }

        /// <inheritdoc />
        public string GetScriptRoleExists()
        {
            return this.LoadSQLScript("RoleExists");
        }

        /// <inheritdoc />
        public string GetScriptAddDocument()
        {
            return this.LoadSQLScript("AddDocument");
        }

        /// <inheritdoc />
        public string GetScriptUpdateDocument()
        {
            return this.LoadSQLScript("UpdateDocument");
        }

        /// <inheritdoc />
        public string GetScriptSoftDeleteDocument()
        {
            return this.LoadSQLScript("SoftDeleteDocument");
        }

        /// <inheritdoc />
        public string GetScriptSoftDeleteFolder()
        {
            return this.LoadSQLScript("SoftDeleteFolder");
        }

        /// <inheritdoc />
        public string GetScriptSoftDeleteStorageLocation()
        {
            return this.LoadSQLScript("SoftDeleteStorageLocation");
        }

        /// <inheritdoc />
        public string GetScriptContainerIsSoftDeleted()
        {
            return this.LoadSQLScript("ContainerIsSoftDeleted");
        }

        /// <inheritdoc />
        public string GetScriptSetAISummary()
        {
            return this.LoadSQLScript("SetAISummary");
        }

        /// <inheritdoc />
        public string GetScriptGetSetting()
        {
            return this.LoadSQLScript("GetSetting");
        }

        /// <inheritdoc />
        public string GetScriptSetSetting()
        {
            return this.LoadSQLScript("SetSetting");
        }

        /// <inheritdoc />
        public string GetScriptGetThemeOfUser()
        {
            return this.LoadSQLScript("GetThemeOfUser");
        }

        /// <inheritdoc />
        public string GetScriptSetThemeOfUser()
        {
            return this.LoadSQLScript("SetThemeOfUser");
        }

        /// <inheritdoc />
        public string GetScriptAddUserAccessToken()
        {
            return this.LoadSQLScript("AddUserAccessToken");
        }

        /// <inheritdoc />
        public string GetScriptGetUserAccessTokensOfUser()
        {
            return this.LoadSQLScript("GetUserAccessTokensOfUser");
        }

        /// <inheritdoc />
        public string GetScriptGetUserAccessTokenByValueHash()
        {
            return this.LoadSQLScript("GetUserAccessTokenByValueHash");
        }

        /// <inheritdoc />
        public string GetScriptDeleteUserAccessToken()
        {
            return this.LoadSQLScript("DeleteUserAccessToken");
        }

        /// <inheritdoc />
        public string GetScriptRemoveThemeOfUser()
        {
            return this.LoadSQLScript("RemoveThemeOfUser");
        }

        /// <inheritdoc />
        public string GetScriptGetTimeFormatOfUser()
        {
            return this.LoadSQLScript("GetTimeFormatOfUser");
        }

        /// <inheritdoc />
        public string GetScriptSetTimeFormatOfUser()
        {
            return this.LoadSQLScript("SetTimeFormatOfUser");
        }

        /// <inheritdoc />
        public string GetScriptRemoveTimeFormatOfUser()
        {
            return this.LoadSQLScript("RemoveTimeFormatOfUser");
        }

        /// <inheritdoc />
        public string GetScriptGetCultureOfUser()
        {
            return this.LoadSQLScript("GetCultureOfUser");
        }

        /// <inheritdoc />
        public string GetScriptSetCultureOfUser()
        {
            return this.LoadSQLScript("SetCultureOfUser");
        }

        /// <inheritdoc />
        public string GetScriptRemoveCultureOfUser()
        {
            return this.LoadSQLScript("RemoveCultureOfUser");
        }

        /// <inheritdoc />
        public string GetScriptGetDefaultContainerOfUser()
        {
            return this.LoadSQLScript("GetDefaultContainerOfUser");
        }

        /// <inheritdoc />
        public string GetScriptSetDefaultContainerOfUser()
        {
            return this.LoadSQLScript("SetDefaultContainerOfUser");
        }

        /// <inheritdoc />
        public string GetScriptRemoveDefaultContainerOfUser()
        {
            return this.LoadSQLScript("RemoveDefaultContainerOfUser");
        }

        /// <inheritdoc />
        public string GetScriptGetProfilePictureOfUser()
        {
            return this.LoadSQLScript("GetProfilePictureOfUser");
        }

        /// <inheritdoc />
        public string GetScriptSetProfilePictureOfUser()
        {
            return this.LoadSQLScript("SetProfilePictureOfUser");
        }

        /// <inheritdoc />
        public string GetScriptAddDocumentVersion()
        {
            return this.LoadSQLScript("AddDocumentVersion");
        }

        /// <inheritdoc />
        public string GetScriptGetVersionsOfDocument()
        {
            return this.LoadSQLScript("GetVersionsOfDocument");
        }

        /// <inheritdoc />
        public string GetScriptGetVersionByContentId()
        {
            return this.LoadSQLScript("GetVersionByContentId");
        }

        /// <inheritdoc />
        public string GetScriptSetIsLatestVersion()
        {
            return this.LoadSQLScript("SetIsLatestVersion");
        }

        /// <inheritdoc />
        public string GetScriptAddRole()
        {
            return this.LoadSQLScript("AddRole");
        }

        /// <inheritdoc />
        public string GetScriptGetAllRoles()
        {
            return this.LoadSQLScript("GetAllRoles");
        }

        /// <inheritdoc />
        public string GetScriptUpdateRole()
        {
            return this.LoadSQLScript("UpdateRole");
        }

        /// <inheritdoc />
        public string GetScriptUserWithNameExists()
        {
            return this.LoadSQLScript("UserWithNameExists");
        }

        /// <inheritdoc />
        public string GetScriptAddUser()
        {
            return this.LoadSQLScript("AddUser");
        }

        /// <inheritdoc />
        public string GetScriptUserHasRole()
        {
            return this.LoadSQLScript("UserHasRole");
        }

        /// <inheritdoc />
        public string GetScriptAddRoleToUser()
        {
            return this.LoadSQLScript("AddRoleToUser");
        }

        /// <inheritdoc />
        public string GetScriptUserWithIdExists()
        {
            return this.LoadSQLScript("UserWithIdExists");
        }

        /// <inheritdoc />
        public string GetScriptGetAmountOfDocuments()
        {
            return this.LoadSQLScript("GetAmountOfDocuments");
        }

        /// <inheritdoc />
        public string GetScriptGetUserByName()
        {
            return this.LoadSQLScript("GetUserByName");
        }

        /// <inheritdoc />
        public string GetScriptAddAccessToken()
        {
            return this.LoadSQLScript("AddAccessToken");
        }

        /// <inheritdoc />
        public string GetScriptGetAccessToken()
        {
            return this.LoadSQLScript("GetAccessToken");
        }

        /// <inheritdoc />
        public string GetScriptGetDocument()
        {
            return this.LoadSQLScript("GetDocument");
        }

        /// <inheritdoc />
        public string GetScriptIsFolder()
        {
            return this.LoadSQLScript("IsFolder");
        }

        /// <inheritdoc />
        public string GetScriptIsStorageLocation()
        {
            return this.LoadSQLScript("IsStorageLocation");
        }

        /// <inheritdoc />
        public string GetScriptIsDocument()
        {
            return this.LoadSQLScript("IsDocument");
        }

        /// <inheritdoc />
        public string GetScriptGetUserById()
        {
            return this.LoadSQLScript("GetUserById");
        }

        /// <inheritdoc />
        public string GetScriptGetAllAccessTokenForUser()
        {
            return this.LoadSQLScript("GetAllAccessTokenForUser");
        }

        /// <inheritdoc />
        public string GetScriptRemoveAccessToken()
        {
            return this.LoadSQLScript("RemoveAccessToken");
        }

        /// <inheritdoc />
        public string GetScriptGetParentIdOfContainee()
        {
            return this.LoadSQLScript("GetParentIdOfContainee");
        }

        /// <inheritdoc />
        public string GetScriptGetAllStorageLocationIds()
        {
            return this.LoadSQLScript("GetAllStorageLocationIds");
        }

        /// <inheritdoc />
        public string GetScriptGetStorageLocation()
        {
            return this.LoadSQLScript("GetStorageLocation");
        }

        /// <inheritdoc />
        public string GetScriptGetFolder()
        {
            return this.LoadSQLScript("GetFolder");
        }

        /// <inheritdoc />
        public string GetScriptGetIdFromReadableId()
        {
            return this.LoadSQLScript("GetIdFromReadableId");
        }

        /// <inheritdoc />
        public string GetScriptSearch()
        {
            return this.LoadSQLScript("Search");
        }

        /// <inheritdoc />
        public string GetScriptGetDocumentPreview()
        {
            return this.LoadSQLScript("GetDocumentPreview");
        }

        /// <inheritdoc />
        public string GetScriptDeleteInheritedRoles()
        {
            return this.LoadSQLScript("DeleteInheritedRoles");
        }

        /// <inheritdoc />
        public string GetScriptAddInheritedRole()
        {
            return this.LoadSQLScript("AddInheritedRole");
        }

        /// <inheritdoc />
        public string GetScriptGetRoleByName()
        {
            return this.LoadSQLScript("GetRoleByName");
        }

        /// <inheritdoc />
        public string GetScriptGetRoleById()
        {
            return this.LoadSQLScript("GetRoleById");
        }

        /// <inheritdoc />
        public string GetScriptGetInheritedRoles()
        {
            return this.LoadSQLScript("GetInheritedRoles");
        }

        /// <inheritdoc />
        public string GetScriptAddStorageLocation()
        {
            return this.LoadSQLScript("AddStorageLocation");
        }

        /// <inheritdoc />
        public string GetScriptAddFolder()
        {
            return this.LoadSQLScript("AddFolder");
        }

        /// <inheritdoc />
        public string GetScriptAddOrUpdateOwnerOfStorageLocation()
        {
            return this.LoadSQLScript("AddOrUpdateOwnerOfStorageLocation");
        }

        /// <inheritdoc />
        public string GetScriptSetParentOfContainee()
        {
            return this.LoadSQLScript("SetParentOfContainee");
        }

        /// <inheritdoc />
        public string GetScriptGetTagsOfDocument()
        {
            return this.LoadSQLScript("GetTagsOfDocument");
        }

        /// <inheritdoc />
        public string GetScriptGetTag()
        {
            return this.LoadSQLScript("GetTag");
        }

        /// <inheritdoc />
        public string GetScriptGetAllDocumentIds()
        {
            return this.LoadSQLScript("GetAllDocumentIds");
        }

        /// <inheritdoc />
        public string GetScriptGetAllTags()
        {
            return this.LoadSQLScript("GetAllTags");
        }

        /// <inheritdoc />
        public string GetScriptAddTag()
        {
            return this.LoadSQLScript("AddTag");
        }

        /// <inheritdoc />
        public string GetScriptUpdateTag()
        {
            return this.LoadSQLScript("UpdateTag");
        }

        /// <inheritdoc />
        public string GetScriptDeleteTag()
        {
            return this.LoadSQLScript("DeleteTag");
        }

        /// <inheritdoc />
        public string GetScriptUnassignTagFromAllDocuments()
        {
            return this.LoadSQLScript("UnassignTagFromAllDocuments");
        }

        /// <inheritdoc />
        public string GetScriptGetRolesOfUser()
        {
            return this.LoadSQLScript("GetRolesOfUser");
        }

        /// <inheritdoc />
        public string GetScriptGetStorageLocationIdOfContainee()
        {
            return this.LoadSQLScript("GetStorageLocationIdOfContainee");
        }

        /// <inheritdoc />
        public string GetScriptGetContentOfContainer()
        {
            return this.LoadSQLScript("GetContentOfContainer");
        }

        /// <inheritdoc />
        public string GetScriptDeleteDirectlyInheritedRoles()
        {
            return this.LoadSQLScript("DeleteDirectlyInheritedRoles");
        }

        /// <inheritdoc />
        public string GetScriptAddDirectlyInheritedRoles()
        {
            return this.LoadSQLScript("AddDirectlyInheritedRoles");
        }

        /// <inheritdoc />
        public string GetScriptInsertRole()
        {
            return this.LoadSQLScript("InsertRole");
        }

        /// <inheritdoc />
        public string GetScriptGetDirectlyInheritedRoleIds()
        {
            return this.LoadSQLScript("GetDirectlyInheritedRoleIds");
        }

        /// <inheritdoc />
        public string GetScriptGetUserByExternalLogin()
        {
            return this.LoadSQLScript("GetUserByExternalLogin");
        }

        /// <inheritdoc />
        public string GetScriptRenameFolder()
        {
            return this.LoadSQLScript("RenameFolder");
        }

        /// <inheritdoc />
        public string GetScriptRenameStorageLocation()
        {
            return this.LoadSQLScript("RenameStorageLocation");
        }

        /// <inheritdoc />
        public string GetScriptGetAllUsers()
        {
            return this.LoadSQLScript("GetAllUsers");
        }

        /// <inheritdoc />
        public string GetScriptSetNameOfPersonOfUser()
        {
            return this.LoadSQLScript("SetNameOfPersonOfUser");
        }

        /// <inheritdoc />
        public string GetScriptIsUserOwnerOfStorageLocation()
        {
            return this.LoadSQLScript("IsUserOwnerOfStorageLocation");
        }

        /// <inheritdoc />
        public string GetScriptGetOwnersOfStorageLocation()
        {
            return this.LoadSQLScript("GetOwnersOfStorageLocation");
        }

        /// <inheritdoc />
        public string GetScriptRemoveOwnerOfStorageLocation()
        {
            return this.LoadSQLScript("RemoveOwnerOfStorageLocation");
        }

        /// <inheritdoc />
        public string GetScriptStorageLocationIsSharedWithUser()
        {
            return this.LoadSQLScript("StorageLocationIsSharedWithUser");
        }

        /// <inheritdoc />
        public string GetScriptStorageLocationIsEditableByUser()
        {
            return this.LoadSQLScript("StorageLocationIsEditableByUser");
        }

        /// <inheritdoc />
        public string GetScriptAuthorizeUserToViewStorageLocation()
        {
            return this.LoadSQLScript("AuthorizeUserToViewStorageLocation");
        }

        /// <inheritdoc />
        public string GetScriptAuthorizeUserToEditStorageLocation()
        {
            return this.LoadSQLScript("AuthorizeUserToEditStorageLocation");
        }

        /// <inheritdoc />
        public string GetScriptUnauthorizeUserToViewStorageLocation()
        {
            return this.LoadSQLScript("UnauthorizeUserToViewStorageLocation");
        }

        /// <inheritdoc />
        public string GetScriptUnauthorizeUserToEditStorageLocation()
        {
            return this.LoadSQLScript("UnauthorizeUserToEditStorageLocation");
        }

        /// <inheritdoc />
        public string GetScriptRemoveRoleFromUser()
        {
            return this.LoadSQLScript("RemoveRoleFromUser");
        }

        /// <inheritdoc />
        public string GetScriptAssignTag()
        {
            return this.LoadSQLScript("AssignTag");
        }

        /// <inheritdoc />
        public string GetScriptUnassignTag()
        {
            return this.LoadSQLScript("UnassignTag");
        }

        /// <inheritdoc />
        public string GetScriptHardDeleteDocument()
        {
            return this.LoadSQLScript("HardDeleteDocument");
        }

        /// <inheritdoc />
        public string GetScriptUnassignAllTagsOfDocument()
        {
            return this.LoadSQLScript("UnassignAllTagsOfDocument");
        }

        /// <inheritdoc />
        public string GetScriptGetIdsOfDocumentsWhichMustBeHardDeletedNow()
        {
            return this.LoadSQLScript("GetIdsOfDocumentsWhichMustBeHardDeletedNow");
        }

        /// <inheritdoc />
        public string GetScriptGetInventoryStatistics()
        {
            return this.LoadSQLScript("GetInventoryStatistics");
        }

        /// <inheritdoc />
        public string GetScriptGetDocumentStatisticsEntries()
        {
            return this.LoadSQLScript("GetDocumentStatisticsEntries");
        }

        /// <inheritdoc />
        public string GetScriptRemoveChild()
        {
            return this.LoadSQLScript("RemoveChild");
        }

        /// <inheritdoc />
        public string GetScriptCreateMetadataFieldDefinition()
        {
            return this.LoadSQLScript("CreateMetadataFieldDefinition");
        }

        /// <inheritdoc />
        public string GetScriptUpdateMetadataFieldDefinition()
        {
            return this.LoadSQLScript("UpdateMetadataFieldDefinition");
        }

        /// <inheritdoc />
        public string GetScriptDeleteMetadataFieldDefinition()
        {
            return this.LoadSQLScript("DeleteMetadataFieldDefinition");
        }

        /// <inheritdoc />
        public string GetScriptDeleteMetadataValuesOfField()
        {
            return this.LoadSQLScript("DeleteMetadataValuesOfField");
        }

        /// <inheritdoc />
        public string GetScriptGetMetadataFieldDefinition()
        {
            return this.LoadSQLScript("GetMetadataFieldDefinition");
        }

        /// <inheritdoc />
        public string GetScriptGetMetadataFieldDefinitionsOfStorageLocation()
        {
            return this.LoadSQLScript("GetMetadataFieldDefinitionsOfStorageLocation");
        }

        /// <inheritdoc />
        public string GetScriptSetDocumentMetadataValue()
        {
            return this.LoadSQLScript("SetDocumentMetadataValue");
        }

        /// <inheritdoc />
        public string GetScriptRemoveDocumentMetadataValue()
        {
            return this.LoadSQLScript("RemoveDocumentMetadataValue");
        }

        /// <inheritdoc />
        public string GetScriptGetMetadataValuesOfDocument()
        {
            return this.LoadSQLScript("GetMetadataValuesOfDocument");
        }
    }
}
