namespace OpenDMSBackend.Core.Model.BusinessTypes
{
    /// <summary>
    /// The statistical information about one row of the <c>Documents</c>-table (one version of a document) which is required to calculate the storage- and data-quality-metrics.
    /// Only versions which are not hard-deleted are represented by an entry, because a hard-deleted version has no content anymore.
    /// </summary>
    public class DocumentStatisticsEntry
    {
        /// <summary>The id of the <c>Documents</c>-row (the version) this entry describes.</summary>
        public string ContentId { get; set; }
        /// <summary>The id of the storage-location the version is (transitively) contained in; null if the version is not contained in any storage-location.</summary>
        public string? StorageLocationId { get; set; }
        /// <summary>Whether this version is the latest version of its version-chain.</summary>
        public bool IsLatestVersion { get; set; }
        /// <summary>Whether this version is soft-deleted.</summary>
        public bool IsSoftDeleted { get; set; }
        /// <summary>Whether at least one tag is assigned to this version.</summary>
        public bool HasTags { get; set; }
        /// <summary>Whether this version holds a value for at least one metadata-field.</summary>
        public bool HasMetadataValues { get; set; }
        /// <summary>Whether the storage-location this version is contained in defines at least one metadata-field.</summary>
        public bool StorageLocationHasMetadataFieldDefinitions { get; set; }
        /// <summary>The size of the binary-content of this version in bytes.</summary>
        public long ContentSizeInBytes { get; set; }

        /// <summary>Initializes a new instance of <see cref="DocumentStatisticsEntry"/>.</summary>
        /// <param name="contentId">The id of the <c>Documents</c>-row.</param>
        /// <param name="storageLocationId">The id of the containing storage-location; null if there is none.</param>
        /// <param name="isLatestVersion">Whether this version is the latest version.</param>
        /// <param name="isSoftDeleted">Whether this version is soft-deleted.</param>
        /// <param name="hasTags">Whether at least one tag is assigned.</param>
        /// <param name="hasMetadataValues">Whether at least one metadata-value is set.</param>
        /// <param name="storageLocationHasMetadataFieldDefinitions">Whether the containing storage-location defines at least one metadata-field.</param>
        /// <param name="contentSizeInBytes">The size of the binary-content in bytes.</param>
        public DocumentStatisticsEntry(string contentId, string? storageLocationId, bool isLatestVersion, bool isSoftDeleted, bool hasTags, bool hasMetadataValues, bool storageLocationHasMetadataFieldDefinitions, long contentSizeInBytes)
        {
            this.ContentId = contentId;
            this.StorageLocationId = storageLocationId;
            this.IsLatestVersion = isLatestVersion;
            this.IsSoftDeleted = isSoftDeleted;
            this.HasTags = hasTags;
            this.HasMetadataValues = hasMetadataValues;
            this.StorageLocationHasMetadataFieldDefinitions = storageLocationHasMetadataFieldDefinitions;
            this.ContentSizeInBytes = contentSizeInBytes;
        }
    }
}
