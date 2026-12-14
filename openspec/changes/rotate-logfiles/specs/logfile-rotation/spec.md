# Spec Delta

## ADDED Requirements

### Requirement: The logfiles of the backend are rotated daily and removed after their retention-period

The initial configuration of the backend SHALL give every logfile-target of every log-configuration a rotation-interval of one day and a retention-period of 7 days for its rotated logfiles, except the logfile-target of the audit-log, which SHALL get a retention-period of 3650 days.

#### Scenario: New installation

- **WHEN** the backend creates its configuration-file
- **THEN** every logfile-target except the one of the audit-log has a rotation-interval of one day and a retention-period of 7 days

#### Scenario: Audit-log of a new installation

- **WHEN** the backend creates its configuration-file
- **THEN** the logfile-target of the audit-log has a rotation-interval of one day and a retention-period of 3650 days

### Requirement: Existing installations get the rotation by a configuration-file-migration

The backend SHALL provide a configuration-file-migration which adds the rotation-interval and the retention-period to every logfile-target of an existing configuration-file which does not have them yet. The migration SHALL NOT change a rotation-interval or a retention-period which already exists, and applying it again SHALL NOT change the configuration-file.

#### Scenario: Existing installation

- **WHEN** the configuration-file-migrations are applied to a configuration-file whose logfile-targets have neither a rotation-interval nor a retention-period
- **THEN** every logfile-target except the one of the audit-log has a rotation-interval of one day and a retention-period of 7 days

#### Scenario: Audit-log of an existing installation

- **WHEN** the configuration-file-migrations are applied to a configuration-file whose logfile-target of the audit-log has neither a rotation-interval nor a retention-period
- **THEN** this logfile-target has a rotation-interval of one day and a retention-period of 3650 days

#### Scenario: Existing values are kept

- **WHEN** the configuration-file-migrations are applied to a configuration-file with a logfile-target which already has a rotation-interval and a retention-period
- **THEN** these values are unchanged

#### Scenario: The migration is idempotent

- **WHEN** the configuration-file-migrations are applied to a configuration-file which was already migrated
- **THEN** the configuration-file is unchanged
