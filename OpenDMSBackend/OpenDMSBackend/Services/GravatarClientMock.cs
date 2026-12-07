using OpenDMSBackend.Core.Model.BusinessTypes;
using System;

namespace OpenDMSBackend.Core.Services
{
    /// <summary>A mock-implementation of <see cref="IGravatarClient"/> which delivers the same picture for every email-address without calling any external service. Used in development and in tests.</summary>
    public sealed class GravatarClientMock : IGravatarClient
    {
        /// <summary>A png which consists of one pixel.</summary>
        public const string PictureAsBase64 = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==";

        /// <inheritdoc />
        public RetrievedPicture? GetProfilePicture(string emailAddress)
        {
            return new RetrievedPicture(Convert.FromBase64String(PictureAsBase64), "image/png");
        }
    }
}
