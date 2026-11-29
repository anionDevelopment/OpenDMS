-- returns one row per version (row of `Documents`) which is not hard-deleted, together with the storage-location it is (transitively) contained in.
-- the containment-hierarchy is walked downwards, starting at every storage-location, so that the storage-location of every version is resolved in one statement.
WITH RECURSIVE hierarchy AS (
    SELECT sl.`Id` AS `StorageLocationId`, cc.`ContaineeId`
        FROM `StorageLocations` sl
        JOIN `Container_Containee` cc
            ON cc.`ContainerId` = sl.`Id`

    UNION ALL

    SELECT h.`StorageLocationId`, cc.`ContaineeId`
        FROM `Container_Containee` cc
        JOIN hierarchy h
            ON cc.`ContainerId` = h.`ContaineeId`
)
SELECT
    d.`Id`,
    h.`StorageLocationId`,
    d.`IsLatestVersion`,
    d.`IsSoftDeleted`,
    CASE WHEN EXISTS (SELECT 1 FROM `Document_Tag` dt WHERE dt.`DocumentId` = d.`Id`) THEN 1 ELSE 0 END AS `HasTags`,
    CASE WHEN EXISTS (SELECT 1 FROM `Document_MetadataValue` dm WHERE dm.`DocumentId` = d.`Id`) THEN 1 ELSE 0 END AS `HasMetadataValues`,
    CASE WHEN EXISTS (SELECT 1 FROM `MetadataFieldDefinitions` mf WHERE mf.`StorageLocationId` = h.`StorageLocationId`) THEN 1 ELSE 0 END AS `StorageLocationHasMetadataFieldDefinitions`
FROM `Documents` d
LEFT JOIN hierarchy h
    ON h.`ContaineeId` = d.`Id`
WHERE d.`IsHardDeleted`=false;
