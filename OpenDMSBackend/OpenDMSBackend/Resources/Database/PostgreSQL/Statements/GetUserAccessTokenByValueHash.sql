select "Id", "UserId", "Name", "ValueHash", "ExpiredMoment", "IsAllowedToModify", "IsAllowedToRetrieveSensitiveData"
	from "UserAccessTokens"
	where "ValueHash"=@ValueHash;
