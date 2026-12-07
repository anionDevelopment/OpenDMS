insert into "UserSettingsTheme"("UserId", "Theme")
	values(@UserId, @Theme)
	on conflict("UserId") do update set "Theme"=@Theme;
