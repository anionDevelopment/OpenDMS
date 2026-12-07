namespace OpenDMSBackend.Core.Model.DTOs
{
    /// <summary>Data transfer object for the profile-picture of a user.</summary>
    public class ProfilePictureDTO
    {
        /// <summary>The base64-encoded picture, or <see langword="null"/> if no picture is available for the user.</summary>
        public string? PictureAsBase64 { get; set; }

        /// <summary>The MIME-type of the picture, or <see langword="null"/> if no picture is available for the user.</summary>
        public string? MimeType { get; set; }

        /// <summary>Initializes a new instance of <see cref="ProfilePictureDTO"/>.</summary>
        /// <param name="pictureAsBase64">The base64-encoded picture, or <see langword="null"/> if no picture is available.</param>
        /// <param name="mimeType">The MIME-type of the picture, or <see langword="null"/> if no picture is available.</param>
        public ProfilePictureDTO(string? pictureAsBase64, string? mimeType)
        {
            this.PictureAsBase64 = pictureAsBase64;
            this.MimeType = mimeType;
        }
    }
}
