# Tasks

## 1. Rotation of the logfiles

- [x] 1.1 Update GRYLibrary to v2.1.17 in `OpenDMSBackend.csproj` and `OpenDMSBackendTests.csproj`.
- [x] 1.2 Add the rotation-interval and the retention-periods to `CodeUnitSpecificConstants` and set them for every log-configuration of the initial configuration in `Program.cs`.
- [x] 1.3 Add the configuration-file-migration `Migration000001.xslt`, embed it and register the custom configuration-file-migrations in `Program.cs`.

## 2. Verification

- [x] 2.1 Add `ConfigurationFileMigrationTests`.
- [x] 2.2 Apply the migration to a sample-configuration-file and check the result and the idempotency. (Verified outside of the build with `XslCompiledTransform`.)
- [x] 2.3 Update `packages.lock.json` of both projects (requires the released GRYLibrary v2.1.17).
- [x] 2.4 Run the build-pipeline of the repository (requires the released GRYLibrary v2.1.17).

## Workflow follow-up

- Archive this change after review.
- Add the logfiles of the backend to the log-shipper (Filebeat) including the rotated logfiles.
