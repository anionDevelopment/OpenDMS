insert into "UserSettingsCulture"("UserId", "Culture")
	values(@UserId, @Culture)
	on conflict("UserId") do update set "Culture"=@Culture;