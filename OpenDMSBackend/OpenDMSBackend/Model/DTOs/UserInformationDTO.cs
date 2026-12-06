namespace OpenDMSBackend.Core.Model.DTOs
{
    public class UserInformationDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        /// <summary>The given name of the person the user belongs to. Only available for a user of an external login-provider which reported one.</summary>
        public string? GivenName { get; set; }
        /// <summary>The family name of the person the user belongs to. Only available for a user of an external login-provider which reported one.</summary>
        public string? FamilyName { get; set; }
        public bool IsAdmin { get; set; }

        public UserInformationDTO(string id, string name, string? givenName, string? familyName, bool isAdmin)
        {
            this.Id = id;
            this.Name = name;
            this.GivenName = givenName;
            this.FamilyName = familyName;
            this.IsAdmin = isAdmin;
        }
    }
}
