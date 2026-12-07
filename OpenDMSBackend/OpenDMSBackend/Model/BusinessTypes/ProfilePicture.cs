using System;

namespace OpenDMSBackend.Core.Model.BusinessTypes
{
    /// <summary>The profile-picture of a user as it is stored after it was retrieved from the profile-picture-provider.</summary>
    public class ProfilePicture
    {
        /// <summary>The id of the user the picture belongs to.</summary>
        public string UserId { get; }

        /// <summary>The base64-encoded picture, or <see langword="null"/> if the provider had no picture for the user at <see cref="LastRetrievalMoment"/>.</summary>
        public string? PictureAsBase64 { get; }

        /// <summary>The MIME-type of the picture, or <see langword="null"/> if there is no picture.</summary>
        public string? MimeType { get; }

        /// <summary>The moment at which the provider was asked for the picture the last time.</summary>
        public DateTimeOffset LastRetrievalMoment { get; }

        /// <summary>Initializes a new instance of <see cref="ProfilePicture"/>.</summary>
        /// <param name="userId">The id of the user the picture belongs to.</param>
        /// <param name="pictureAsBase64">The base64-encoded picture, or <see langword="null"/> if the provider had no picture for the user.</param>
        /// <param name="mimeType">The MIME-type of the picture, or <see langword="null"/> if there is no picture.</param>
        /// <param name="lastRetrievalMoment">The moment at which the provider was asked for the picture.</param>
        public ProfilePicture(string userId, string? pictureAsBase64, string? mimeType, DateTimeOffset lastRetrievalMoment)
        {
            this.UserId = userId;
            this.PictureAsBase64 = pictureAsBase64;
            this.MimeType = mimeType;
            this.LastRetrievalMoment = lastRetrievalMoment;
        }
    }
}
