using GRYLibrary.Core.APIServer.CommonAuthenticationTypes;
using GRYLibrary.Core.APIServer.Services.Database;
using GRYLibrary.Core.APIServer.Services.Interfaces;
using GRYLibrary.Core.APIServer.Services.Logger;
using GRYLibrary.Core.APIServer.Settings;
using GRYLibrary.Core.APIServer.Utilities;
using GRYLibrary.Core.APIServer.Utilities.InitializationStates;
using GRYLibrary.Core.Logging.GRYLogger;
using GRYLibrary.Core.Misc;
using GRYLibrary.Core.Misc.Strings;
using OpenDMSBackend.Core.Model.BusinessTypes;
using OpenDMSBackend.Core.Model.DTOs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using GUtilities = GRYLibrary.Core.Misc.Utilities;
using Role = GRYLibrary.Core.APIServer.CommonDBTypes.Role;

namespace OpenDMSBackend.Core.Services
{
    public sealed class DatabasePersistence : IInitializable, IPersistence
    {
        private readonly ISQLProvider _SQLProvider;
        private static readonly object _Lock = new object();
        private readonly ITimeService _TimeService;
        private readonly IGRYLog _Log;
        private readonly IApplicationConstants _Constants;
        private readonly IOpenDMSDatabaseInteractor _Database;

        public InitializationState InitializationState { get; private set; }

        /// <summary>Initializes a new database-backed persistence instance.</summary>
        /// <param name="database">The database interactor used to execute SQL commands.</param>
        /// <param name="timeService">The service used to obtain the current time.</param>
        /// <param name="log">The logger for diagnostic output.</param>
        /// <param name="constants">Application-wide constants including the data folder path.</param>
        public DatabasePersistence(IOpenDMSDatabaseInteractor database, ITimeService timeService, IServerLog log, IApplicationConstants constants)
        {
            this._TimeService = timeService;
            this._Database = database;
            this._Log = log.Logger;
            this._SQLProvider = database.GetSQLProvider();
            this.InitializationState = new Uninitialized();
            this._Constants = constants;
        }

        #region AccessDatabase
        private void RunTransaction(string nameOfAction, bool runTransactional, params Action<DbCommand>[] actions)
        {
            lock (_Lock)
            {
                DBUtilities.RunTransaction<IOpenDMSDatabaseInteractor>(nameOfAction, this._Log, this._Database, runTransactional, actions);
            }
        }

        private T?[] RunTransaction<T>(string nameOfAction, bool runTransactional, params Func<DbCommand, T?>[] functions)
        {
            lock (_Lock)
            {
                return DBUtilities.RunTransaction<T, IOpenDMSDatabaseInteractor>(nameOfAction, this._Log, this._Database, runTransactional, functions);
            }
        }

        #endregion


        #region Save/Load document binary
        private string GetDocumentsDataFolder()
        {
            string result = Path.Combine(this._Constants.GetDataFolder(), "Documents");
            GUtilities.EnsureDirectoryExists(result);
            return result;
        }
        private string GetContentFilePath(string documentId)
        {
            return Path.Combine(this.GetDocumentsDataFolder(), "document_" + documentId + ".content.dat");
        }

        private long GetContentSizeInBytes(string documentId)
        {
            FileInfo contentFile = new FileInfo(this.GetContentFilePath(documentId));
            return contentFile.Exists ? contentFile.Length : 0;
        }

        private void SaveDocument(Document document)
        {
            string dataFilePath = this.GetContentFilePath(document.Id);
            GUtilities.EnsureFileExists(dataFilePath);
            File.WriteAllBytes(dataFilePath, document.Content);

            string previewFilePath = Path.Combine(this.GetDocumentsDataFolder(), "document_" + document.Id + ".preview.dat");
            GUtilities.EnsureFileExists(previewFilePath);
            File.WriteAllBytes(previewFilePath, document.Preview);
        }

        private byte[] LoadDocumentPreview(string id)
        {
            string dataFilePath = Path.Combine(this.GetDocumentsDataFolder(), "document_" + id + ".preview.dat");
            GUtilities.AssertCondition(File.Exists(dataFilePath), $"Document with id {id} could not be loaded.");
            byte[] result = File.ReadAllBytes(dataFilePath);
            return result;
        }

        private byte[] LoadDocument(string id)
        {
            string dataFilePath = this.GetContentFilePath(id);
            GUtilities.AssertCondition(File.Exists(dataFilePath), $"Document with id {id} could not be loaded.");
            byte[] result = File.ReadAllBytes(dataFilePath);
            return result;
        }
        #endregion

