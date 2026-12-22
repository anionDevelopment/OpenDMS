namespace OpenDMSBackend.Core.Model.DTOs
{
    /// <summary>Data transfer object for the preferences which a user chose for themselves. Every preference is optional: <see langword="null"/> states that the user did not choose a value.</summary>
    public class UserPreferencesDTO
    {
        /// <summary>The format in which timestamps are shown: "Iso8601", "American" or "European", or <see langword="null"/> if the user did not choose one.</summary>
        public string? TimeFormat { get; set; }

        /// <summary>The id of the container (a storage-location or a folder) which is the default-target for new documents, or <see langword="null"/> if the user has none.</summary>
        public string? DefaultContainerId { get; set; }

        /// <summary>The culture-identifier (for example "en" or "de-AT") of the language of the user-interface, or <see langword="null"/> if the user did not choose one.</summary>
        public string? Culture { get; set; }

        /// <summary>Initializes a new instance of <see cref="UserPreferencesDTO"/>.</summary>
        /// <param name="timeFormat">The format in which timestamps are shown: "Iso8601", "American" or "European", or <see langword="null"/> if the user did not choose one.</param>
        /// <param name="defaultContainerId">The id of the default-container for new documents, or <see langword="null"/> if the user has none.</param>
        /// <param name="culture">The culture-identifier of the language of the user-interface, or <see langword="null"/> if the user did not choose one.</param>
        public UserPreferencesDTO(string? timeFormat, string? defaultContainerId, string? culture)
        {
            this.TimeFormat = timeFormat;
            this.DefaultContainerId = defaultContainerId;
            this.Culture = culture;
        }
    }
}
