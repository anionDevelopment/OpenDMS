-- returns the amounts of the objects which currently exist. a document is counted by its latest version, so that the older versions of a version-chain are not counted as additional documents. a hard-deletion takes precedence over a soft-deletion.
SELECT
    (SELECT COUNT(*) FROM `Documents` WHERE `IsLatestVersion`=true AND `IsHardDeleted`=false AND `IsSoftDeleted`=false) AS `AmountOfNotDeletedDocuments`,
    (SELECT COUNT(*) FROM `Documents` WHERE `IsLatestVersion`=true AND `IsHardDeleted`=false AND `IsSoftDeleted`=true) AS `AmountOfSoftDeletedDocuments`,
    (SELECT COUNT(*) FROM `Documents` WHERE `IsLatestVersion`=true AND `IsHardDeleted`=true) AS `AmountOfHardDeletedDocuments`,
    (SELECT COUNT(*) FROM `Documents` WHERE `IsLatestVersion`=true AND `IsHardDeleted`=false AND `IsSoftDeleted`=false AND `OCRContent`='') AS `AmountOfDocumentsWithoutExtractedText`,
    (SELECT COUNT(*) FROM `StorageLocations`) AS `AmountOfStorageLocations`,
    (SELECT COUNT(*) FROM `Folders`) AS `AmountOfFolders`,
    (SELECT COUNT(*) FROM `Tags`) AS `AmountOfTags`,
    (SELECT COUNT(*) FROM `MetadataFieldDefinitions`) AS `AmountOfMetadataFieldDefinitions`;
