select "Id", "UserId", "Name", "ValueHash", "ExpiredMoment", "IsAllowedToModify", "IsAllowedToRetrieveSensitiveData"
	from "UserAccessTokens"
	where "UserId"=@UserId
	order by "Id";