        /// <inheritdoc />
        public void CreateDocument(Document document)
        {
            this.RunTransaction(nameof(CreateDocument), true, (command) =>
            {
                this.SaveDocument(document);
                command.CommandText = this._SQLProvider.GetScriptAddDocument();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", document.Id));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Title", document.Title.Value));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Filename", document.Filename.Value));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("OriginalFilename", document.OriginalFilename.Value));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("ImportDate", this.ToDateTime(document.ImportDate), typeof(DateTime)));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("IsLatestVersion", document.IsLatestVersion));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("IsHardDeleted", document.IsHardDeleted));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("ReadableId", document.ReadableId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("MIMEType", document.MIMEType.Value));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("OCRContent", document.OCRContent));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("IsSoftDeleted", document.IsSoftDeleted));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("DeleteIsNotAllowedBefore", this.ToDateTime(document.DeleteIsNotAllowedBefore), typeof(DateTime)));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("MustBeHardDeletedAfter", this.ToDateTime(document.MustBeHardDeletedAfter), typeof(DateTime)));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("GroupOfBusinessOwner", document.GroupOfBusinessOwner));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("AssignedLanguages", Core.Misc.Utilities.LanguagesListToString(document.AssignedLanguages)));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("AddedByUserId", document.AddedByUserId, typeof(string)));
                command.ExecuteNonQuery();
            });
            //persist the metadata-values the document holds (usually empty for a fresh document; populated when a new version copies them over).
            foreach (KeyValuePair<string, string> metadataValue in document.MetadataValues)
            {
                this.SetDocumentMetadataValue(document.Id, metadataValue.Key, metadataValue.Value);
            }
        }

        private DateTime? ToDateTime(DateTimeOffset? value)
        {
            if (value.HasValue && !default(DateTimeOffset).Equals(value))
            {
                // return value.Value.UtcDateTime;//does not work due to "    System.ArgumentException: Cannot write DateTime with Kind=UTC to PostgreSQL type 'timestamp without time zone', consider using 'timestamp with time zone'. Note that it's not possible to mix DateTimes with different Kinds in an array, range, or multirange. (Parameter 'value')
                DateTime dt = value.Value.UtcDateTime;
                return new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, dt.Second);
            }
            else
            {
                return null;
            }
        }
        private DateTimeOffset ToDateTimeOffset(DateTime dateTime)
        {
            try
            {
                return new DateTimeOffset(dateTime);
            }
            catch
            {
                throw;
            }
        }
        private DateTimeOffset? ToNullableDateTimeOffset(DateTime? dateTime)
        {
            if (dateTime.HasValue && !default(DateTime).Equals(dateTime))
            {
                return this.ToDateTimeOffset(dateTime.Value);
            }
            else
            {
                return null;
            }
        }

        /// <inheritdoc />
        public IDictionary<string, User> GetAllUsers()
        {
            List<User> users = this.RunTransaction(nameof(GetAllUsers), true, (cmd) =>
            {
                List<User> result = new List<User>();
                cmd.CommandText = this._SQLProvider.GetScriptGetAllUsers();
                using DbDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    User user = new User();
                    user.Id = reader.GetString(0);
                    user.Name = reader.GetString(1);
                    user.PasswordHash = DBUtilities.GetNullableValue<string>(reader, 2);
                    user.EMailAddress = DBUtilities.GetNullableValue<string>(reader, 3);
                    user.UserIsActivated = reader.GetBoolean(4);
                    user.UserIsLocked = reader.GetBoolean(5);
                    user.RegistrationMoment = reader.GetDateTime(6);
                    user.GivenName = DBUtilities.GetNullableValue<string>(reader, 7);
                    user.FamilyName = DBUtilities.GetNullableValue<string>(reader, 8);
                    result.Add(user);
                }
                reader.Close();
                return result;
            })[0]!;
            Dictionary<string, User> usersById = new Dictionary<string, User>();
            foreach (User user in users)
            {
                this.EnrichWithRoles(user);
                usersById[user.Id] = user;
            }
            return usersById;
        }

        /// <inheritdoc />
        public ISet<Role> GetAllRoles()
        {
            ISet<Role> roles = GUtilities.GetValue(this.RunTransaction(nameof(GetAllRoles), true, (command) =>
            {
                ISet<Role> rolesInternal = new HashSet<Role>();
                command.CommandText = this._SQLProvider.GetScriptGetAllRoles();
                using (DbDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string id = reader.GetString(0);
                        string name = reader.GetString(1);
                        rolesInternal.Add(new Role() { Id = id, Name = name });
                    }
                    reader.Close();
                    return rolesInternal;
                }
                ;
            })[0]);
            foreach (Role role in roles)
            {
                this.EnrichWithDirectlyInheritedRoles(role);
            }
            return roles;
        }

        private void EnrichWithDirectlyInheritedRoles(Role role)
        {
            //TODO loading inherited roles is very inefficient currently, this should be optimized
            ISet<string> inheritedRoleIds = GUtilities.GetValue(this.RunTransaction(nameof(EnrichWithDirectlyInheritedRoles), true, (command) =>
            {
                ISet<string> inheritedRoleIdsInternal = new HashSet<string>();
                command.CommandText = this._SQLProvider.GetScriptGetDirectlyInheritedRoleIds();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("RoleId", role.Id));
                using (DbDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        inheritedRoleIdsInternal.Add(reader.GetString(0));
                    }
                    reader.Close();
                    return inheritedRoleIdsInternal;
                }
                ;
            })[0]);
            foreach (string inheritedRoleId in inheritedRoleIds)
            {
                role.DirectlyInheritedRoles.Add(this.GetRoleById(inheritedRoleId));
            }
        }

        /// <inheritdoc />
        public void AddRole(Role role)
        {
            this.RunTransaction(nameof(AddRole), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptInsertRole();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", role.Id));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Name", role.Name));
                command.ExecuteNonQuery();
            }, (command) =>
            {
                //TODO check if inherited roles must be updated
            });
        }

        /// <inheritdoc />
        public void UpdateRole(Role role)
        {
            this.RunTransaction(nameof(UpdateRole), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptUpdateRole();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", role.Id));
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Name", role.Name));
                cmd.ExecuteNonQuery();
            }, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptDeleteDirectlyInheritedRoles();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("RoleId", role.Id));
                cmd.ExecuteNonQuery();
            }, (cmd) =>
            {
                if (role.DirectlyInheritedRoles.Any())
                {
                    List<string> insertLines = new List<string>();
                    uint index = 0;
                    cmd.Parameters.Clear();
                    foreach (Role directlyInheritedRole in role.DirectlyInheritedRoles)
                    {
                        insertLines.Add($"(@RoleId{index}, @InheritedRoleId{index})");//attention: this syntax must always be both: mariadb-compliant and postgresql-compliant
                        cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter($"RoleId{index}", role.Id));
                        cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter($"InheritedRoleId{index}", directlyInheritedRole.Id));
                        index++;
                    }
                    cmd.CommandText = this._SQLProvider.GetScriptAddDirectlyInheritedRoles().Replace("__generated__", string.Join(",\n        ", insertLines));
                    cmd.ExecuteNonQuery();
                }
            });
        }

        /// <inheritdoc />
        public void DeleteRoleByName(string roleName)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc />
        public bool AccessTokenExists(string accessToken, out User user)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc />
        public void AddUser(User user)
        {
            this.RunTransaction(nameof(AddUser) + "_" + user.Id, true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptAddUser();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", user.Id));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Name", user.Name));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("PasswordHash", user.PasswordHash, typeof(string)));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("EMailAddress", user.EMailAddress, typeof(string)));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserIsActivated", user.UserIsActivated));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserIsLocked", user.UserIsLocked));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("RegistrationMoment", user.RegistrationMoment));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("TOTPActivated", user.TOTP?.IsActicated, typeof(bool)));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("TOTPSecretKey", user.TOTP?.SecretKey, typeof(string)));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("ExternalLoginProvider", user.ExternalLoginProvider, typeof(string)));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("ExternalLoginSubject", user.ExternalLoginSubject, typeof(string)));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("GivenName", user.GivenName, typeof(string)));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("FamilyName", user.FamilyName, typeof(string)));

                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public bool UserWithNameExists(string userName)
        {
            return this.RunTransaction(nameof(UserWithNameExists), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptUserWithNameExists();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserName", userName));
                using DbDataReader reader = cmd.ExecuteReader();
                return reader.HasRows;
            })[0];
        }

        /// <inheritdoc />
        public bool UserWithIdExists(string userId)
        {
            return this.RunTransaction(nameof(UserWithIdExists), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptUserWithIdExists();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                using DbDataReader reader = cmd.ExecuteReader();
                return reader.HasRows;
            })[0];
        }

        /// <inheritdoc />
        public User GetUserById(string userId)
        {
            User result = GUtilities.GetValue(this.RunTransaction(nameof(GetUserById), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptGetUserById();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", userId));
                using DbDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    User user = new User();
                    user.Id = userId;
                    user.Name = reader.GetString(1);
                    user.PasswordHash = DBUtilities.GetNullableValue<string>(reader, 2);//null when the user uses an external authentication-provider
                    user.EMailAddress = DBUtilities.GetNullableValue<string>(reader, 3);
                    user.UserIsActivated = reader.GetBoolean(4);
                    user.UserIsLocked = reader.GetBoolean(5);
                    user.RegistrationMoment = reader.GetDateTime(6);
                    user.ExternalLoginProvider = DBUtilities.GetNullableValue<string>(reader, 9);
                    user.ExternalLoginSubject = DBUtilities.GetNullableValue<string>(reader, 10);
                    user.GivenName = DBUtilities.GetNullableValue<string>(reader, 11);
                    user.FamilyName = DBUtilities.GetNullableValue<string>(reader, 12);
                    return user;
                }
                else
                {
                    throw new KeyNotFoundException($"No user found with id '{userId}'");
                }
            })[0]);
            this.EnrichWithRoles(result);
            this.EnrichWithAccessToken(result);
            this.EnrichWithTOTPToken(result);
            return result;
        }
        private void EnrichWithRoles(User user)
        {
            ISet<Role> allRoles = this.GetAllRoles();
            foreach (Role role in allRoles)
            {
                if (this.UserHasRole(user.Id, role.Id))
                {
                    user.Roles.Add(role);
                }
            }
        }

        /// <inheritdoc />
        public User GetUserByName(string userName)
        {
            lock (_Lock)
            {
                User result = GUtilities.GetValue(this.RunTransaction(nameof(GetUserByName) + "_" + userName, true, (cmd) =>
                {
                    cmd.CommandText = this._SQLProvider.GetScriptGetUserByName();
                    cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Name", userName));
                    using DbDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        reader.Read();
                        User user = new User();
                        user.Id = reader.GetString(0);
                        user.Name = reader.GetString(1);
                        user.PasswordHash = DBUtilities.GetNullableValue<string>(reader, 2);
                        user.EMailAddress = DBUtilities.GetNullableValue<string>(reader, 3);
                        user.UserIsActivated = reader.GetBoolean(4);
                        user.UserIsLocked = reader.GetBoolean(5);
                        user.RegistrationMoment = reader.GetDateTime(6);
                        user.ExternalLoginProvider = DBUtilities.GetNullableValue<string>(reader, 9);
                        user.ExternalLoginSubject = DBUtilities.GetNullableValue<string>(reader, 10);
                        user.GivenName = DBUtilities.GetNullableValue<string>(reader, 11);
                        user.FamilyName = DBUtilities.GetNullableValue<string>(reader, 12);
                        return user;
                    }
                    else
                    {
                        throw new KeyNotFoundException($"No user found with username '{userName}'");
                    }
                })[0]);
                this.EnrichWithRoles(result);
                this.EnrichWithAccessToken(result);
                this.EnrichWithTOTPToken(result);
                return result;
            }
        }

        private void EnrichWithTOTPToken(User result)
        {
            //TODO
        }

        private void EnrichWithAccessToken(User user)
        {
            this.RunTransaction(nameof(EnrichWithAccessToken), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptGetAllAccessTokenForUser();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", user.Id));
                using DbDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        user.AccessToken.Add(new AccessToken()
                        {
                            Value = reader.GetString(0),
                            ExpiredMoment = reader.GetDateTime(1),
                            OwnerUserId = user.Id
                        });
                    }
                }
            });
        }

        /// <inheritdoc />
        public void RemoveUser(string userId)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc />
        public bool RoleExists(string roleName)
        {
            return this.RunTransaction(nameof(RoleExists), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptRoleExists();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("RoleName", roleName));
                using DbDataReader reader = cmd.ExecuteReader();
                return reader.HasRows;
            })[0];
        }

        /// <inheritdoc />
        public void AddRoleToUser(string userId, string roleId)
        {
            this.RunTransaction(nameof(AddRoleToUser), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptAddRoleToUser();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("RoleId", roleId));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public void RemoveRoleFromUser(string userId, string roleId)
        {
            this.RunTransaction(nameof(RemoveRoleFromUser), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptRemoveRoleFromUser();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("RoleId", roleId));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public bool UserHasRole(string userId, string roleId)
        {
            return this.RunTransaction(nameof(UserHasRole), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptUserHasRole();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("RoleId", roleId));
                using DbDataReader reader = cmd.ExecuteReader();
                return reader.HasRows;
            })[0];
        }

        /// <inheritdoc />
        public User GetUserByAccessToken(string accessToken)
        {
            return this.GetUserById(this.GetAccessToken(accessToken).OwnerUserId);
        }

        /// <inheritdoc />
        public void UpdateUser(User user)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc />
        public uint GetAmountOfDocuments()
        {
            return this.RunTransaction(nameof(GetAmountOfDocuments), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptGetAmountOfDocuments();
                using DbDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    return (uint)reader.GetInt32(0);
                }
                else
                {
                    return (uint)0;
                }
            })[0];
        }


        /// <inheritdoc />
        public InventoryStatistics GetInventoryStatistics()
        {
            return GUtilities.GetValue(this.RunTransaction(nameof(GetInventoryStatistics), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptGetInventoryStatistics();
                using DbDataReader reader = cmd.ExecuteReader();
                reader.Read();
                return new InventoryStatistics()
                {
                    AmountOfNotDeletedDocuments = Convert.ToInt64(reader.GetValue(0)),
                    AmountOfSoftDeletedDocuments = Convert.ToInt64(reader.GetValue(1)),
                    AmountOfHardDeletedDocuments = Convert.ToInt64(reader.GetValue(2)),
                    AmountOfDocumentsWithoutExtractedText = Convert.ToInt64(reader.GetValue(3)),
                    AmountOfStorageLocations = Convert.ToInt64(reader.GetValue(4)),
                    AmountOfFolders = Convert.ToInt64(reader.GetValue(5)),
                    AmountOfTags = Convert.ToInt64(reader.GetValue(6)),
                    AmountOfMetadataFieldDefinitions = Convert.ToInt64(reader.GetValue(7)),
                };
            })[0]);
        }

        /// <inheritdoc />
        public IEnumerable<DocumentStatisticsEntry> GetDocumentStatisticsEntries()
        {
            List<DocumentStatisticsEntry> result = GUtilities.GetValue(this.RunTransaction(nameof(GetDocumentStatisticsEntries), true, (cmd) =>
            {
                List<DocumentStatisticsEntry> entries = new List<DocumentStatisticsEntry>();
                cmd.CommandText = this._SQLProvider.GetScriptGetDocumentStatisticsEntries();
                using DbDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    //the content-size is determined afterwards (outside of the database-transaction), because it is read from the file-system.
                    entries.Add(new DocumentStatisticsEntry(reader.GetString(0), DBUtilities.GetNullableValue<string>(reader, 1), reader.GetBoolean(2), reader.GetBoolean(3), Convert.ToInt64(reader.GetValue(4)) != 0, Convert.ToInt64(reader.GetValue(5)) != 0, Convert.ToInt64(reader.GetValue(6)) != 0, 0));
                }
                return entries;
            })[0]);
            foreach (DocumentStatisticsEntry entry in result)
            {
                entry.ContentSizeInBytes = this.GetContentSizeInBytes(entry.ContentId);
            }
            return result;
        }

        /// <inheritdoc />
        public (bool, Exception?) IsAvailable()
        {
            lock (_Lock)
            {
                bool result = this._Database.GetGenericDatabaseInteractor().TryGetConnection(out _, out Exception? e);
                return (result, e);
            }
        }

        /// <inheritdoc />
        public Document GetDocument(string id)
        {
            lock (_Lock)
            {
                Document result = GUtilities.GetValue(this.RunTransaction(nameof(GetDocument), true, (cmd) =>
                {
                    try
                    {
                        cmd.CommandText = this._SQLProvider.GetScriptGetDocument();
                        cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", id));
                        using DbDataReader reader = cmd.ExecuteReader();
                        if (reader.HasRows)
                        {
                            reader.Read();
                            //a hard-deleted document has its binary-content and preview removed from the file-system, so they are not loaded (they would no longer exist).
                            bool isHardDeleted = reader.GetBoolean(16);
                            Document document = new Document(id,
                                OneLineString.From(reader.GetString(0)),//title
                                OneLineString.From(reader.GetString(1)),//filename
                                OneLineString.From(reader.GetString(2)),//original filename
                                this.ToDateTimeOffset(DBUtilities.GetNullableValue<DateTime>(reader, 3)),//importdate
                                (uint)reader.GetInt32(5),//readableid
                                new HashSet<Tag>(),//tags
                                OneLineString.From(reader.GetString(6)),//mimetype
                                isHardDeleted ? Array.Empty<byte>() : this.LoadDocument(id),//content
                                reader.GetString(7),//ocrcontent
                                isHardDeleted ? Array.Empty<byte>() : this.LoadDocumentPreview(id),//preview
                                reader.GetBoolean(8),//is soft deleted
                                this.ToNullableDateTimeOffset(DBUtilities.GetNullableValue<DateTime>(reader, 9)),//delete is not allowed before
                                 this.ToNullableDateTimeOffset(DBUtilities.GetNullableValue<DateTime>(reader, 10)),//must be deleted after
                                reader.GetString(11),//businessowner
                                Core.Misc.Utilities.StringToLanguagesList(reader.GetString(12)),//languages
                                DBUtilities.GetNullableValue<string>(reader, 13)//userid; null for a document which was added by an automatic operation (for example an import) instead of by a user
                            );
                            document.IsLatestVersion = reader.GetBoolean(4);//is latest version
                            document.IsHardDeleted = isHardDeleted;
                            document.AISummaryShort = DBUtilities.GetNullableValue<string>(reader, 14);
                            document.AISummaryLong = DBUtilities.GetNullableValue<string>(reader, 15);
                            return document;
                        }
                        else
                        {
                            throw new KeyNotFoundException($"No document found with document '{id}'");
                        }
                    }
                    catch
                    {
                        throw;
                    }
                })[0]);
                this.EnrichWithTags(result);
                this.EnrichWithVersionInfo(result);
                this.EnrichWithMetadataValues(result);
                return result;
            }
        }

        private void EnrichWithMetadataValues(Document document)
        {
            foreach (KeyValuePair<string, string> metadataValue in this.GetMetadataValuesOfDocument(document.Id))
            {
                document.MetadataValues[metadataValue.Key] = metadataValue.Value;
            }
        }

        private void EnrichWithVersionInfo(Document document)
        {
            DocumentVersionEntry? versionEntry = this.GetVersionByContentId(document.Id);
            if (versionEntry != null)
            {
                document.VersionNumber = versionEntry.Version;
                document.VersionTimestamp = versionEntry.Timestamp;
            }
        }

        private void EnrichWithTags(Document document)
        {
            ISet<string> tagIds = this.GetTagIdsOfDocument(document.Id);
            foreach (string tagId in tagIds)
            {
                document.Tags.Add(this.GetTag(tagId));
            }
        }

        /// <inheritdoc />
        public void CreateTag(Tag tag)
        {
            this.RunTransaction(nameof(CreateTag), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptAddTag();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", tag.Id));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Name", tag.Name));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Color", tag.Color.ColorCode));
                //the type is stated explicitly, because a global tag has no owner and the value is therefore null.
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("OwnerUserId", tag.OwnerUserId, typeof(string)));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public void UpdateTag(Tag tag)
        {
            this.RunTransaction(nameof(UpdateTag), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptUpdateTag();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", tag.Id));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Name", tag.Name));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Color", tag.Color.ColorCode));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public void DeleteTag(string tagId)
        {
            this.RunTransaction(nameof(DeleteTag), true, (command) =>
            {
                //remove the tag from every document it is assigned to first ...
                command.CommandText = this._SQLProvider.GetScriptUnassignTagFromAllDocuments();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("TagId", tagId));
                command.ExecuteNonQuery();
            }, (command) =>
            {
                //... then remove the tag itself.
                command.CommandText = this._SQLProvider.GetScriptDeleteTag();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", tagId));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public void AssignTag(string documentId, string tagId)
        {
            this.RunTransaction(nameof(AssignTag), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptAssignTag();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("DocumentId", documentId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("TagId", tagId));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public void UnassignTag(string documentId, string tagId)
        {
            this.RunTransaction(nameof(UnassignTag), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptUnassignTag();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("DocumentId", documentId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("TagId", tagId));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public IEnumerable<Tag> GetAllTags()
        {
            HashSet<Tag> result = new HashSet<Tag>();
            this.RunTransaction(nameof(GetAllTags), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptGetAllTags();
                using (DbDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(ReadTag(reader));
                    }
                }
            });
            return result;
        }
        /// <inheritdoc />
        public Tag GetTag(string id)
        {
            return GUtilities.GetValue(this.RunTransaction(nameof(GetTag), true, (command) =>
              {
                  command.CommandText = this._SQLProvider.GetScriptGetTag();
                  command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", id));
                  using DbDataReader reader = command.ExecuteReader();
                  if (reader.HasRows)
                  {
                      reader.Read();
                      return ReadTag(reader);
                  }
                  else
                  {
                      throw new KeyNotFoundException($"No tag found with id '{id}'.");
                  }
              })[0]);
        }

        /// <summary>Reads a tag from the current row of the given reader, which must select the columns id, name, color and owner-user-id in this order.</summary>
        private static Tag ReadTag(DbDataReader reader)
        {
            return new Tag(
                reader.GetString(0),
                reader.GetString(1),
                new ExtendedColor(reader.GetInt32(2)),
                reader.IsDBNull(3) ? null : reader.GetString(3)
            );
        }
        /// <inheritdoc />
        public ISet<string> GetTagIdsOfDocument(string documentId)
        {
            HashSet<string> result = new HashSet<string>();
            this.RunTransaction(nameof(GetTagIdsOfDocument), true, (command) =>
             {
                 command.CommandText = this._SQLProvider.GetScriptGetTagsOfDocument();
                 command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("DocumentId", documentId));
                 using (DbDataReader reader = command.ExecuteReader())
                 {
                     while (reader.Read())
                     {
                         result.Add(reader.GetString(0));
                     }
                 }
             });
            return result;
        }

        /// <inheritdoc />
        public ISet<string> GetAllDocumentIds()
        {
            HashSet<string> result = new HashSet<string>();
            this.RunTransaction(nameof(GetAllDocumentIds), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptGetAllDocumentIds();
                using (DbDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(reader.GetString(0));
                    }
                }
            });
            return result;
        }

        /// <inheritdoc />
        public string GetIdOfStorageLocationContainedIn(string containeeId)
        {
            return GUtilities.GetValue(this.RunTransaction(nameof(GetIdOfStorageLocationContainedIn), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptGetStorageLocationIdOfContainee();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("ContaineeId", containeeId));
                using DbDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    //the script returns exactly the one container of the hierarchy which is a storage-location.
                    reader.Read();
                    return reader.GetString(0);
                }
                else
                {
                    throw new KeyNotFoundException($"No storage-location found for containee with id '{containeeId}'.");
                }
            })[0]);
        }

        /// <inheritdoc />
        public bool UserIsOwnerOfStorageLocation(string userId, string storageLocationId)
        {
            return this.RunStorageLocationUserExistsQuery(this._SQLProvider.GetScriptIsUserOwnerOfStorageLocation(), storageLocationId, userId);
        }

        private bool RunStorageLocationUserExistsQuery(string script, string storageLocationId, string userId)
        {
            return this.RunTransaction(nameof(RunStorageLocationUserExistsQuery), true, (command) =>
            {
                command.CommandText = script;
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("StorageLocationId", storageLocationId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                using DbDataReader reader = command.ExecuteReader();
                return reader.HasRows;
            })[0];
        }

        private void RunStorageLocationUserCommand(string script, string storageLocationId, string userId)
        {
            this.RunTransaction(nameof(RunStorageLocationUserCommand), true, (command) =>
            {
                command.CommandText = script;
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("StorageLocationId", storageLocationId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public bool StorageLocationIsSharedWithUser(string storageLocationId, string userId)
        {
            return this.RunStorageLocationUserExistsQuery(this._SQLProvider.GetScriptStorageLocationIsSharedWithUser(), storageLocationId, userId);
        }

        /// <inheritdoc />
        public bool StorageLocationIsEditableByUser(string storageLocationId, string userId)
        {
            return this.RunStorageLocationUserExistsQuery(this._SQLProvider.GetScriptStorageLocationIsEditableByUser(), storageLocationId, userId);
        }

        /// <inheritdoc />
        public ISet<string> GetOwnersOfStorageLocation(string storageLocationId)
        {
            return this.RunTransaction(nameof(GetOwnersOfStorageLocation), true, (command) =>
            {
                HashSet<string> result = new HashSet<string>();
                command.CommandText = this._SQLProvider.GetScriptGetOwnersOfStorageLocation();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("StorageLocationId", storageLocationId));
                using DbDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(reader.GetString(0));
                }
                reader.Close();
                return (ISet<string>)result;
            })[0]!;
        }

        /// <inheritdoc />
        public void RemoveOwnerOfStorageLocation(string storageLocationId, string userId)
        {
            this.RunStorageLocationUserCommand(this._SQLProvider.GetScriptRemoveOwnerOfStorageLocation(), storageLocationId, userId);
        }

        /// <inheritdoc />
        public string AddStoragLocation(string name)
        {
            string id = Guid.NewGuid().ToString();
            this.RunTransaction(nameof(AddStoragLocation), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptAddStorageLocation();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", id));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Name", name));
                command.ExecuteNonQuery();
            });
            return id;
        }

        /// <inheritdoc />
        public void SetOwnerOfStorageLocation(string storageLocationId, string userId)
        {
            this.RunTransaction(nameof(SetOwnerOfStorageLocation), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptAddOrUpdateOwnerOfStorageLocation();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("StorageLocationId", storageLocationId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public string AddFolder(string name)
        {
            string id = Guid.NewGuid().ToString();
            this.RunTransaction(nameof(AddFolder), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptAddFolder();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", id));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Name", name));
                command.ExecuteNonQuery();
            });
            return id;
        }

        /// <inheritdoc />
        public void SetParentOfContainee(IContainee containee, string parentContainerId)
        {
            this.RunTransaction(nameof(SetParentOfContainee), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptSetParentOfContainee();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("ContainerId", parentContainerId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("ContaineeId", containee.Id));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public void HardDelete(string containerOrContaineeId)
        {
            if (this.IsDocument(containerOrContaineeId))
            {
                this.HardDeleteDocument(containerOrContaineeId);
            }
            else
            {
                //hard-deleting containers (folders/storage-locations) is a separate concern and not part of the regulated document-deletion (issue #11).
                throw new NotImplementedException("Hard-deleting containers (folders/storage-locations) is not implemented; only documents can be hard-deleted.");
            }
        }

        /// <summary>Hard-deletes a document: its binary-content and preview are removed from the file-system, its OCR-content and AI-summaries are cleared, its tags are unassigned and it is marked as hard-deleted. The metadata-row and version-entry are kept for traceability and no new version is created.</summary>
        private void HardDeleteDocument(string documentId)
        {
            this.DeleteDocumentFiles(documentId);
            this.RunTransaction(nameof(HardDeleteDocument), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptHardDeleteDocument();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", documentId));
                command.ExecuteNonQuery();
            }, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptUnassignAllTagsOfDocument();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", documentId));
                command.ExecuteNonQuery();
            });
        }

        private void DeleteDocumentFiles(string documentId)
        {
            string contentFilePath = this.GetContentFilePath(documentId);
            string previewFilePath = Path.Combine(this.GetDocumentsDataFolder(), "document_" + documentId + ".preview.dat");
            if (File.Exists(contentFilePath))
            {
                File.Delete(contentFilePath);
            }
            if (File.Exists(previewFilePath))
            {
                File.Delete(previewFilePath);
            }
        }

        /// <inheritdoc />
        public void AuthorizeUserToViewStorageLocation(string storageLocationId, string sharedWithUserId)
        {
            this.RunStorageLocationUserCommand(this._SQLProvider.GetScriptAuthorizeUserToViewStorageLocation(), storageLocationId, sharedWithUserId);
        }

        /// <inheritdoc />
        public void UnauthorizeUserToViewStorageLocation(string storageLocationId, string sharedWithUserId)
        {
            this.RunStorageLocationUserCommand(this._SQLProvider.GetScriptUnauthorizeUserToViewStorageLocation(), storageLocationId, sharedWithUserId);
        }

        /// <inheritdoc />
        public void AuthorizeUserToEditStorageLocation(string storageLocationId, string editUserId)
        {
            this.RunStorageLocationUserCommand(this._SQLProvider.GetScriptAuthorizeUserToEditStorageLocation(), storageLocationId, editUserId);
        }

        /// <inheritdoc />
        public void UnauthorizeUserToEditStorageLocation(string storageLocationId, string editUserId)
        {
            this.RunStorageLocationUserCommand(this._SQLProvider.GetScriptUnauthorizeUserToEditStorageLocation(), storageLocationId, editUserId);
        }

        /// <inheritdoc />
        public void Rename(string containerId, string newName)
        {
            string script = this.IsFolder(containerId)
                ? this._SQLProvider.GetScriptRenameFolder()
                : this._SQLProvider.GetScriptRenameStorageLocation();
            this.RunTransaction(nameof(Rename), true, (command) =>
            {
                command.CommandText = script;
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", containerId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Name", newName));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public void Update(string requesterUserId, Document document)
        {
            this.RunTransaction(nameof(Update), true, (command) =>
            {
                if (!document.IsHardDeleted)
                {
                    //the binary content and the preview are stored in the file-system, so they have to be written as well; a hard-deleted document is skipped because its files were removed on purpose and must not reappear.
                    this.SaveDocument(document);
                }
                command.CommandText = this._SQLProvider.GetScriptUpdateDocument();

                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", document.Id));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Title", document.Title.Value));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Filename", document.Filename.Value));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("MIMEType", document.MIMEType.Value));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("OCRContent", document.OCRContent));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("IsSoftDeleted", document.IsSoftDeleted));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("DeleteIsNotAllowedBefore", this.ToDateTime(document.DeleteIsNotAllowedBefore), typeof(DateTime)));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("MustBeHardDeletedAfter", this.ToDateTime(document.MustBeHardDeletedAfter), typeof(DateTime)));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("GroupOfBusinessOwner", document.GroupOfBusinessOwner));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("AssignedLanguages", Core.Misc.Utilities.LanguagesListToString(document.AssignedLanguages)));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public IContainer GetContainerById(string containerId)
        {
            if (this.IsStorageLocation(containerId))
            {
                return this.GetStorageLocation(containerId);
            }
            if (this.IsFolder(containerId))
            {
                return this.GetFolder(containerId);
            }
            throw new KeyNotFoundException($"No {nameof(IContainer)} available with id \"{containerId}\".");
        }

        /// <inheritdoc />
        public IContainee GetContaineeById(string containeeId)
        {
            if (this.IsDocument(containeeId))
            {
                return this.GetDocument(containeeId);
            }
            if (this.IsFolder(containeeId))
            {
                return this.GetFolder(containeeId);
            }
            throw new KeyNotFoundException($"No {nameof(IContainee)} available with id \"{containeeId}\".");
        }

        /// <inheritdoc />
        public string GetParentIdOfContainee(string containeeId)
        {
            return GUtilities.GetValue(this.RunTransaction(nameof(GetParentIdOfContainee), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptGetParentIdOfContainee();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("ContaineeId", containeeId));
                using DbDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    string result = reader.GetString(0);
                    return result;
                }
                else
                {
                    throw new KeyNotFoundException($"No container found for containee '{containeeId}'.");
                }
            })[0]);
        }

        /// <inheritdoc />
        public bool IsContaineeId(string id)
        {
            return this.IsDocument(id) || this.IsFolder(id);
        }

        /// <inheritdoc />
        public bool IsStorageLocationId(string id)
        {
            //this is the same check as IsStorageLocation; both exist because IPersistence declares both. The check is implemented once to keep them consistent.
            return this.IsStorageLocation(id);
        }

        /// <inheritdoc />
        public DocumentPreview GetDocumentPreview(string id)
        {
            DocumentPreview result = GUtilities.GetValue(this.RunTransaction(nameof(GetDocumentPreview), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptGetDocumentPreview();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", id));
                using DbDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    //select "Title", "Filename", "OriginalFilename", "ImportDate", "IsLatestVersion", "ReadableId", "MIMEType", "IsSoftDeleted","DeleteIsNotAllowedBefore","MustBeHardDeletedAfter","GroupOfBusinessOwner", "AssignedLanguages","AddedByUserId","AISummaryShort","IsHardDeleted"
                    //a hard-deleted document has its preview removed from the file-system, so it is not loaded (it would no longer exist).
                    bool isHardDeleted = reader.GetBoolean(14);
                    DocumentPreview document = new DocumentPreview(
                        id,//id
                        OneLineString.From(reader.GetString(0)),//title
                        OneLineString.From(reader.GetString(1)),//filename
                        OneLineString.From(reader.GetString(2)),//originalfilename
                        this.ToDateTimeOffset(reader.GetDateTime(3)),//import time
                        new HashSet<Tag>(),
                        (uint)reader.GetInt32(5),//readable id
                        OneLineString.From(reader.GetString(6)),//mimetype
                        isHardDeleted ? Array.Empty<byte>() : this.LoadDocumentPreview(id),
                        reader.GetBoolean(7),//isdeleted
                        this.ToNullableDateTimeOffset(DBUtilities.GetNullableValue<DateTime>(reader, 8)),//delete is not allowed before
                        this.ToNullableDateTimeOffset(DBUtilities.GetNullableValue<DateTime>(reader, 9)),//must be deleted after
                        reader.GetString(10),//business owner
                        Core.Misc.Utilities.StringToLanguagesList(GUtilities.GetValue(DBUtilities.GetNullableValue<string>(reader, 11))), //languages
                        DBUtilities.GetNullableValue<string>(reader, 12)//creator-user-id; null for a document which was added by an automatic operation (for example an import) instead of by a user
                    );
                    document.IsLatestVersion = reader.GetBoolean(4);//is latest version
                    document.IsHardDeleted = isHardDeleted;
                    document.AISummaryShort = DBUtilities.GetNullableValue<string>(reader, 13);
                    //TODO load tags
                    return document;
                }
                else
                {
                    throw new KeyNotFoundException($"No document found with document '{id}'");
                }
            })[0]);
            DocumentVersionEntry? versionEntry = this.GetVersionByContentId(id);
            if (versionEntry != null)
            {
                result.VersionNumber = versionEntry.Version;
                result.VersionTimestamp = versionEntry.Timestamp;
            }
            return result;
        }

        /// <inheritdoc />
        public IEnumerable<string> GetAllStorageLocationIds()
        {
            ISet<string> result = GUtilities.GetValue(this.RunTransaction(nameof(GetAllStorageLocationIds), true, (command) =>
            {
                ISet<string> storageLocationIds = new HashSet<string>();
                command.CommandText = this._SQLProvider.GetScriptGetAllStorageLocationIds();
                using (DbDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string id = reader.GetString(0);
                        storageLocationIds.Add(id);
                    }
                    reader.Close();
                    return storageLocationIds;
                }
                ;
            })[0]);
            return result;
        }

        /// <inheritdoc />
        public StorageLocation GetStorageLocation(string storageLocationId)
        {
            StorageLocation result = GUtilities.GetValue(this.RunTransaction(nameof(GetStorageLocation), true, (command) =>
            {
                StorageLocation? result = null;
                command.CommandText = this._SQLProvider.GetScriptGetStorageLocation();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", storageLocationId));
                using (DbDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result = new StorageLocation(storageLocationId, reader.GetString(0), reader.GetBoolean(1));
                    }
                    reader.Close();
                    if (result == null)
                    {
                        throw new KeyNotFoundException($"No storage location found with id '{storageLocationId}'");
                    }
                    return result;
                }
            })[0]);
            this.EnrichWithContainees(result);//this can be optimized regarding to performance: this function loads the full objects (folder and document, recursive) from the database. but in practice, only the ids are required for the requested DTO in most cases and loading the other properties as well is just unnecessary.
            return result;
        }

        /// <inheritdoc />
        public Folder GetFolder(string folderId)
        {
            Folder result = GUtilities.GetValue(this.RunTransaction(nameof(GetFolder), true, (command) =>
            {
                Folder? result = null;
                command.CommandText = this._SQLProvider.GetScriptGetFolder();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", folderId));
                using (DbDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result = new Folder(folderId, reader.GetString(0), reader.GetBoolean(1));
                    }
                    reader.Close();
                    if (result == null)
                    {
                        throw new KeyNotFoundException($"No folder found with id '{folderId}'");
                    }
                    return result;
                }
            })[0]);
            this.EnrichWithContainees(result);
            return result;
        }

        private void EnrichWithContainees(IContainer container)
        {
            container.Content = new HashSet<IContainee>();
            ISet<string> contentIds = GUtilities.GetValue(this.RunTransaction(nameof(EnrichWithContainees), true, (cmd) =>
            {
                ISet<string> idList = new HashSet<string>();
                cmd.CommandText = this._SQLProvider.GetScriptGetContentOfContainer();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("ContainerId", container.Id));
                using DbDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        idList.Add(reader.GetString(0));
                    }
                }
                return idList;
            })[0]);
            foreach (string id in contentIds)
            {
                container.Content.Add(this.GetContaineeById(id));
            }
        }

        /// <inheritdoc />
        public bool IsStorageLocation(string contentId)
        {
            return this.RunTransaction(nameof(IsStorageLocation), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptIsStorageLocation();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", contentId));
                using DbDataReader reader = cmd.ExecuteReader();
                reader.Read();
                return reader.HasRows;
            })[0];
        }

        /// <inheritdoc />
        public bool IsFolder(string contentId)
        {
            return this.RunTransaction(nameof(IsFolder), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptIsFolder();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", contentId));
                using DbDataReader reader = cmd.ExecuteReader();
                reader.Read();
                return reader.HasRows;
            })[0];
        }

        /// <inheritdoc />
        public bool IsDocument(string contentId)
        {
            return this.RunTransaction(nameof(IsDocument), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptIsDocument();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", contentId));
                using DbDataReader reader = cmd.ExecuteReader();
                reader.Read();
                return reader.HasRows;
            })[0];
        }

        /// <inheritdoc />
        public AccessToken GetAccessToken(string accessToken)
        {
            return GUtilities.GetValue(this.RunTransaction(nameof(GetAccessToken), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptGetAccessToken();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Value", accessToken));
                using DbDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    AccessToken result = new AccessToken();
                    result.Value = accessToken;
                    result.ExpiredMoment = this.ToDateTimeOffset(reader.GetFieldValue<DateTime>(0));
                    result.OwnerUserId = reader.GetString(1);
                    return result;
                }
                else
                {
                    throw new KeyNotFoundException($"No access-token found with value '{accessToken}'");
                }
            })[0]);
        }

        public void AddAccessToken(string userId, AccessToken newAccessToken)
        {
            this.RunTransaction(nameof(AddAccessToken), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptAddAccessToken();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Value", newAccessToken.Value));
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("ExpiredMoment", newAccessToken.ExpiredMoment));
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                cmd.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public void RemoveAccessToken(string accessToken)
        {
            this.RunTransaction(nameof(RemoveAccessToken), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptRemoveAccessToken();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Value", accessToken));
                cmd.ExecuteNonQuery();
            });
        }

        public void Housekeeping()
        {
            //TODO 
        }

        /// <inheritdoc />
        public ulong GetLatestReadableId()
        {
            return this.GetAmountOfDocuments();
        }

        /// <inheritdoc />
        public ISet<AccessToken> GetAllAccessTokenOfUser(string userId)
        {
            return GUtilities.GetValue(this.RunTransaction(nameof(GetAllAccessTokenOfUser), true, (cmd) =>
            {
                ISet<AccessToken> result = new HashSet<AccessToken>();
                cmd.CommandText = this._SQLProvider.GetScriptGetAllAccessTokenForUser();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                using DbDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        AccessToken accessToken = new AccessToken();
                        accessToken.OwnerUserId = userId;
                        accessToken.Value = reader.GetString(0);
                        accessToken.ExpiredMoment = reader.GetDateTime(1);
                        result.Add(accessToken);
                    }
                }
                return result;
            })[0]);
        }

        /// <inheritdoc />
        public void RemoveChild(string parentId, string childId)
        {
            this.RunTransaction(nameof(RemoveChild), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptRemoveChild();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("ParentId", parentId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("ChildId", childId));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public string GetIdFromReadableId(uint readableId)
        {
            return GUtilities.GetValue(this.RunTransaction(nameof(GetIdFromReadableId), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptGetIdFromReadableId();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("ReadableId", readableId));
                using DbDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    string result = reader.GetString(0);
                    return result;
                }
                else
                {
                    throw new KeyNotFoundException($"No document found for containee '{readableId}'.");
                }
            })[0]);
        }

        /// <inheritdoc />
        public IList<string> Search(string searchTerm)
        {
            return GUtilities.GetValue(this.RunTransaction(nameof(Search), true, (cmd) =>
            {
                IDictionary<string, uint> result = new Dictionary<string, uint>();
                cmd.CommandText = this._SQLProvider.GetScriptSearch();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("SearchTerm", searchTerm));
                using DbDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        uint score = (uint)reader.GetInt32(1);
                        if (0 < score)
                        {
                            result[reader.GetString(0)] = score;
                        }
                    }
                }
                return result.OrderByDescending(kvp => kvp.Value).Select(kvp => kvp.Key).ToList();
            })[0]);
        }

        /// <inheritdoc />
        public Role GetRoleByName(string roleName)
        {
            Role result = GUtilities.GetValue(this.RunTransaction(nameof(GetRoleByName), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptGetRoleByName();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Name", roleName));
                using DbDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    Role role = new Role();
                    role.Id = reader.GetString(0);
                    role.Name = roleName;
                    return role;
                }
                else
                {
                    throw new KeyNotFoundException($"No role found with rolename '{roleName}'");
                }
            })[0]);
            this.EnrichWithDirectlyInheritedRoles(result);
            return result;
        }

        /// <inheritdoc />
        public Role GetRoleById(string roleId)
        {
            Role result = GUtilities.GetValue(this.RunTransaction(nameof(GetRoleById), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptGetRoleById();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", roleId));
                using DbDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    Role role = new Role();
                    role.Id = roleId;
                    role.Name = reader.GetString(0);
                    return role;
                }
                else
                {
                    throw new KeyNotFoundException($"No role found with id '{roleId}'");
                }
            })[0]);
            this.EnrichWithDirectlyInheritedRoles(result);
            return result;
        }

        /// <inheritdoc />
        public void SoftDelete(string containerOrContaineeId)
        {
            Core.Misc.Utilities.DoForContentObject(this, containerOrContaineeId,
                (storageLocationId) => this.SoftDeleteContainer(storageLocationId, this._SQLProvider.GetScriptSoftDeleteStorageLocation()),
                (folderId) => this.SoftDeleteContainer(folderId, this._SQLProvider.GetScriptSoftDeleteFolder()),
                this.SoftDeleteDocument);
        }

        private void SoftDeleteContainer(string containerId, string script)
        {
            this.RunTransaction(nameof(SoftDeleteContainer), true, (command) =>
            {
                command.CommandText = script;
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", containerId));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public bool ContainerIsSoftDeleted(string containerId)
        {
            return this.RunTransaction(nameof(ContainerIsSoftDeleted), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptContainerIsSoftDeleted();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", containerId));
                using DbDataReader reader = command.ExecuteReader();
                return reader.HasRows;
            })[0];
        }

        private void SoftDeleteDocument(string documentId)
        {
            this.RunTransaction(nameof(SoftDeleteDocument), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptSoftDeleteDocument();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", documentId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("IsSoftDeleted", true));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public void SetAISummary(string documentId, string? shortSummary, string? longSummary)
        {
            this.RunTransaction(nameof(SetAISummary), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptSetAISummary();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", documentId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("AISummaryShort", shortSummary, typeof(string)));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("AISummaryLong", longSummary, typeof(string)));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public string? GetSetting(string key)
        {
            return this.RunTransaction(nameof(GetSetting), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptGetSetting();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Key", key));
                using DbDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    return reader.GetString(0);
                }
                else
                {
                    return null;
                }
            })[0];
        }

        /// <inheritdoc />
        public void SetSetting(string key, string value)
        {
            this.RunTransaction(nameof(SetSetting), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptSetSetting();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Key", key));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Value", value));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public void AddUserAccessToken(UserAccessToken userAccessToken)
        {
            this.RunTransaction(nameof(AddUserAccessToken), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptAddUserAccessToken();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", userAccessToken.Id));
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userAccessToken.UserId));
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Name", userAccessToken.Name, typeof(string)));
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("ValueHash", userAccessToken.ValueHash));
                //the moment is stored in utc (see ReadUserAccessToken).
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("ExpiredMoment", userAccessToken.ExpiredMoment?.ToUniversalTime(), typeof(DateTimeOffset)));
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("IsAllowedToModify", userAccessToken.Permissions.IsAllowedToModify));
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("IsAllowedToRetrieveSensitiveData", userAccessToken.Permissions.IsAllowedToRetrieveSensitiveData));
                cmd.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public IList<UserAccessToken> GetUserAccessTokensOfUser(string userId)
        {
            return this.RunTransaction<IList<UserAccessToken>>(nameof(GetUserAccessTokensOfUser), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptGetUserAccessTokensOfUser();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                using DbDataReader reader = cmd.ExecuteReader();
                IList<UserAccessToken> result = new List<UserAccessToken>();
                while (reader.Read())
                {
                    result.Add(ReadUserAccessToken(reader));
                }
                return result;
            })[0]!;
        }

        /// <inheritdoc />
        public UserAccessToken? GetUserAccessTokenByValueHash(string valueHash)
        {
            return this.RunTransaction<UserAccessToken?>(nameof(GetUserAccessTokenByValueHash), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptGetUserAccessTokenByValueHash();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("ValueHash", valueHash));
                using DbDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return ReadUserAccessToken(reader);
                }
                else
                {
                    return null;
                }
            })[0];
        }

        /// <inheritdoc />
        public bool DeleteUserAccessToken(string userId, string userAccessTokenId)
        {
            return this.RunTransaction<bool>(nameof(DeleteUserAccessToken), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptDeleteUserAccessToken();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", userAccessTokenId));
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                return 0 < cmd.ExecuteNonQuery();
            })[0];
        }

        /// <summary>Reads a row of the statements which select "Id", "UserId", "Name", "ValueHash", "ExpiredMoment", "IsAllowedToModify" and "IsAllowedToRetrieveSensitiveData" of the table "UserAccessTokens".</summary>
        private static UserAccessToken ReadUserAccessToken(DbDataReader reader)
        {
            DateTimeOffset? expiredMoment = null;
            if (!reader.IsDBNull(4))
            {
                //the moment is stored in utc (see AddUserAccessToken).
                expiredMoment = new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(4), DateTimeKind.Utc));
            }
            AccessTokenPermissions permissions = new AccessTokenPermissions(reader.GetBoolean(5), reader.GetBoolean(6));
            return new UserAccessToken(reader.GetString(0), reader.GetString(1), DBUtilities.GetNullableValue<string>(reader, 2), reader.GetString(3), expiredMoment, permissions);
        }

        /// <inheritdoc />
        public string? GetThemeOfUser(string userId)
        {
            return this.RunTransaction(nameof(GetThemeOfUser), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptGetThemeOfUser();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                using DbDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    return reader.GetString(0);
                }
                else
                {
                    return null;
                }
            })[0];
        }

        /// <inheritdoc />
        public void SetThemeOfUser(string userId, string theme)
        {
            this.RunTransaction(nameof(SetThemeOfUser), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptSetThemeOfUser();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Theme", theme));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public void RemoveThemeOfUser(string userId)
        {
            this.RunTransaction(nameof(RemoveThemeOfUser), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptRemoveThemeOfUser();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public TimeFormat? GetTimeFormatOfUser(string userId)
        {
            string? timeFormat = this.GetNameOfTimeFormatOfUser(userId);
            if (timeFormat == null)
            {
                return null;
            }
            return Enum.Parse<TimeFormat>(timeFormat);
        }

        private string? GetNameOfTimeFormatOfUser(string userId)
        {
            return this.RunTransaction(nameof(GetNameOfTimeFormatOfUser), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptGetTimeFormatOfUser();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                using DbDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    return reader.GetString(0);
                }
                else
                {
                    return null;
                }
            })[0];
        }

        /// <inheritdoc />
        public void SetTimeFormatOfUser(string userId, TimeFormat timeFormat)
        {
            this.RunTransaction(nameof(SetTimeFormatOfUser), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptSetTimeFormatOfUser();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("TimeFormat", timeFormat.ToString()));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public void RemoveTimeFormatOfUser(string userId)
        {
            this.RunTransaction(nameof(RemoveTimeFormatOfUser), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptRemoveTimeFormatOfUser();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public string? GetCultureOfUser(string userId)
        {
            return this.RunTransaction(nameof(GetCultureOfUser), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptGetCultureOfUser();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                using DbDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    return reader.GetString(0);
                }
                else
                {
                    return null;
                }
            })[0];
        }

        /// <inheritdoc />
        public void SetCultureOfUser(string userId, string culture)
        {
            this.RunTransaction(nameof(SetCultureOfUser), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptSetCultureOfUser();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Culture", culture));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public void RemoveCultureOfUser(string userId)
        {
            this.RunTransaction(nameof(RemoveCultureOfUser), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptRemoveCultureOfUser();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public string? GetDefaultContainerOfUser(string userId)
        {
            return this.RunTransaction(nameof(GetDefaultContainerOfUser), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptGetDefaultContainerOfUser();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                using DbDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    return reader.GetString(0);
                }
                else
                {
                    return null;
                }
            })[0];
        }

        /// <inheritdoc />
        public void SetDefaultContainerOfUser(string userId, string containerId)
        {
            this.RunTransaction(nameof(SetDefaultContainerOfUser), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptSetDefaultContainerOfUser();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("ContainerId", containerId));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public ProfilePicture? GetProfilePictureOfUser(string userId)
        {
            return this.RunTransaction<ProfilePicture>(nameof(GetProfilePictureOfUser), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptGetProfilePictureOfUser();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                using DbDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    //the moment is stored as utc (see ToDateTime).
                    DateTimeOffset lastRetrievalMoment = new DateTimeOffset(DateTime.SpecifyKind(reader.GetDateTime(2), DateTimeKind.Utc));
                    return new ProfilePicture(userId, DBUtilities.GetNullableValue<string>(reader, 0), DBUtilities.GetNullableValue<string>(reader, 1), lastRetrievalMoment);
                }
                else
                {
                    return null;
                }
            })[0];
        }

        /// <inheritdoc />
        public void SetProfilePictureOfUser(ProfilePicture profilePicture)
        {
            this.RunTransaction(nameof(SetProfilePictureOfUser), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptSetProfilePictureOfUser();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", profilePicture.UserId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("PictureAsBase64", profilePicture.PictureAsBase64, typeof(string)));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("MimeType", profilePicture.MimeType, typeof(string)));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("LastRetrievalMoment", this.ToDateTime(profilePicture.LastRetrievalMoment), typeof(DateTime)));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public void RemoveDefaultContainerOfUser(string userId)
        {
            this.RunTransaction(nameof(RemoveDefaultContainerOfUser), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptRemoveDefaultContainerOfUser();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public void AddDocumentVersion(DocumentVersionEntry versionEntry)
        {
            this.RunTransaction(nameof(AddDocumentVersion), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptAddDocumentVersion();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("DocumentId", versionEntry.DocumentId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("ContentId", versionEntry.ContentId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Version", versionEntry.Version));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Timestamp", GUtilities.GetValue(this.ToDateTime(versionEntry.Timestamp)), typeof(DateTime)));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public IReadOnlyList<DocumentVersionEntry> GetVersionsOfDocument(string documentId)
        {
            return GUtilities.GetValue(this.RunTransaction(nameof(GetVersionsOfDocument), true, (command) =>
            {
                List<DocumentVersionEntry> result = new List<DocumentVersionEntry>();
                command.CommandText = this._SQLProvider.GetScriptGetVersionsOfDocument();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("DocumentId", documentId));
                using (DbDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        result.Add(new DocumentVersionEntry(reader.GetString(0), reader.GetString(1), reader.GetInt32(2), this.ToDateTimeOffset(reader.GetDateTime(3))));
                    }
                    reader.Close();
                }
                return (IReadOnlyList<DocumentVersionEntry>)result;
            })[0]);
        }

        /// <inheritdoc />
        public DocumentVersionEntry? GetVersionByContentId(string contentId)
        {
            return this.RunTransaction(nameof(GetVersionByContentId), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptGetVersionByContentId();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("ContentId", contentId));
                using DbDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    return new DocumentVersionEntry(reader.GetString(0), reader.GetString(1), reader.GetInt32(2), this.ToDateTimeOffset(reader.GetDateTime(3)));
                }
                else
                {
                    return null;
                }
            })[0];
        }

        /// <inheritdoc />
        public void SetIsLatestVersion(string contentId, bool isLatestVersion)
        {
            this.RunTransaction(nameof(SetIsLatestVersion), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptSetIsLatestVersion();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", contentId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("IsLatestVersion", isLatestVersion));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public IEnumerable<string> GetIdsOfDocumentsWhichMustBeHardDeletedNow()
        {
            return this.RunTransaction(nameof(GetIdsOfDocumentsWhichMustBeHardDeletedNow), true, (command) =>
            {
                List<string> result = new List<string>();
                command.CommandText = this._SQLProvider.GetScriptGetIdsOfDocumentsWhichMustBeHardDeletedNow();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Now", this.ToDateTime(this._TimeService.GetCurrentLocalTimeAsDateTimeOffset()), typeof(DateTime)));
                using DbDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(reader.GetString(0));
                }
                reader.Close();
                return result;
            })[0]!;
        }

        /// <inheritdoc />
        public void Dispose()
        {
            //TODO
        }

        /// <inheritdoc />
        public void SetLogConnectionAttemptErrors(bool enabled)
        {
            this._Database.SetLogConnectionAttemptErrors(enabled);
        }

        /// <inheritdoc />
        public void Initialize()
        {
            lock (_Lock)
            {
                try
                {
                    this.InitializationState = new Initializing();
                    this._Database.GetGenericDatabaseInteractor().DoAllMigrations(this._Database.GetAllMigrations(), this._TimeService);
                    this.InitializationState = new Initialized();
                }
                catch (Exception ex)
                {
                    this.InitializationState = new InitializationFailed();
                    this._Log.Log("Initialization failed", ex);
                }
            }
        }

        /// <inheritdoc />
        public void Reset()
        {
            this.RunTransaction(nameof(Reset), false, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptResetDatabase();
                cmd.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public void SetNameOfPersonOfUser(string userId, string? givenName, string? familyName)
        {
            this.RunTransaction(nameof(SetNameOfPersonOfUser), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptSetNameOfPersonOfUser();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", userId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("GivenName", givenName, typeof(string)));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("FamilyName", familyName, typeof(string)));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public Model.BusinessTypes.User? GetUserByExternalLogin(string providerId, string subject)
        {
            User? result = this.RunTransaction(nameof(GetUserByExternalLogin), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptGetUserByExternalLogin();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("ExternalLoginProvider", providerId));
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("ExternalLoginSubject", subject));
                using DbDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    User user = new User();
                    user.Id = reader.GetString(0);
                    user.Name = reader.GetString(1);
                    user.PasswordHash = DBUtilities.GetNullableValue<string>(reader, 2);
                    user.EMailAddress = DBUtilities.GetNullableValue<string>(reader, 3);
                    user.UserIsActivated = reader.GetBoolean(4);
                    user.UserIsLocked = reader.GetBoolean(5);
                    user.RegistrationMoment = reader.GetDateTime(6);
                    user.ExternalLoginProvider = DBUtilities.GetNullableValue<string>(reader, 9);
                    user.ExternalLoginSubject = DBUtilities.GetNullableValue<string>(reader, 10);
                    user.GivenName = DBUtilities.GetNullableValue<string>(reader, 11);
                    user.FamilyName = DBUtilities.GetNullableValue<string>(reader, 12);
                    return user;
                }
                return null;
            })[0];
            if (result != null)
            {
                this.EnrichWithRoles(result);
                this.EnrichWithAccessToken(result);
                this.EnrichWithTOTPToken(result);
            }
            return result;
        }

        /// <inheritdoc />
        public bool UserWithExternalLoginExists(string providerId, string subject)
        {
            return this.GetUserByExternalLogin(providerId, subject) != null;
        }

        /// <inheritdoc />
        public void WaitUntilAvailable(TimeSpan timeSpan)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc />
        public void AddAccessToken(AccessToken newAccessToken)
        {
            this.RunTransaction(nameof(AddAccessToken), true, (cmd) =>
            {
                cmd.CommandText = this._SQLProvider.GetScriptAddAccessToken();
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Value", newAccessToken.Value));
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("ExpiredMoment", newAccessToken.ExpiredMoment));
                cmd.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("UserId", newAccessToken.OwnerUserId));
                using DbDataReader reader = cmd.ExecuteReader();
                return reader.HasRows;
            });
        }

        /// <inheritdoc />
        public void CreateMetadataFieldDefinition(MetadataFieldDefinition definition)
        {
            this.RunTransaction(nameof(CreateMetadataFieldDefinition), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptCreateMetadataFieldDefinition();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", definition.Id));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("StorageLocationId", definition.StorageLocationId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Name", definition.Name));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Type", definition.Type.ToString()));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public void UpdateMetadataFieldDefinition(MetadataFieldDefinition definition)
        {
            this.RunTransaction(nameof(UpdateMetadataFieldDefinition), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptUpdateMetadataFieldDefinition();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", definition.Id));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Name", definition.Name));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public void DeleteMetadataFieldDefinition(string fieldDefinitionId)
        {
            this.RunTransaction(nameof(DeleteMetadataFieldDefinition), true, (command) =>
            {
                //remove all document-values stored for the field first ...
                command.CommandText = this._SQLProvider.GetScriptDeleteMetadataValuesOfField();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("MetadataFieldDefinitionId", fieldDefinitionId));
                command.ExecuteNonQuery();
            }, (command) =>
            {
                //... then remove the definition itself.
                command.CommandText = this._SQLProvider.GetScriptDeleteMetadataFieldDefinition();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", fieldDefinitionId));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public MetadataFieldDefinition GetMetadataFieldDefinition(string fieldDefinitionId)
        {
            return GUtilities.GetValue(this.RunTransaction(nameof(GetMetadataFieldDefinition), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptGetMetadataFieldDefinition();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Id", fieldDefinitionId));
                using DbDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    return new MetadataFieldDefinition(fieldDefinitionId, reader.GetString(0), reader.GetString(1), ParseMetadataFieldType(reader.GetString(2)));
                }
                else
                {
                    throw new KeyNotFoundException($"No metadata-field-definition found with id '{fieldDefinitionId}'.");
                }
            })[0]);
        }

        /// <inheritdoc />
        public IEnumerable<MetadataFieldDefinition> GetMetadataFieldDefinitionsOfStorageLocation(string storageLocationId)
        {
            return this.RunTransaction(nameof(GetMetadataFieldDefinitionsOfStorageLocation), true, (command) =>
            {
                List<MetadataFieldDefinition> result = new List<MetadataFieldDefinition>();
                command.CommandText = this._SQLProvider.GetScriptGetMetadataFieldDefinitionsOfStorageLocation();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("StorageLocationId", storageLocationId));
                using DbDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new MetadataFieldDefinition(reader.GetString(0), storageLocationId, reader.GetString(1), ParseMetadataFieldType(reader.GetString(2))));
                }
                reader.Close();
                return (IEnumerable<MetadataFieldDefinition>)result;
            })[0]!;
        }

        /// <inheritdoc />
        public void SetDocumentMetadataValue(string documentId, string fieldDefinitionId, string value)
        {
            this.RunTransaction(nameof(SetDocumentMetadataValue), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptSetDocumentMetadataValue();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("DocumentId", documentId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("MetadataFieldDefinitionId", fieldDefinitionId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("Value", value));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public void RemoveDocumentMetadataValue(string documentId, string fieldDefinitionId)
        {
            this.RunTransaction(nameof(RemoveDocumentMetadataValue), true, (command) =>
            {
                command.CommandText = this._SQLProvider.GetScriptRemoveDocumentMetadataValue();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("DocumentId", documentId));
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("MetadataFieldDefinitionId", fieldDefinitionId));
                command.ExecuteNonQuery();
            });
        }

        /// <inheritdoc />
        public IDictionary<string, string> GetMetadataValuesOfDocument(string documentId)
        {
            return this.RunTransaction(nameof(GetMetadataValuesOfDocument), true, (command) =>
            {
                Dictionary<string, string> result = new Dictionary<string, string>();
                command.CommandText = this._SQLProvider.GetScriptGetMetadataValuesOfDocument();
                command.Parameters.Add(this._Database.GetGenericDatabaseInteractor().GetParameter("DocumentId", documentId));
                using DbDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result[reader.GetString(0)] = reader.GetString(1);
                }
                reader.Close();
                return (IDictionary<string, string>)result;
            })[0]!;
        }

        private static MetadataFieldType ParseMetadataFieldType(string value)
        {
            return (MetadataFieldType)Enum.Parse(typeof(MetadataFieldType), value);
        }
    }
}
