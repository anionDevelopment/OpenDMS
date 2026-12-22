-- The culture (for example "en" or "de-AT") a user chose as the language of the user-interface. The entry is optional; a user without one did not choose a culture.
-- The set of cultures is not fixed, so the table accepts every culture-identifier; whether a value is a culture-identifier is checked before it is stored.
CREATE TABLE `UserSettingsCulture` (
    `UserId` varchar(255) not null,
    `Culture` varchar(255) not null,
    CONSTRAINT `PK_UserSettingsCulture` PRIMARY KEY (`UserId`),
    CONSTRAINT `FK_UserSettingsCulture_UserId` FOREIGN KEY (`UserId`) REFERENCES `Users`(`Id`)
) CHARACTER SET=utf8mb4;
