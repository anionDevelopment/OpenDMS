insert into UserSettingsTheme(`UserId`, `Theme`)
	values(@UserId, @Theme)
	on duplicate key update `Theme`=@Theme;
