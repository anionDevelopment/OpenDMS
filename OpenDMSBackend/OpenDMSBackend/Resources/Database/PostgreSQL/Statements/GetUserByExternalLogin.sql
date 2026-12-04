
select "Id", "Name", "PasswordHash", "EMailAddress", "UserIsActivated", "UserIsLocked", "RegistrationMoment", "TOTPActivated", "TOTPSecretKey", "ExternalLoginProvider", "ExternalLoginSubject", "GivenName", "FamilyName"
    from "Users"
    where "ExternalLoginProvider"=@ExternalLoginProvider and "ExternalLoginSubject"=@ExternalLoginSubject;
