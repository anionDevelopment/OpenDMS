namespace OpenDMSBackend.Core.Model.BusinessTypes
{
    /// <summary>The result of generating a <see cref="UserAccessToken"/>: the stored token and its value, which is not stored and therefore only available directly after the generation.</summary>
    public class GeneratedUserAccessToken
    {
        /// <summary>The stored token.</summary>
        public UserAccessToken Token { get; }

        /// <summary>The value of the token which a client has to send. It begins with <see cref="Constants.CodeUnitSpecificConstants.UserAccessTokenPrefix"/> followed by "_".</summary>
        public string Value { get; }

        /// <summary>Initializes a new instance of <see cref="GeneratedUserAccessToken"/>.</summary>
        /// <param name="token">The stored token.</param>
        /// <param name="value">The value of the token.</param>
        public GeneratedUserAccessToken(UserAccessToken token, string value)
        {
            this.Token = token;
            this.Value = value;
        }
    }
}
