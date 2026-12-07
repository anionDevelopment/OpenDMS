using OpenDMSBackend.Core.Model.BusinessTypes;

namespace OpenDMSBackend.Core.Services
{
    /// <summary>Client which retrieves the profile-picture of a person from Gravatar. Only the backend talks to Gravatar; a client of the backend never does.</summary>
    public interface IGravatarClient
    {
        /// <summary>Retrieves the picture which Gravatar holds for the given email-address.</summary>
        /// <param name="emailAddress">The email-address of the person. Only a hash of it is sent to Gravatar.</param>
        /// <returns>The picture, or <see langword="null"/> if Gravatar has no picture for the email-address.</returns>
        /// <exception cref="System.Net.Http.HttpRequestException">If Gravatar could not be reached or answered with an error.</exception>
        public RetrievedPicture? GetProfilePicture(string emailAddress);
    }
}
