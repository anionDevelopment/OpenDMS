insert into "UserSettingsTimeFormat"("UserId", "TimeFormat")
	values(@UserId, @TimeFormat)
	on conflict("UserId") do update set "TimeFormat"=@TimeFormat;
