using GRYLibrary.Core.APIServer.CommonAuthenticationTypes;
using GRYLibrary.Core.APIServer.CommonDBTypes;
using GRYLibrary.Core.APIServer.MidT.Auth;
using GRYLibrary.Core.APIServer.Services.Interfaces;
using GRYLibrary.Core.APIServer.Services.Logger;
using GRYLibrary.Core.APIServer.Settings.Configuration;
using GRYLibrary.Core.APIServer.Utilities;
using GRYLibrary.Core.Logging.GeneralPurposeLogger;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OpenDMSBackend.Core.Constants;
using OpenDMSBackend.Core.Middleware;
using OpenDMSBackend.Core.Misc;
using OpenDMSBackend.Core.Model.DTOs;
using OpenDMSBackend.Core.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using IAuthenticationService = GRYLibrary.Core.APIServer.Services.Interfaces.IAuthenticationService;

namespace OpenDMSBackend.Core.Controller
{
    /// <remarks>
    /// The actions of this controller can not be used with an access-token which a user generated (see <see cref="NotAccessibleWithUserAccessTokenAttribute"/>), but only with the access-token of a login.
    /// </remarks>
    [ApiController]
    [Route(ControllerRoute)]
    [NotAccessibleWithUserAccessToken]
    public class UserController : ControllerBase
    {
        public const string ControllerRoute = $"{ServerConfiguration.APIRoutePrefix}/v{GeneralConstants.CodeUnitMajorVersion}/{nameof(UserController)}";
        private readonly IGeneralLogger _Logger;
        private readonly IPersistence _Persistence;
        private readonly IAuthenticationService _AuthenticationService;
        private readonly ITimeService _TimeService;
        private readonly IBusinessLogicService _BusinessLogicService;
        /// <summary>Initializes a new instance of <see cref="UserController"/>.</summary>
        /// <param name="logger">The logger for diagnostic output.</param>
        /// <param name="persistence">The persistence service.</param>
        /// <param name="authenticationService">The authentication service for user operations.</param>
        /// <param name="timeService">The time service.</param>
        /// <param name="businessLogicService">The business logic service.</param>
        public UserController(IServerLog logger, IPersistence persistence, IAuthenticationService authenticationService, ITimeService timeService,IBusinessLogicService businessLogicService)
        {
            this._Logger = logger.Logger;
            this._Persistence = persistence;
            this._AuthenticationService = authenticationService;
            this._TimeService = timeService;
                this._BusinessLogicService = businessLogicService;
        }

