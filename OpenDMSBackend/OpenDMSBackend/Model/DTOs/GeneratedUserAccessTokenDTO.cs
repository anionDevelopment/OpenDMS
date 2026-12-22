namespace OpenDMSBackend.Core.Model.DTOs
{
    /// <summary>Data transfer object for a newly generated access-token. It is the only response which contains the value of a token.</summary>
    public class GeneratedUserAccessTokenDTO
    {
        /// <summary>The generated token.</summary>
        public UserAccessTokenDTO Token { get; set; }

        /// <summary>The value of the token, which a client sends in the header "X-AccessToken". It is not stored, so it can not be retrieved again.</summary>
        public string Value { get; set; }

        /// <summary>Initializes a new instance of <see cref="GeneratedUserAccessTokenDTO"/>.</summary>
        /// <param name="token">The generated token.</param>
        /// <param name="value">The value of the token.</param>
        public GeneratedUserAccessTokenDTO(UserAccessTokenDTO token, string value)
        {
            this.Token = token;
            this.Value = value;
        }
    }
}
