
select "Id", "Name", "PasswordHash", "EMailAddress", "UserIsActivated", "UserIsLocked", "RegistrationMoment", "TOTPActivated", "TOTPSecretKey", "ExternalLoginProvider", "ExternalLoginSubject", "GivenName", "FamilyName"
    from "Users"
    where "Name"=@Name;
