insert into UserSettingsCulture(`UserId`, `Culture`)
	values(@UserId, @Culture)
	on duplicate key update `Culture`=@Culture;