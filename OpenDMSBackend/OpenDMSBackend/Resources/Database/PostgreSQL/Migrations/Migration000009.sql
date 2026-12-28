-- A soft-deleted folder or storage-location is only marked as deleted, like a soft-deleted document: it is not shown anymore, but its row and its content are kept.
-- The default marks the containers which exist already as not deleted, and it applies to every new container as well.
ALTER TABLE "Folders" ADD COLUMN "IsSoftDeleted" boolean not null default false;
ALTER TABLE "StorageLocations" ADD COLUMN "IsSoftDeleted" boolean not null default false;
