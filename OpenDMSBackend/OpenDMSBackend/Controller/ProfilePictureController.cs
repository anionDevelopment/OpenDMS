using GRYLibrary.Core.APIServer.MidT.Auth;
using GRYLibrary.Core.APIServer.Settings.Configuration;
using GRYLibrary.Core.APIServer.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OpenDMSBackend.Core.Constants;
using OpenDMSBackend.Core.Model.BusinessTypes;
using OpenDMSBackend.Core.Model.DTOs;
using OpenDMSBackend.Core.Services;
using IAuthenticationService = GRYLibrary.Core.APIServer.Services.Interfaces.IAuthenticationService;

namespace OpenDMSBackend.Core.Controller
{
    /// <summary>Delivers the profile-pictures of the users. A client gets a profile-picture only from here and never from the profile-picture-provider itself.</summary>
    [ApiController]
    [Route(ControllerRoute)]
    public class ProfilePictureController : ControllerBase
    {
        public const string ControllerRoute = $"{ServerConfiguration.APIRoutePrefix}/v{GeneralConstants.CodeUnitMajorVersion}/{nameof(ProfilePictureController)}";
        private readonly IProfilePictureService _ProfilePictureService;
        private readonly IAuthenticationService _AuthenticationService;

        /// <summary>Initializes a new instance of <see cref="ProfilePictureController"/>.</summary>
        /// <param name="profilePictureService">The service which provides the profile-pictures.</param>
        /// <param name="authenticationService">The authentication service, used to identify the requesting user.</param>
        public ProfilePictureController(IProfilePictureService profilePictureService, IAuthenticationService authenticationService)
        {
            this._ProfilePictureService = profilePictureService;
            this._AuthenticationService = authenticationService;
        }

        /// <summary>Returns the profile-picture of the given user.</summary>
        /// <param name="userId">The id of the user whose profile-picture is requested.</param>
        /// <returns>A <see cref="ProfilePictureDTO"/>. It contains no picture if the retrieval of profile-pictures is disabled or no picture is available for the user.</returns>
        [Authenticate]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ProfilePictureDTO))]
        [Route(nameof(GetProfilePicture))]
        [ReadOnlyOperation]
        public IActionResult GetProfilePicture([FromQuery] string userId)
        {
            ProfilePicture? profilePicture = this._ProfilePictureService.GetProfilePictureOfUser(userId);
            return this.Ok(new ProfilePictureDTO(profilePicture?.PictureAsBase64, profilePicture?.MimeType));
        }

        /// <summary>Returns whether the profile-pictures of the users are retrieved from Gravatar. Requires administrator privileges.</summary>
        /// <returns><see langword="true"/> if the retrieval from Gravatar is enabled.</returns>
        [Authenticate]
        [Authorize(CodeUnitSpecificConstants.RolenameAdmins)]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(bool))]
        [Route(nameof(GetProfilePicturesFromGravatarAreEnabled))]
        [ReadOnlyOperation]
        public IActionResult GetProfilePicturesFromGravatarAreEnabled()
        {
            return this.Ok(this._ProfilePictureService.GetProfilePicturesFromGravatarAreEnabled());
        }

        /// <summary>Enables or disables that the profile-pictures of the users are retrieved from Gravatar. Requires administrator privileges.</summary>
        /// <param name="enabled">Whether the profile-pictures should be retrieved from Gravatar.</param>
        /// <returns>200 if the setting was stored.</returns>
        [Authenticate]
        [Authorize(CodeUnitSpecificConstants.RolenameAdmins)]
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route(nameof(SetProfilePicturesFromGravatarAreEnabled))]
        public IActionResult SetProfilePicturesFromGravatarAreEnabled([FromHeader] bool enabled)
        {
            this._ProfilePictureService.SetProfilePicturesFromGravatarAreEnabled(Tools.GetUser(this.User, this._AuthenticationService).Id, enabled);
            return this.Ok();
        }
    }
}
