using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace OpenDMSBackend.Core.Constants
{
    public partial class CodeUnitSpecificConstants
    {
        /// <summary>
        /// The prefix of the resource-names of the embedded configuration-file-migrations of this codeunit.
        /// </summary>
        internal const string ConfigurationFileMigrationsResourceNamePrefix = "OpenDMSBackend.ConfigurationFileMigrations.";

        /// <summary>The prefix of the value of every access-token which a user generates (see <see cref="Model.BusinessTypes.UserAccessToken"/>). It lets a client and the authentication recognize such a token.</summary>
        public const string UserAccessTokenPrefix = "opendms";

        /// <summary>The amount of random hex-characters of the value of an access-token which a user generates (256 bit).</summary>
        public const int UserAccessTokenAmountOfRandomCharacters = 64;

        /// <summary>The maximal length of the name of an access-token which a user generates (the length of the column in the database).</summary>
        public const int UserAccessTokenMaximalNameLength = 255;

        /// <summary>The maximal size of a binary result (for example a file) which a tool of the MCP-server returns (10 MiB). A result is transferred as base64 into the context of an AI, so a larger one would only exhaust it.</summary>
        public const int MCPMaximalSizeOfBinaryToolResultInBytes = 10 * 1024 * 1024;

        /// <summary>The scheme of the uri which identifies a binary result of a tool of the MCP-server.</summary>
        public const string MCPResourceScheme = "opendms";

        /// <summary>
        /// The rotation-interval of the logfiles: every day (in UTC) gets its own logfile.
        /// </summary>
        internal static readonly TimeSpan RotationIntervalOfLogFiles = TimeSpan.FromDays(1);

        /// <summary>
        /// The amount of days a rotated logfile is kept.
        /// </summary>
        internal const uint RetentionOfRotatedLogFilesInDays = 7;

        /// <summary>
        /// The amount of days a rotated logfile of the audit-log is kept (10 years), because the audit-log has to stay traceable for a long time.
        /// </summary>
        internal const uint RetentionOfRotatedAuditLogFilesInDays = 3650;

        internal const string UsernameAdmin = "admin";
        internal const string RolenameUsers = "Users";
        internal const string RolenameAdmins = "Administrators";
        internal const string ActionAccessLoginArea = "AccessLoginArea";

        /// <summary>Key of the setting which controls whether an AI-summary is generated automatically whenever a document is added or changed.</summary>
        internal const string SettingKeyAutoGenerateAISummary = "AutoGenerateAISummary";

        /// <summary>Key of the setting which controls whether somebody without an account is allowed to register one.</summary>
        internal const string SettingKeySelfRegistrationIsEnabled = "SelfRegistrationIsEnabled";

        /// <summary>Key of the setting which controls whether the profile-pictures of the users are retrieved from Gravatar.</summary>
        internal const string SettingKeyProfilePicturesFromGravatarAreEnabled = "ProfilePicturesFromGravatarAreEnabled";

        /// <summary>The color-scheme which follows the setting of the operating-system of the user.</summary>
        internal const string ThemeSystem = "system";

        /// <summary>The color-scheme which is always light, regardless of the setting of the operating-system.</summary>
        internal const string ThemeLight = "light";

        /// <summary>The color-scheme which is always dark, regardless of the setting of the operating-system.</summary>
        internal const string ThemeDark = "dark";

        /// <summary>All values which are accepted as color-scheme of a user.</summary>
        internal static readonly ISet<string> Themes = new HashSet<string>() { ThemeSystem, ThemeLight, ThemeDark };

        /// <summary>Matches a culture-identifier: a language of two or three letters, optionally followed by further parts like a script or a region, for example "en", "de-AT" or "zh-Hans-CN".</summary>
        [GeneratedRegex(@"\A[A-Za-z]{2,3}(-[A-Za-z0-9]{2,8}){0,3}\z")]
        public static partial Regex CultureIdentifierRegex();

        //the names of the business-metrics follow the naming-conventions of prometheus: snake-case, the unit as suffix and "_total" as suffix of a counter.
        internal const string BusinessMetricsPrefix = $"{GeneralConstants.CodeUnitName}_business_";
        internal const string MetricsNameAmountOfNotDeletedDocuments = $"{BusinessMetricsPrefix}documents_not_deleted";
        internal const string MetricsNameAmountOfSoftDeletedDocuments = $"{BusinessMetricsPrefix}documents_soft_deleted";
        internal const string MetricsNameAmountOfHardDeletedDocuments = $"{BusinessMetricsPrefix}documents_hard_deleted";
        internal const string MetricsNameAmountOfDocumentsWithoutExtractedText = $"{BusinessMetricsPrefix}documents_without_extracted_text";
        internal const string MetricsNameAmountOfDocumentsWithoutTags = $"{BusinessMetricsPrefix}documents_without_tags";
        internal const string MetricsNameAmountOfDocumentsWithoutMetadataValues = $"{BusinessMetricsPrefix}documents_without_metadata_values";
        internal const string MetricsNameAmountOfStorageLocations = $"{BusinessMetricsPrefix}storage_locations";
        internal const string MetricsNameAmountOfFolders = $"{BusinessMetricsPrefix}folders";
        internal const string MetricsNameAmountOfTags = $"{BusinessMetricsPrefix}tags";
        internal const string MetricsNameAmountOfMetadataFieldDefinitions = $"{BusinessMetricsPrefix}metadata_field_definitions";
        internal const string MetricsNameUsedStorage = $"{BusinessMetricsPrefix}used_storage_bytes";
        internal const string MetricsNameUsedStorageByStorageLocation = $"{BusinessMetricsPrefix}used_storage_by_storage_location_bytes";
        internal const string MetricsNameUsedStorageOfOlderVersions = $"{BusinessMetricsPrefix}used_storage_of_older_versions_bytes";
        internal const string MetricsNameSearchDuration = $"{BusinessMetricsPrefix}search_duration_seconds";
        internal const string MetricsNameSearchesWithoutResults = $"{BusinessMetricsPrefix}searches_without_results_total";
        internal const string MetricsNameOCRRequestsInProgress = $"{BusinessMetricsPrefix}ocr_requests_in_progress";
        internal const string MetricsNameOCRDuration = $"{BusinessMetricsPrefix}ocr_duration_seconds";
        internal const string MetricsNameOCRFailures = $"{BusinessMetricsPrefix}ocr_failures_total";
        internal const string MetricsLabelStorageLocationId = "storage_location_id";

        /// <summary>The interval in which the expensive metrics (storage and data-quality) are calculated. The cheap metrics are calculated in every iteration of the metrics-service.</summary>
        internal static readonly TimeSpan IntervalOfExpensiveMetricsCalculation = TimeSpan.FromMinutes(5);

        /// <summary>A username has to begin and to end with a printable character, which means neither with a whitespace nor with a control- or format-character. The characters in between are not restricted.</summary>
        [GeneratedRegex(@"\A[^\s\p{Cc}\p{Cf}]([\s\S]*[^\s\p{Cc}\p{Cf}])?\z")]
        public static partial Regex UserNameRegex();
    }
}
