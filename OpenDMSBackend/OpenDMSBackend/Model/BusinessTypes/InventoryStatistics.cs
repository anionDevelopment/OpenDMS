namespace OpenDMSBackend.Core.Model.BusinessTypes
{
    /// <summary>
    /// A snapshot of the amounts of the objects which currently exist in the installation.
    /// A document is counted by its latest version, so that the older versions of a version-chain are not counted as additional documents.
    /// A hard-deletion takes precedence over a soft-deletion: a document which is soft-deleted and hard-deleted counts as hard-deleted only.
    /// </summary>
    public class InventoryStatistics
    {
        /// <summary>The amount of documents which are neither soft-deleted nor hard-deleted.</summary>
        public long AmountOfNotDeletedDocuments { get; set; }
        /// <summary>The amount of documents which are soft-deleted but not hard-deleted.</summary>
        public long AmountOfSoftDeletedDocuments { get; set; }
        /// <summary>The amount of documents which are hard-deleted.</summary>
        public long AmountOfHardDeletedDocuments { get; set; }
        /// <summary>The amount of not-deleted documents whose OCR-content is empty, which means that no text could be extracted from them.</summary>
        public long AmountOfDocumentsWithoutExtractedText { get; set; }
        /// <summary>The amount of storage-locations.</summary>
        public long AmountOfStorageLocations { get; set; }
        /// <summary>The amount of folders.</summary>
        public long AmountOfFolders { get; set; }
        /// <summary>The amount of tags (global tags and tags of users).</summary>
        public long AmountOfTags { get; set; }
        /// <summary>The amount of metadata-field-definitions of all storage-locations.</summary>
        public long AmountOfMetadataFieldDefinitions { get; set; }
    }
}
