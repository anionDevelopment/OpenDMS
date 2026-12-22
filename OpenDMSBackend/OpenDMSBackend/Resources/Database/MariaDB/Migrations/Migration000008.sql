-- The access-tokens which users generate for themselves (for example for a script or an app). With such a token a client can do what the user can do within the permissions of the token, except the actions of the user-controller.
-- They are not related to the access-tokens of the table `AccessToken`, which are the tokens of the sessions of a login.
-- Only the sha256-hash (hex-encoded) of the value of a token is stored, so the value can not be read from the database. The value itself is shown only once to the user when the token is generated.
-- A token without `ExpiredMoment` never expires. An expired token is rejected but kept until the user deletes it.
-- `IsAllowedToModify` and `IsAllowedToRetrieveSensitiveData` are the permissions of the token. They are chosen when the token is generated and are not changed afterwards.
CREATE TABLE `UserAccessTokens` (
    `Id` varchar(255) not null,
    `UserId` varchar(255) not null,
    `Name` varchar(255) null COLLATE utf8mb4_unicode_ci,
    `ValueHash` varchar(255) not null,
    `ExpiredMoment` datetime(6) null,
    `IsAllowedToModify` boolean not null,
    `IsAllowedToRetrieveSensitiveData` boolean not null,
    CONSTRAINT `PK_UserAccessTokens` PRIMARY KEY (`Id`),
    CONSTRAINT `FK_UserAccessTokens_UserId` FOREIGN KEY (`UserId`) REFERENCES `Users`(`Id`),
    CONSTRAINT `UQ_UserAccessTokens_ValueHash` UNIQUE (`ValueHash`)
) CHARACTER SET=utf8mb4;
