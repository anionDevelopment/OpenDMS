using OpenDMSBackend.Core.Model.BusinessTypes;

namespace OpenDMSBackend.Core.Services
{
    /// <summary>Provides the profile-pictures of the users.</summary>
    public interface IProfilePictureService
    {
        /// <summary>Returns whether the profile-pictures of the users are retrieved from Gravatar.</summary>
        /// <returns><see langword="true"/> if an administrator enabled it. It is disabled until an administrator enables it.</returns>
        public bool GetProfilePicturesFromGravatarAreEnabled();

        /// <summary>Enables or disables that the profile-pictures of the users are retrieved from Gravatar. Only administrators are allowed to change this.</summary>
        /// <param name="requesterUserId">The id of the user requesting the operation.</param>
        /// <param name="enabled">Whether the profile-pictures should be retrieved from Gravatar.</param>
        public void SetProfilePicturesFromGravatarAreEnabled(string requesterUserId, bool enabled);

        /// <summary>Returns the profile-picture of the given user out of the database. If none is stored yet or the stored one is outdated, it is retrieved from Gravatar and stored first.</summary>
        /// <param name="userId">The id of the user whose picture is requested.</param>
        /// <returns>The stored picture, or <see langword="null"/> if the retrieval from Gravatar is disabled or no picture is available for the user.</returns>
        public ProfilePicture? GetProfilePictureOfUser(string userId);
    }
}
