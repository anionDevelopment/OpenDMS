insert into UserSettingsTimeFormat(`UserId`, `TimeFormat`)
	values(@UserId, @TimeFormat)
	on duplicate key update `TimeFormat`=@TimeFormat;
