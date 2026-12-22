insert into "UserAccessTokens"("Id", "UserId", "Name", "ValueHash", "ExpiredMoment", "IsAllowedToModify", "IsAllowedToRetrieveSensitiveData")
	values(@Id, @UserId, @Name, @ValueHash, @ExpiredMoment, @IsAllowedToModify, @IsAllowedToRetrieveSensitiveData);
