namespace OpenDMSBackend.Core.Model.BusinessTypes
{
    /// <summary>A picture as it was delivered by a profile-picture-provider.</summary>
    public class RetrievedPicture
    {
        /// <summary>The raw content of the picture.</summary>
        public byte[] Content { get; }

        /// <summary>The MIME-type of the picture.</summary>
        public string MimeType { get; }

        /// <summary>Initializes a new instance of <see cref="RetrievedPicture"/>.</summary>
        /// <param name="content">The raw content of the picture.</param>
        /// <param name="mimeType">The MIME-type of the picture.</param>
        public RetrievedPicture(byte[] content, string mimeType)
        {
            this.Content = content;
            this.MimeType = mimeType;
        }
    }
}
