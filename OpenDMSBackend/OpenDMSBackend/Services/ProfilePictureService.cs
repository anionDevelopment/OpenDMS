using GRYLibrary.Core.APIServer.Services.Interfaces;
using GRYLibrary.Core.APIServer.Services.Logger;
using GRYLibrary.Core.Exceptions;
using GRYLibrary.Core.Logging.GeneralPurposeLogger;
using OpenDMSBackend.Core.Constants;
using OpenDMSBackend.Core.Model.BusinessTypes;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace OpenDMSBackend.Core.Services
{
    /// <summary>
    /// Provides the profile-pictures of the users. A picture always comes out of the database: the backend retrieves it from Gravatar when
    /// none is stored yet and again when the stored one is older than <see cref="RefreshInterval"/>, so that a changed picture arrives too.
    /// </summary>
    public class ProfilePictureService : IProfilePictureService
    {
        /// <summary>The age after which a stored picture (or the stored information that there is none) is retrieved again.</summary>
        public static readonly TimeSpan RefreshInterval = TimeSpan.FromDays(1);
        private static readonly object _LockObject = new object();
        private readonly IPersistence _Persistence;
        private readonly IBusinessLogicService _BusinessLogicService;
        private readonly IGravatarClient _GravatarClient;
        private readonly ITimeService _TimeService;
        private readonly IGeneralLogger _Logger;
        private readonly IAuditLog _AuditLog;

        /// <summary>Initializes a new instance of <see cref="ProfilePictureService"/>.</summary>
        /// <param name="persistence">The persistence which stores the pictures and the setting.</param>
        /// <param name="businessLogicService">The business-logic, used to look up users and their roles.</param>
        /// <param name="gravatarClient">The client which retrieves pictures from Gravatar.</param>
        /// <param name="timeService">Service used to retrieve the current time.</param>
        /// <param name="logger">Logger used for diagnostic output.</param>
        /// <param name="auditLog">The audit-log, which records a change of the setting.</param>
        public ProfilePictureService(IPersistence persistence, IBusinessLogicService businessLogicService, IGravatarClient gravatarClient, ITimeService timeService, IServerLog logger, IAuditLog auditLog)
        {
            this._Persistence = persistence;
            this._BusinessLogicService = businessLogicService;
            this._GravatarClient = gravatarClient;
            this._TimeService = timeService;
            this._Logger = logger.Logger;
            this._AuditLog = auditLog;
        }

        /// <inheritdoc />
        public bool GetProfilePicturesFromGravatarAreEnabled()
        {
            string? value = this._Persistence.GetSetting(CodeUnitSpecificConstants.SettingKeyProfilePicturesFromGravatarAreEnabled);
            return value != null && bool.Parse(value);
        }

        /// <inheritdoc />
        public void SetProfilePicturesFromGravatarAreEnabled(string requesterUserId, bool enabled)
        {
            if (!this._BusinessLogicService.UserIsAdministrator(requesterUserId))
            {
                throw new NotAuthorizedException("Only administrators are allowed to change general settings.");
            }
            this._Persistence.SetSetting(CodeUnitSpecificConstants.SettingKeyProfilePicturesFromGravatarAreEnabled, enabled.ToString());
            this._AuditLog.Logger.Log($"Setting '{CodeUnitSpecificConstants.SettingKeyProfilePicturesFromGravatarAreEnabled}' set to '{enabled}' by user '{requesterUserId}'.", Microsoft.Extensions.Logging.LogLevel.Information);
        }

        /// <inheritdoc />
        public ProfilePicture? GetProfilePictureOfUser(string userId)
        {
            if (!this.GetProfilePicturesFromGravatarAreEnabled())
            {
                return null;
            }
            lock (_LockObject)
            {
                ProfilePicture? storedPicture = this._Persistence.GetProfilePictureOfUser(userId);
                if (storedPicture == null || this._TimeService.GetCurrentLocalTimeAsDateTimeOffset() - storedPicture.LastRetrievalMoment >= RefreshInterval)
                {
                    storedPicture = this.RetrieveAndStorePicture(userId, storedPicture);
                }
                if (storedPicture == null || storedPicture.PictureAsBase64 == null)
                {
                    return null;
                }
                return storedPicture;
            }
        }

        /// <summary>Asks Gravatar for the picture of the user and stores the answer. If Gravatar can not be reached, the entry which is stored already stays as it is.</summary>
        /// <param name="userId">The id of the user whose picture is retrieved.</param>
        /// <param name="storedPicture">The entry which is stored for the user at the moment, if there is one.</param>
        /// <returns>The entry which is stored for the user afterwards, if there is one.</returns>
        private ProfilePicture? RetrieveAndStorePicture(string userId, ProfilePicture? storedPicture)
        {
            string? emailAddress = this._BusinessLogicService.GetUser(userId).EMailAddress;
            RetrievedPicture? pictureOfGravatar;
            if (string.IsNullOrWhiteSpace(emailAddress))
            {
                //Gravatar identifies a person by the email-address, so there is nothing to ask for without one.
                pictureOfGravatar = null;
            }
            else
            {
                try
                {
                    pictureOfGravatar = this._GravatarClient.GetProfilePicture(emailAddress);
                }
                catch (Exception exception) when (exception is HttpRequestException || exception is TaskCanceledException)
                {
                    this._Logger.Log($"The profile-picture of user '{userId}' could not be retrieved from Gravatar: {exception.Message}", Microsoft.Extensions.Logging.LogLevel.Warning);
                    return storedPicture;
                }
            }
            DateTimeOffset now = this._TimeService.GetCurrentLocalTimeAsDateTimeOffset();
            ProfilePicture retrievedPicture = pictureOfGravatar == null
                ? new ProfilePicture(userId, null, null, now)
                : new ProfilePicture(userId, Convert.ToBase64String(pictureOfGravatar.Content), pictureOfGravatar.MimeType, now);
            this._Persistence.SetProfilePictureOfUser(retrievedPicture);
            return retrievedPicture;
        }
    }
}
