using System.Collections.Generic;

namespace OpenDMSBackend.Core.Model.DTOs
{
    /// <summary>Represents a user together with the names of the roles currently assigned to it. Used for the administrative user-overview.</summary>
    public class UserOverviewDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        /// <summary>The given name of the person the user belongs to. Only available for a user of an external login-provider which reported one.</summary>
        public string? GivenName { get; set; }
        /// <summary>The family name of the person the user belongs to. Only available for a user of an external login-provider which reported one.</summary>
        public string? FamilyName { get; set; }
        public ISet<string> Roles { get; set; }

        public UserOverviewDTO(string id, string name, string? givenName, string? familyName, ISet<string> roles)
        {
            this.Id = id;
            this.Name = name;
            this.GivenName = givenName;
            this.FamilyName = familyName;
            this.Roles = roles;
        }
    }
}
