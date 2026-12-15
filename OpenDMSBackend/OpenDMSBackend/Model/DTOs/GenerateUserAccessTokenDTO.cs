using System;

namespace OpenDMSBackend.Core.Model.DTOs
{
    /// <summary>Data transfer object for the request to generate an access-token.</summary>
    public class GenerateUserAccessTokenDTO
    {
        /// <summary>The optional name of the token.</summary>
        public string? Name { get; set; }

        /// <summary>The optional moment from which on the token is rejected. It must be in the future.</summary>
        public DateTimeOffset? ExpiredMoment { get; set; }

        /// <summary>Whether the access-token can be used for operations which modify data. It can not be changed after the token was generated.</summary>
        public bool IsAllowedToModify { get; set; }

        /// <summary>Whether the access-token can be used for operations which return sensitive data. It can not be changed after the token was generated.</summary>
        public bool IsAllowedToRetrieveSensitiveData { get; set; }

        /// <summary>Initializes a new instance of <see cref="GenerateUserAccessTokenDTO"/>.</summary>
        /// <param name="name">The optional name of the token.</param>
        /// <param name="expiredMoment">The optional moment from which on the token is rejected.</param>
        /// <param name="isAllowedToModify">Whether the token can be used for operations which modify data.</param>
        /// <param name="isAllowedToRetrieveSensitiveData">Whether the token can be used for operations which return sensitive data.</param>
        public GenerateUserAccessTokenDTO(string? name, DateTimeOffset? expiredMoment, bool isAllowedToModify, bool isAllowedToRetrieveSensitiveData)
        {
            this.Name = name;
            this.ExpiredMoment = expiredMoment;
            this.IsAllowedToModify = isAllowedToModify;
            this.IsAllowedToRetrieveSensitiveData = isAllowedToRetrieveSensitiveData;
        }
    }
}
