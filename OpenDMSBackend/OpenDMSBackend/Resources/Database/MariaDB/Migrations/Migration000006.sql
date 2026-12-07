-- Every setting of a user gets a table of its own, so that the database itself can guarantee which values are valid. The names of these tables begin with "UserSettings".
-- The former generic key-value-store `UserSettings` only ever held the key "Theme", so it becomes the table for exactly that setting.
-- A row with another key or with a value which is not a color-scheme was never read as anything else than the default "system", so removing it changes nothing for the user.
RENAME TABLE `UserSettings` TO `UserSettingsTheme`;
DELETE FROM `UserSettingsTheme` WHERE `Key`<>'Theme' OR `Value` NOT IN ('system', 'light', 'dark');
ALTER TABLE `UserSettingsTheme` DROP PRIMARY KEY;
ALTER TABLE `UserSettingsTheme` DROP COLUMN `Key`;
ALTER TABLE `UserSettingsTheme` CHANGE COLUMN `Value` `Theme` varchar(255) not null COLLATE utf8mb4_unicode_ci;
ALTER TABLE `UserSettingsTheme` ADD CONSTRAINT `PK_UserSettingsTheme` PRIMARY KEY (`UserId`);
ALTER TABLE `UserSettingsTheme` ADD CONSTRAINT `CK_UserSettingsTheme_Theme` CHECK (`Theme` IN ('system', 'light', 'dark'));

-- The container (a storage-location or a folder) which a user chose as the default-target for new documents.
-- The entry is optional. The primary key guarantees that a user has at most one default-container.
-- `ContainerId` has no foreign key, because a container is either a row of `StorageLocations` or a row of `Folders`.
CREATE TABLE `UserSettingsDefaultContainer` (
    `UserId` varchar(255) not null,
    `ContainerId` varchar(255) not null,
    CONSTRAINT `PK_UserSettingsDefaultContainer` PRIMARY KEY (`UserId`),
    CONSTRAINT `FK_UserSettingsDefaultContainer_UserId` FOREIGN KEY (`UserId`) REFERENCES `Users`(`Id`)
) CHARACTER SET=utf8mb4;

-- The format in which a user wants timestamps to be shown. The entry is optional; a user without one gets "Iso8601".
CREATE TABLE `UserSettingsTimeFormat` (
    `UserId` varchar(255) not null,
    `TimeFormat` varchar(255) not null,
    CONSTRAINT `PK_UserSettingsTimeFormat` PRIMARY KEY (`UserId`),
    CONSTRAINT `FK_UserSettingsTimeFormat_UserId` FOREIGN KEY (`UserId`) REFERENCES `Users`(`Id`),
    CONSTRAINT `CK_UserSettingsTimeFormat_TimeFormat` CHECK (`TimeFormat` IN ('Iso8601', 'American', 'European'))
) CHARACTER SET=utf8mb4;

-- The profile-picture of a user as it was retrieved from the profile-picture-provider (Gravatar) by the backend. Clients only ever get it from here.
-- A row without a picture states that the provider had no picture for the user when it was asked at `LastRetrievalMoment`, so that it is not asked again on every request.
-- The picture is stored base64-encoded, which is the form in which it is delivered to the clients.
CREATE TABLE `UserProfilePictures` (
    `UserId` varchar(255) not null,
    `PictureAsBase64` longtext null,
    `MimeType` varchar(255) null,
    `LastRetrievalMoment` datetime(6) not null,
    CONSTRAINT `PK_UserProfilePictures` PRIMARY KEY (`UserId`),
    CONSTRAINT `FK_UserProfilePictures_UserId` FOREIGN KEY (`UserId`) REFERENCES `Users`(`Id`)
) CHARACTER SET=utf8mb4;
