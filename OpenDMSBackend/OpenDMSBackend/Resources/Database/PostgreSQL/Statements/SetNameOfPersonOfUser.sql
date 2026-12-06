
update "Users"
	set "GivenName"=@GivenName, "FamilyName"=@FamilyName
	where "Id"=@UserId;
