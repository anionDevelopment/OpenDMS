insert into UserSettingsDefaultContainer(`UserId`, `ContainerId`)
	values(@UserId, @ContainerId)
	on duplicate key update `ContainerId`=@ContainerId;
