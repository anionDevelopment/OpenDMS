select 1
	from "Folders"
	where "Id"=@Id and "IsSoftDeleted"=true
union
select 1
	from "StorageLocations"
	where "Id"=@Id and "IsSoftDeleted"=true;
