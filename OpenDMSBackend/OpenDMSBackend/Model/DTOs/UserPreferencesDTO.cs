namespace OpenDMSBackend.Core.Model.DTOs
{
    /// <summary>Data transfer object for the preferences which a user chose for themselves.</summary>
    public class UserPreferencesDTO
    {
        /// <summary>The format in which timestamps are shown: "Iso8601", "American" or "European".</summary>
        public string TimeFormat { get; set; }

        /// <summary>The id of the container (a storage-location or a folder) which is the default-target for new documents, or <see langword="null"/> if the user has none.</summary>
        public string? DefaultContainerId { get; set; }

        /// <summary>Initializes a new instance of <see cref="UserPreferencesDTO"/>.</summary>
        /// <param name="timeFormat">The format in which timestamps are shown: "Iso8601", "American" or "European".</param>
        /// <param name="defaultContainerId">The id of the default-container for new documents, or <see langword="null"/> if the user has none.</param>
        public UserPreferencesDTO(string timeFormat, string? defaultContainerId)
        {
            this.TimeFormat = timeFormat;
            this.DefaultContainerId = defaultContainerId;
        }
    }
}
