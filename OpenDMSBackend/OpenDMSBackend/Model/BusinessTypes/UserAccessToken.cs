using GRYLibrary.Core.APIServer.Utilities;
using System;

namespace OpenDMSBackend.Core.Model.BusinessTypes
{
    /// <summary>
    /// An access-token which a user generated. A client which sends its value can do what the user can do within the permissions of the token (see <see cref="Permissions"/>), except the actions of the user-controller.
    /// Only the hash of the value is stored (see <see cref="ValueHash"/>), the value itself is known only to the user.
    /// </summary>
    public class UserAccessToken
    {
        /// <summary>The id of the token, which identifies it towards the user (for example to delete it).</summary>
        public string Id { get; }

        /// <summary>The id of the user the token belongs to.</summary>
        public string UserId { get; }

        /// <summary>The name which the user gave the token, or <see langword="null"/> if the token has no name.</summary>
        public string? Name { get; }

        /// <summary>The hex-encoded sha256-hash of the value of the token.</summary>
        public string ValueHash { get; }

        /// <summary>The moment from which on the token is rejected, or <see langword="null"/> if it never expires.</summary>
        public DateTimeOffset? ExpiredMoment { get; }

        /// <summary>The permissions of the token. They are chosen when the token is generated and can not be changed afterwards.</summary>
        public AccessTokenPermissions Permissions { get; }

        /// <summary>Initializes a new instance of <see cref="UserAccessToken"/>.</summary>
        /// <param name="id">The id of the token.</param>
        /// <param name="userId">The id of the user the token belongs to.</param>
        /// <param name="name">The name of the token, or <see langword="null"/>.</param>
        /// <param name="valueHash">The hex-encoded sha256-hash of the value of the token.</param>
        /// <param name="expiredMoment">The moment from which on the token is rejected, or <see langword="null"/> if it never expires.</param>
        /// <param name="permissions">The permissions of the token.</param>
        public UserAccessToken(string id, string userId, string? name, string valueHash, DateTimeOffset? expiredMoment, AccessTokenPermissions permissions)
        {
            this.Id = id;
            this.UserId = userId;
            this.Name = name;
            this.ValueHash = valueHash;
            this.ExpiredMoment = expiredMoment;
            this.Permissions = permissions;
        }

        /// <summary>Returns whether the token is expired at the given moment.</summary>
        /// <param name="moment">The moment to check.</param>
        /// <returns><see langword="true"/> if the token has an expiration-moment which is not after <paramref name="moment"/>.</returns>
        public bool IsExpiredAt(DateTimeOffset moment)
        {
            return this.ExpiredMoment.HasValue && this.ExpiredMoment.Value <= moment;
        }
    }
}
