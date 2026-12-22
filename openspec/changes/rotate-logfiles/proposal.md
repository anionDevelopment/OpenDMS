# Proposal

## Why

The backend writes its logfiles (Server.log, Requests.log, ManagementService.log and MetricsService.log, Audit.log) without any limit: nothing rotates them and nothing removes old content. The logs are going to be shipped to a central log-server (Graylog, by Filebeat), so the local logfiles only have to be kept for a short time, and the rotation must not lose a log-entry for the log-shipper.

## What Changes

- Every logfile-target of every log-configuration of the backend gets a rotation-interval of one day and a retention-period of 7 days for its rotated logfiles (rotation and retention are provided by GRYLibrary v2.1.17).
- The logfile-target of the audit-log gets the same rotation-interval but a retention-period of 3650 days (10 years), because the audit-log has to stay traceable for a long time.
- New installations get these values with the initial configuration.
- Existing installations get these values by the configuration-file-migration `Migration000001`, because the properties do not exist in their configuration-file and the default-values of GRYLibrary mean "no rotation" and "never remove".
- GRYLibrary is updated to v2.1.17.

## Capabilities

### New Capabilities

- `logfile-rotation`: rotation and retention of the logfiles of the backend.

### Modified Capabilities
<!-- none -->

## Impact

- Code: `OpenDMSBackend/OpenDMSBackend/Program.cs`, `Constants/CodeUnitSpecificConstants.cs`, `Resources/ConfigurationFileMigrations/Migration000001.xslt`, `OpenDMSBackend.csproj`.
- Tests: `OpenDMSBackend/OpenDMSBackendTests/Testcases/Configuration/ConfigurationFileMigrationTests.cs`.
- Dependency: requires GRYLibrary v2.1.17, which is not released yet. The codeunit can not be built before that release.
- Operation: a log-shipper has to include the rotated logfiles (`<name>.archive.*.log`) in its file-pattern.
