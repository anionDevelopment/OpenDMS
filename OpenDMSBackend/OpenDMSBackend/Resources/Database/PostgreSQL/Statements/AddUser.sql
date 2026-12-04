
insert
    into "Users"("Id", "Name", "PasswordHash", "EMailAddress", "UserIsActivated", "UserIsLocked", "RegistrationMoment", "TOTPActivated", "TOTPSecretKey", "ExternalLoginProvider", "ExternalLoginSubject", "GivenName", "FamilyName")
    values (@Id, @Name, @PasswordHash, @EMailAddress, @UserIsActivated, @UserIsLocked, @RegistrationMoment, @TOTPActivated, @TOTPSecretKey, @ExternalLoginProvider, @ExternalLoginSubject, @GivenName, @FamilyName);
