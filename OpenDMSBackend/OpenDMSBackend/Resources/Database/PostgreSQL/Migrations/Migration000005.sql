-- The given name and the family name of the person a user belongs to. They are only known for a user of an external login-provider and are updated on every login of that user.
ALTER TABLE "Users" ADD COLUMN IF NOT EXISTS "GivenName" varchar(255) null;
ALTER TABLE "Users" ADD COLUMN IF NOT EXISTS "FamilyName" varchar(255) null;
