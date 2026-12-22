update "StorageLocations"
	set "IsSoftDeleted"=true
	where "Id"=@Id;
