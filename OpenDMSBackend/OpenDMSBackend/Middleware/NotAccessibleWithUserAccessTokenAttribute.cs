using System;

namespace OpenDMSBackend.Core.Middleware
{
    /// <summary>
    /// Marks a controller whose actions can not be used with an access-token which a user generated (see <see cref="Model.BusinessTypes.UserAccessToken"/>),
    /// but only with the access-token of a login. Such a request is treated as not authenticated (see <see cref="OpenDMSAuthenticationMiddleware"/>).
    /// </summary>
    /// <remarks>
    /// This protects the actions which must stay with the person themselves even if an access-token is leaked: logging in, generating, listing and deleting
    /// access-tokens and everything else which concerns the account of the user.
    /// </remarks>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public sealed class NotAccessibleWithUserAccessTokenAttribute : Attribute
    {
    }
}