        /// <summary>Authenticates a user with the given credentials and returns an access token on success.</summary>
        /// <param name="user">The username.</param>
        /// <param name="password">The plain-text password.</param>
        /// <returns>An <see cref="AccessToken"/> on success, or 401 if credentials are invalid.</returns>
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(AccessToken))]
        [Route(nameof(Login))]
        [PreventRequestBodyLog]
        [PreventResponseBodyLog]
        public IActionResult Login([FromHeader] string user, [FromHeader] string password)
        {
            return this.Ok(this._AuthenticationService.Login(user, password, (IPAddress?)this.HttpContext.Items["ClientIPAddress"]));
        }

        /// <summary>Registers a new user account. Requires administrator privileges.</summary>
        /// <param name="user">The username for the new account.</param>
        /// <param name="password">The plain-text password for the new account.</param>
        /// <returns>200 OK on success.</returns>
        [Authenticate]
        [Authorize(CodeUnitSpecificConstants.RolenameAdmins)]
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(void))]
        [Route(nameof(Register))]
        public IActionResult Register([FromHeader] string user, [FromHeader] string password)
        {
            this._BusinessLogicService.Register(user,password);
            return this.Ok();
        }

        /// <summary>Invalidates the current session's access token, logging the user out.</summary>
        /// <returns>200 OK on success, or 401 if no active token is present.</returns>
        [Authenticate]
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(void))]
        [Route(nameof(Logout))]
        public IActionResult Logout()
        {
            if ((!this.HttpContext.Items.ContainsKey(AuthenticationMiddleware.CurrentlyUsedAccessTokenInformationName)) ||
                (this.HttpContext.Items[AuthenticationMiddleware.CurrentlyUsedAccessTokenInformationName] == null))
            {
                return this.StatusCode(StatusCodes.Status401Unauthorized);
            }
            string currentlyUsedAccessToken = (string)this.HttpContext.Items[AuthenticationMiddleware.CurrentlyUsedAccessTokenInformationName]!;
            this._AuthenticationService.Logout(currentlyUsedAccessToken);
            return this.Ok();
        }

        /// <summary>Checks whether the given access token is currently valid.</summary>
        /// <param name="accessToken">The access token to validate.</param>
        /// <returns><see langword="true"/> if the token is valid; otherwise <see langword="false"/>.</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(bool))]
        [Route(nameof(TokenIsValid))]
        public IActionResult TokenIsValid([FromHeader] string accessToken)
        {
            return this.Ok(this._AuthenticationService.AccessTokenIsValid(accessToken));
        }

        /// <summary>Returns the roles assigned to the currently authenticated user.</summary>
        /// <returns>An array of role names.</returns>
        [Authenticate]
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(string[]))]
        [Route(nameof(GetRoles))]
        public IActionResult GetRoles()
        {
            return this.Ok(this.GetUser().Roles);
        }

        /// <summary>Returns profile information for the currently authenticated user.</summary>
        /// <returns>A <see cref="UserInformationDTO"/> containing the user's id, name, and admin flag.</returns>
        [Authenticate]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserInformationDTO))]
        [Route(nameof(GetUserInformation))]
        public IActionResult GetUserInformation()
        {
            return this.Ok(Utilities.GetUserInformation(this._BusinessLogicService.GetUser(this.GetUser().Id)));
        }

        /// <summary>Returns the color-scheme which the currently authenticated user chose.</summary>
        /// <returns>An <see cref="OptionalStringValueDTO"/> containing "system", "light" or "dark", or no value if the user did not choose a color-scheme; which color-scheme applies then is decided by the client.</returns>
        [Authenticate]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OptionalStringValueDTO))]
        [Route(nameof(GetTheme))]
        public IActionResult GetTheme()
        {
            return this.Ok(new OptionalStringValueDTO(this._BusinessLogicService.GetThemeOfUser(this.GetUser().Id)));
        }

        /// <summary>Sets the color-scheme of the currently authenticated user, so that the choice is available again on another device and after a new login.</summary>
        /// <param name="theme">The color-scheme to store: "system", "light" or "dark". Without a value the color-scheme of the user is removed, so that the user has not chosen one anymore.</param>
        /// <returns>200 if the color-scheme was stored or removed.</returns>
        [Authenticate]
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route(nameof(SetTheme))]
        public IActionResult SetTheme([FromBody] OptionalStringValueDTO theme)
        {
            this._BusinessLogicService.SetThemeOfUser(this.GetUser().Id, theme.Value);
            return this.Ok();
        }

        /// <summary>Returns whether somebody without an account is allowed to register one. Requires administrator privileges.</summary>
        /// <returns><see langword="true"/> if self-registration is enabled.</returns>
        [Authenticate]
        [Authorize(CodeUnitSpecificConstants.RolenameAdmins)]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(bool))]
        [Route(nameof(GetSelfRegistrationIsEnabled))]
        public IActionResult GetSelfRegistrationIsEnabled()
        {
            return this.Ok(this._BusinessLogicService.GetSelfRegistrationIsEnabled());
        }

        /// <summary>Enables or disables that somebody without an account is allowed to register one. Requires administrator privileges.</summary>
        /// <param name="enabled">Whether self-registration should be enabled.</param>
        /// <returns>200 if the setting was stored.</returns>
        [Authenticate]
        [Authorize(CodeUnitSpecificConstants.RolenameAdmins)]
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route(nameof(SetSelfRegistrationIsEnabled))]
        public IActionResult SetSelfRegistrationIsEnabled([FromHeader] bool enabled)
        {
            this._BusinessLogicService.SetSelfRegistrationIsEnabled(this.GetUser().Id, enabled);
            return this.Ok();
        }

        /// <summary>Returns the figures which the dashboard shows to the currently authenticated user about what they can access.</summary>
        /// <returns>A <see cref="UserStatisticsDTO"/> with the amount of documents and of storage-locations the user is allowed to view and the amount of storage-locations the user is an owner of.</returns>
        [Authenticate]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserStatisticsDTO))]
        [Route(nameof(GetUserStatistics))]
        public IActionResult GetUserStatistics()
        {
            return this.Ok(this._BusinessLogicService.GetStatisticsOfUser(this.GetUser().Id));
        }

        /// <summary>Returns the preferences which the currently authenticated user chose for themselves.</summary>
        /// <returns>A <see cref="UserPreferencesDTO"/>. A preference which the user did not choose is <see langword="null"/>; which value applies then is decided by the client.</returns>
        [Authenticate]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserPreferencesDTO))]
        [Route(nameof(GetUserPreferences))]
        public IActionResult GetUserPreferences()
        {
            string userId = this.GetUser().Id;
            return this.Ok(new UserPreferencesDTO(this._BusinessLogicService.GetTimeFormatOfUser(userId)?.ToString(), this._BusinessLogicService.GetDefaultContainerOfUser(userId), this._BusinessLogicService.GetCultureOfUser(userId)));
        }

        /// <summary>Sets the preferences of the currently authenticated user.</summary>
        /// <param name="preferences">The preferences to store. The time-format is "Iso8601", "American" or "European". The default-container is the id of a storage-location or folder which the user is allowed to change. The culture is a culture-identifier like "en" or "de-AT". A preference which is <see langword="null"/> is removed, so that the user has not chosen a value for it anymore.</param>
        /// <returns>200 if the preferences were stored.</returns>
        [Authenticate]
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route(nameof(SetUserPreferences))]
        public IActionResult SetUserPreferences([FromBody] UserPreferencesDTO preferences)
        {
            string userId = this.GetUser().Id;
            this._BusinessLogicService.SetPreferencesOfUser(userId, preferences.TimeFormat, preferences.DefaultContainerId, preferences.Culture);
            return this.Ok();
        }

        /// <summary>Returns all users together with the roles assigned to them. Requires administrator privileges.</summary>
        /// <returns>An array of <see cref="UserOverviewDTO"/>.</returns>
        [Authenticate]
        [Authorize(CodeUnitSpecificConstants.RolenameAdmins)]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserOverviewDTO[]))]
        [Route(nameof(GetAllUsers))]
        public IActionResult GetAllUsers()
        {
            return this.Ok(this._BusinessLogicService.GetAllUsersWithRoles(this.GetUser().Id));
        }

        /// <summary>Returns the names of all roles that can be assigned to a user. Requires administrator privileges.</summary>
        /// <returns>An array of role names.</returns>
        [Authenticate]
        [Authorize(CodeUnitSpecificConstants.RolenameAdmins)]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(string[]))]
        [Route(nameof(GetAllRoles))]
        public IActionResult GetAllRoles()
        {
            return this.Ok(this._BusinessLogicService.GetAllRoleNames(this.GetUser().Id));
        }

        /// <summary>Sets the complete set of roles of the given user (roles not contained are removed, missing ones are added). Requires administrator privileges.</summary>
        /// <param name="userId">The id of the user whose roles should be set.</param>
        /// <param name="roleNames">The names of the roles the user should have afterwards.</param>
        /// <returns>200 OK on success.</returns>
        [Authenticate]
        [Authorize(CodeUnitSpecificConstants.RolenameAdmins)]
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(void))]
        [Route(nameof(SetRolesOfUser))]
        public IActionResult SetRolesOfUser([FromHeader] string userId, [FromBody] string[] roleNames)
        {
            this._BusinessLogicService.SetRolesOfUser(this.GetUser().Id, userId, roleNames.ToHashSet());
            return this.Ok();
        }

        /// <summary>
        /// Generates a new access-token for the currently authenticated user. A client can send its value instead of the access-token of a login and can then do
        /// everything the user can do, except the actions of this controller.
        /// </summary>
        /// <param name="request">The optional name and the optional expiration-moment of the token.</param>
        /// <returns>200 OK with the token and its value. The value is not stored, so this is the only time it is available.</returns>
        [Authenticate]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(GeneratedUserAccessTokenDTO))]
        [Route(nameof(GenerateAccessToken))]
        [PreventResponseBodyLog]
        public IActionResult GenerateAccessToken([FromBody] GenerateUserAccessTokenDTO request)
        {
            Model.BusinessTypes.GeneratedUserAccessToken generated = this._BusinessLogicService.GenerateUserAccessToken(this.GetUser().Id, request.Name, request.ExpiredMoment, new AccessTokenPermissions(request.IsAllowedToModify, request.IsAllowedToRetrieveSensitiveData));
            return this.Ok(new GeneratedUserAccessTokenDTO(UserAccessTokenDTO.From(generated.Token), generated.Value));
        }

        /// <summary>
        /// Returns the access-tokens which the currently authenticated user generated, including the expired ones. The values of the tokens are not returned.
        /// </summary>
        /// <returns>200 OK with the tokens, ordered by their id.</returns>
        [Authenticate]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserAccessTokenDTO[]))]
        [Route(nameof(GetAccessTokens))]
        public IActionResult GetAccessTokens()
        {
            IList<Model.BusinessTypes.UserAccessToken> tokens = this._BusinessLogicService.GetUserAccessTokensOfUser(this.GetUser().Id);
            return this.Ok(tokens.Select(UserAccessTokenDTO.From).ToArray());
        }

        /// <summary>
        /// Deletes an access-token of the currently authenticated user. A client which uses it is rejected from then on.
        /// </summary>
        /// <param name="accessTokenId">The id of the token.</param>
        /// <returns>200 OK if the token was deleted; 404 Not Found if the user has no token with this id.</returns>
        [Authenticate]
        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(void))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(void))]
        [Route(nameof(DeleteAccessToken) + "/{accessTokenId}")]
        public IActionResult DeleteAccessToken([FromRoute] string accessTokenId)
        {
            try
            {
                this._BusinessLogicService.DeleteUserAccessToken(this.GetUser().Id, accessTokenId);
                return this.Ok();
            }
            catch (KeyNotFoundException)
            {
                return this.NotFound();
            }
        }

        private User GetUser()
        {
            return Tools.GetUser(this.User, this._AuthenticationService);
        }
    }
}
