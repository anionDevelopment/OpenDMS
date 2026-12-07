using OpenDMSBackend.Core.Model.BusinessTypes;
using System;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;

namespace OpenDMSBackend.Core.Services
{
    /// <summary>Retrieves profile-pictures from the public Gravatar-service (https://gravatar.com).</summary>
    public sealed class GravatarClient : IGravatarClient
    {
        private const string AvatarAddress = "https://www.gravatar.com/avatar/";
        private const int SizeInPixels = 256;
        private static readonly HttpClient _HttpClient = new HttpClient() { Timeout = TimeSpan.FromSeconds(10) };

        /// <inheritdoc />
        public RetrievedPicture? GetProfilePicture(string emailAddress)
        {
            //"d=404" makes Gravatar answer with 404 instead of a generated default-picture when it has no picture for the address.
            string address = $"{AvatarAddress}{GetHash(emailAddress)}?s={SizeInPixels}&d=404";
            using HttpResponseMessage response = _HttpClient.GetAsync(address).GetAwaiter().GetResult();
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }
            response.EnsureSuccessStatusCode();
            byte[] content = response.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult();
            string? mimeType = response.Content.Headers.ContentType?.MediaType;
            if (mimeType == null || !mimeType.StartsWith("image/", StringComparison.Ordinal))
            {
                throw new HttpRequestException($"Gravatar answered with the unexpected content-type '{mimeType}'.");
            }
            return new RetrievedPicture(content, mimeType);
        }

        /// <summary>Returns the identifier under which Gravatar knows an email-address: the SHA-256-hash of the trimmed address in lowercase.</summary>
        /// <param name="emailAddress">The email-address.</param>
        /// <returns>The hash as lowercase hex-string.</returns>
        public static string GetHash(string emailAddress)
        {
            byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(emailAddress.Trim().ToLowerInvariant()));
            return Convert.ToHexString(hash).ToLowerInvariant();
        }
    }
}
