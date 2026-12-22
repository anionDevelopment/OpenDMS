# Logfiles and log-rotation

The backend of OpenDMS writes its logs as files into its log-folder. The files are rotated, and rotated files are removed
after a retention-period. This article explains what is written, how long it is kept and how the logs are meant to be
collected by a central log-system.

## The logfiles

| Logfile                                                                        | Content                                                                                              | Retention of rotated files |
| ------------------------------------------------------------------------------ | ---------------------------------------------------------------------------------------------------- | -------------------------- |
| `Server.log`, `Requests.log`, `ManagementService.log` and `MetricsService.log` | Technical logs: what the server and its background-services did, and every request (`Requests.log`). | 7 days                     |
| `Audit.log`                                                                    | The audit-log: who did what (for example the registration of a user).                                | 10 years (3650 days)       |

Each line of a logfile is one log-entry with its moment, its log-level and its source, for example:

```text
[2026-12-15T12:50:25+01:00] [Information] [Server] Service is initialized.
```

## How the rotation works

- A logfile is rotated once a day (the days are counted in UTC): the current file is renamed to
  `<name>.archive.<timestamp>.log`, and a new file with the original name is started. So the file with the original name
  always contains only the entries of the current day.
- A rotated file is removed when its last log-entry is older than the retention-period.
- The rotation is done by the backend itself. No external tool (like logrotate) is required, and none must be configured
  for these files in addition.

The technical logs are only kept for a short time, because they are large and only needed to analyze a current problem. The
audit-log is kept for a long time, because it has to stay traceable who did what, also years later, and it is small.

## Configuration

The interval and the retention are properties of every logfile-target in the configuration-file of the backend
(`Configuration.xml`, see [the installation-article](./Installation.md)): `RotationInterval` and
`RetentionOfRotatedLogFilesInDays`. An installation which was created before the rotation existed got these properties by
a configuration-file-migration.

## Collecting the logs centrally

The local logfiles are designed as a buffer and not as the place where logs are analyzed. The intended setup is that a
log-shipper (for example Filebeat) reads the files and sends every entry to a central log-system (for example Graylog),
where the logs of all services are searchable and where the retention is decided centrally.

The rotation fits to that:

- The retention of 7 days is the time the log-shipper has to catch up, for example after an outage of the central
  log-system or of the network. Nothing is lost as long as the outage is shorter than the retention.
- A file is renamed and not copied or truncated when it is rotated. A log-shipper which identifies a file by its identity
  in the file-system and not by its name (Filebeat does) therefore continues to read a file after it was rotated and reads
  no entry twice.
- The rotated files keep the extension `.log`, so one pattern covers the current and the rotated files.
- The audit-log is additionally kept locally for a long time, so that it stays complete even if the central log-system
  loses data or has a shorter retention.

Example for Filebeat which sends the logs to a Beats-input of Graylog (the paths and the address have to be adapted to the
installation):

```yaml
filebeat.inputs:
  - type: filestream
    id: opendms-backend-logs
    paths:
      - /path/to/the/log-folder/*.log
    fields:
      service: opendms-backend
    fields_under_root: true

output.logstash:
  hosts: ["graylog.example.com:5044"]
```

Read-access to the log-folder is sufficient for the log-shipper. The logs can contain personal data (for example
user-names and ip-addresses), so the access to the log-folder and to the central log-system has to be restricted
accordingly.
